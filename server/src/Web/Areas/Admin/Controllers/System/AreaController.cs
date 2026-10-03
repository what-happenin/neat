using AutoMapper;
using Web.Filters;
using Core.Extensions;
using Core.Helpers;
using Core.Exceptions;
using Contracts;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Core.Constants;
// 业务实体 Areas（地区）与 ASP.NET Core 的 Areas 命名空间重名，用别名消除歧义
using AreaEntity = Domain.Entities.System.Areas;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 省市区接口 - 行政区划的查询、维护与批量导入
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/system/areas")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class AreaController(IAreaService areaService, IMapper mapper) : ControllerBase
    {
        private readonly IAreaService _areaService = areaService;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 按 ID 取单个地区
        /// 示例：/admin/area/1
        /// </summary>
        [HttpGet("{areaId}")]
        [PermissionAuthorize(Permissions.System.Area.View)]
        public async Task<IActionResult> GetById([FromRoute] int areaId, [FromQuery] BaseParameter param)
        {
            EnsureFieldsValid(param);
            var model = await RequireAreaAsync(areaId, $"数据[{areaId}]不存在或已删除");
            return Ok(_mapper.Map<AreasDto>(model).ShapeData(param.Fields));
        }

        /// <summary>
        /// 取某父节点下的一级列表
        /// 示例：/admin/area/view/0
        /// </summary>
        [HttpGet("view/{top}")]
        [PermissionAuthorize(Permissions.System.Area.View)]
        public async Task<IActionResult> GetList([FromRoute] int top, [FromQuery] BaseParameter searchParam)
        {
            EnsureOrderValid(searchParam);
            EnsureFieldsValid(searchParam);

            var parentId = await ResolveExactParentIdAsync(searchParam.Keyword);
            var list = await _areaService.QueryListAsync<AreaEntity>(top,
                x => x.ParentId == parentId,
                null,
                searchParam.OrderBy ?? "SortOrder,Id");
            return Ok(_mapper.Map<IEnumerable<AreasDto>>(list).ShapeData(searchParam.Fields));
        }

        /// <summary>
        /// 取地区树目录列表
        /// 示例：/admin/area/
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.Area.View)]
        public async Task<IActionResult> GetList([FromQuery] BaseParameter param)
        {
            EnsureFieldsValid(param);
            var parentId = await RequireParentIdByKeywordAsync(param.Keyword);
            var tree = await _areaService.QueryListAsync(parentId);
            return Ok(tree.AsEnumerable().ShapeData(param.Fields));
        }

        /// <summary>
        /// 新增一条地区
        /// 示例：/admin/area/
        /// </summary>
        [HttpPost]
        [PermissionAuthorize(Permissions.System.Area.Add)]
        public async Task<IActionResult> Add([FromBody] AreasEditDto modelDto)
        {
            var model = _mapper.Map<AreaEntity>(modelDto);
            // 路径依赖自增主键，需先落库拿到 Id 再回填层级与路径
            await _areaService.AddAsync(model);
            await _areaService.SaveAsync();
            await ApplyAreaPathAsync(model);
            await _areaService.SaveAsync();
            return Ok(_mapper.Map<AreasDto>(model));
        }

        /// <summary>
        /// 整体更新一条地区
        /// 示例：/admin/area/1
        /// </summary>
        [HttpPut("{areaId}")]
        [PermissionAuthorize(Permissions.System.Area.Edit)]
        public async Task<IActionResult> Update([FromRoute] int areaId, [FromBody] AreasEditDto modelDto)
        {
            var model = await RequireAreaAsync(areaId, $"地区{areaId}不存在或已删除");
            var previousParentId = model.ParentId ?? 0;
            _mapper.Map(modelDto, model);
            if ((model.ParentId ?? 0) != previousParentId)
            {
                await ApplyAreaPathAsync(model);
            }
            await SaveWithCacheClearAsync();
            return NoContent();
        }

        /// <summary>
        /// 局部更新一条地区
        /// 示例：/admin/area/1
        /// Body：[{"op":"replace","path":"/name","value":"新名称"}]
        /// </summary>
        [HttpPatch("{areaId}")]
        [PermissionAuthorize(Permissions.System.Area.Edit)]
        public async Task<IActionResult> Update([FromRoute] int areaId, [FromBody] JsonPatchDocument<AreasEditDto> patchDocument)
        {
            var model = await RequireAreaAsync(areaId, $"数据{areaId}不存在或已删除");

            var patched = _mapper.Map<AreasEditDto>(model);
            patchDocument.ApplyTo(patched, ModelState);
            if (!TryValidateModel(patched))
            {
                return ValidationProblem(ModelState);
            }

            var previousParentId = model.ParentId ?? 0;
            _mapper.Map(patched, model);
            if ((model.ParentId ?? 0) != previousParentId)
            {
                await ApplyAreaPathAsync(model);
            }
            await SaveWithCacheClearAsync();
            return NoContent();
        }

        /// <summary>
        /// 删除一条地区（连带其下级）
        /// 示例：/admin/area/1
        /// </summary>
        [HttpDelete("{areaId}")]
        [PermissionAuthorize(Permissions.System.Area.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int areaId)
        {
            var removed = await _areaService.DeleteAsync(x => x.Id == areaId);
            return removed ? NoContent() : throw new ResponseException($"数据[{areaId}]不存在或已删除");
        }

        /// <summary>
        /// 批量删除地区（连带下级）
        /// 示例：/admin/area?ids=1,2,3
        /// </summary>
        [HttpDelete]
        [PermissionAuthorize(Permissions.System.Area.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] string Ids)
        {
            if (string.IsNullOrWhiteSpace(Ids))
            {
                throw new ResponseException("传输参数不可为空");
            }
            var areaIds = Ids.ToIEnumerable<int>() ?? throw new ResponseException("传输参数不符合规范");
            await _areaService.DeleteAsync(x => areaIds.Contains(x.Id));
            return NoContent();
        }

        /// <summary>
        /// 批量导入行政区划
        /// 示例：/admin/area/import
        /// </summary>
        [HttpPost("import")]
        [PermissionAuthorize(Permissions.System.Area.Add)]
        public async Task<IActionResult> Import([FromBody] AreasImportEditDto modelDto)
        {
            var list = JsonHelper.ToJson<List<AreasImportDto>>(modelDto.JsonData)
                ?? throw new ResponseException("数据格式有误，请检查重试");
            await _areaService.ImportAsync(list);
            return NoContent();
        }

        /// <summary>
        /// 前台：取某父节点下的一级列表（带缓存）
        /// 示例：/client/area/view/0
        /// </summary>
        [HttpGet("/client/area/view/{top}")]
        public async Task<IActionResult> ClientGetList([FromRoute] int top, [FromQuery] BaseParameter searchParam)
        {
            EnsureOrderValid(searchParam);
            EnsureFieldsValid(searchParam);

            var parentId = await ResolveExactParentIdAsync(searchParam.Keyword);
            var list = await _areaService.QueryListAsync<AreaEntity>(BuildCacheKey(), top,
                x => x.ParentId == parentId,
                null,
                searchParam.OrderBy ?? "SortOrder,Id");
            return Ok(_mapper.Map<IEnumerable<AreasDto>>(list).ShapeData(searchParam.Fields));
        }

        /// <summary>
        /// 前台：取地区树目录列表（带缓存）
        /// 示例：/client/area
        /// </summary>
        [HttpGet("/client/area")]
        public async Task<IActionResult> ClientGetList([FromQuery] BaseParameter param)
        {
            EnsureFieldsValid(param);
            var parentId = await RequireParentIdByKeywordAsync(param.Keyword);
            var tree = await _areaService.QueryListAsync(BuildCacheKey(), parentId);
            return Ok(tree.AsEnumerable().ShapeData(param.Fields));
        }

        /// <summary>按父级地区重算层级与路径（格式：/1/2/3/）</summary>
        private async Task ApplyAreaPathAsync(AreaEntity model)
        {
            var parentId = model.ParentId ?? 0;
            if (parentId <= 0)
            {
                model.Level = 1;
                model.Path = $"/{model.Id}/";
                return;
            }
            var parent = await _areaService.QueryAsync<AreaEntity>(x => x.Id == parentId, null)
                ?? throw new ResponseException($"父级地区[{parentId}]不存在");
            model.Level = parent.Level + 1;
            model.Path = $"{parent.Path}{model.Id}/";
        }

        private async Task<AreaEntity> RequireAreaAsync(int areaId, string message)
            => await _areaService.QueryAsync<AreaEntity>(x => x.Id == areaId, null) ?? throw new ResponseException(message);

        /// <summary>关键字精确匹配地区；未命中返回 -1，表示查不出任何下级</summary>
        private async Task<int> ResolveExactParentIdAsync(string? keyword)
        {
            if (!keyword.IsNotNullOrEmpty())
            {
                return 0;
            }
            var matched = await _areaService.QueryAsync<AreaEntity>(x => x.Name != null && x.Name.Equals(keyword));
            return matched?.Id ?? -1;
        }

        /// <summary>关键字模糊匹配地区；未命中直接提示无记录</summary>
        private async Task<int> RequireParentIdByKeywordAsync(string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return 0;
            }
            var matched = await _areaService.QueryAsync<AreaEntity>(x => x.Name != null && x.Name.Contains(keyword))
                ?? throw new ResponseException("暂无查询记录");
            return matched.Id;
        }

        /// <summary>提交变更并失效地区缓存（服务层未走带缓存的方法，需手动清理）</summary>
        private async Task SaveWithCacheClearAsync()
        {
            if (await _areaService.SaveAsync())
            {
                await _areaService.RemoveCacheAsync<AreaEntity>(true);
            }
        }

        private string BuildCacheKey()
            => $"{HttpContext.Request.Host}{HttpContext.Request.Path}{HttpContext.Request.QueryString}";

        private static void EnsureFieldsValid(BaseParameter param)
        {
            if (!param.Fields.IsPropertyExists<AreasDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
        }

        private static void EnsureOrderValid(BaseParameter searchParam)
        {
            if (searchParam.OrderBy != null && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<AreasDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }
        }
    }
}
