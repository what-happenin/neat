using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Web.Filters;
using Core.Extensions;
using Core.Exceptions;
using Core.Constants;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Server.Core.Infrastructure.Localization.Abstractions;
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
    public class AreaController(IAreaService areaService, IMapper mapper, IAreaImportService areaImportService, ITextProvider textProvider) : ControllerBase
    {
        private readonly IAreaService _areaService = areaService;
        private readonly IMapper _mapper = mapper;
        private readonly IAreaImportService _areaImportService = areaImportService;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 按 ID 取单个地区
        /// 示例：/admin/area/1
        /// </summary>
        [HttpGet("{areaId}")]
        [PermissionAuthorize(Permissions.System.Area.View)]
        public async Task<IActionResult> GetById([FromRoute] int areaId, [FromQuery] BaseParameter param)
        {
            EnsureFieldsValid(param);
            var model = await RequireAreaAsync(areaId);
            var dto = _mapper.Map<AreasDto>(model);
            // 补祖先链：编辑页需要回显完整"省 / 市 / 区"路径，lazy 下拉也无法自行推导上级名称
            var ancestors = await _areaService.GetAncestorsAsync(model);
            dto.ParentIds = ancestors.Select(x => x.Id).ToList();
            dto.ParentNames = ancestors.Select(x => x.Name).ToList();
            return Ok(dto.ShapeData(param.Fields));
        }

        /// <summary>
        /// 取某父节点下的一级列表
        /// 示例：/admin/area/view/0（0 = 顶级；其余传父级地区 ID）
        /// </summary>
        [HttpGet("view/{top}")]
        [PermissionAuthorize(Permissions.System.Area.View)]
        public async Task<IActionResult> GetList([FromRoute] int top, [FromQuery] BaseParameter searchParam)
        {
            EnsureOrderValid(searchParam);
            EnsureFieldsValid(searchParam);

            // top 即父级地区 ID（0 = 顶级），与路由含义一致；keyword 仅作兼容（按名称解析父级）
            var parentId = await ResolveExactParentIdAsync(searchParam.Keyword);
            if (parentId == -1)
            {
                return Ok(Array.Empty<AreasDto>());
            }
            parentId = parentId > 0 ? parentId : top;
            // 返回 DTO 形态（含 HasChildren），供树表懒加载展示展开箭头，避免前端按 level 猜测
            var list = await _areaService.GetChildrenDtoAsync(parentId, 0, searchParam.OrderBy ?? "SortOrder,Id");
            return Ok(list.ShapeData(searchParam.Fields));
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
        /// 名称/行政区划代码/级别/状态/上级组合搜索（返回化简树：命中节点 + 祖先链，命中节点标记 IsMatched）
        /// 示例：/admin/area/search?keyword=天河 或 /admin/area/search?level=2&amp;isActive=true&amp;parentId=330000
        /// </summary>
        [HttpGet("search")]
        [PermissionAuthorize(Permissions.System.Area.View)]
        public async Task<IActionResult> Search([FromQuery] BaseParameter param, [FromQuery] int? level, [FromQuery] bool? isActive, [FromQuery] int? parentId)
        {
            EnsureFieldsValid(param);
            var list = await _areaService.SearchAsync(param.Keyword, level, isActive, parentId);
            return Ok(list.ShapeData(param.Fields));
        }

        /// <summary>
        /// 按父级行政区划代码取级联选项（parentCode 为空取省级；带缓存）
        /// 示例：/client/area/options?parentCode=330000
        /// </summary>
        [HttpGet("/client/area/options")]
        [AllowAnonymous]
        public async Task<IActionResult> GetClientOptions([FromQuery] BaseParameter param)
        {
            EnsureFieldsValid(param);
            var parentCode = string.IsNullOrWhiteSpace(param.Keyword) ? null : param.Keyword!.Trim();
            var list = await _areaService.GetOptionsByParentCodeAsync(parentCode);
            return Ok(list.ShapeData(param.Fields));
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
            await EnsureCodeUniqueAsync(model.Code, excludeId: 0);
            // 路径依赖自增主键，需先落库拿到 Id 再回填层级与路径
            await _areaService.CreateAsync(model);
            await _areaService.ApplyPathAsync(model);
            await _areaService.SaveWithCacheAsync();
            return Ok(_mapper.Map<AreasDto>(model));
        }

        /// <summary>
        /// 整体更新一条地区（支持修改父级=改隶属，后端级联重算后代层级/路径；超层/防环/超规模会返回明确错误）
        /// 示例：/admin/area/1
        /// </summary>
        [HttpPut("{areaId}")]
        [PermissionAuthorize(Permissions.System.Area.Edit)]
        public async Task<IActionResult> Update([FromRoute] int areaId, [FromBody] AreasEditDto modelDto)
        {
            var model = await RequireAreaAsync(areaId);
            await EnsureCodeUniqueAsync(modelDto.Code, areaId);
            var previousParentId = model.ParentId ?? 0;
            var newParentId = modelDto.ParentId;
            _mapper.Map(modelDto, model);
            if (newParentId != previousParentId)
            {
                // 改隶属：级联重算整棵子树（含防环/超层/规模保护），内部自含事务与缓存清理
                await _areaService.ReparentAsync(areaId, newParentId);
                return NoContent();
            }
            await _areaService.SaveWithCacheAsync();
            return NoContent();
        }

        /// <summary>
        /// 局部更新一条地区（可改 IsActive 启用/停用、SortOrder 排序等）
        /// 示例：/admin/area/1
        /// Body：[{"op":"replace","path":"/isActive","value":false}]
        /// </summary>
        [HttpPatch("{areaId}")]
        [PermissionAuthorize(Permissions.System.Area.Edit)]
        public async Task<IActionResult> Update([FromRoute] int areaId, [FromBody] JsonPatchDocument<AreasEditDto> patchDocument)
        {
            var model = await RequireAreaAsync(areaId);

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
                // 局部更新若改动父级同样走级联重算
                await _areaService.ReparentAsync(areaId, model.ParentId ?? 0);
                return NoContent();
            }
            await _areaService.SaveWithCacheAsync();
            return NoContent();
        }

        /// <summary>
        /// 删除一条地区（有子级的节点禁止删除，防止误删整棵子树）
        /// 示例：/admin/area/1
        /// </summary>
        [HttpDelete("{areaId}")]
        [PermissionAuthorize(Permissions.System.Area.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int areaId)
        {
            var removed = await _areaService.DeleteAsync(x => x.Id == areaId);
            return removed ? NoContent() : throw new ResponseException(_textProvider.Get("System.Area.NotFound", areaId));
        }

        /// <summary>
        /// 批量删除地区（逐条校验：有子级的节点会一并报出，整体拒绝）
        /// 示例：/admin/area?ids=1,2,3
        /// </summary>
        [HttpDelete]
        [PermissionAuthorize(Permissions.System.Area.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] string Ids)
        {
            if (string.IsNullOrWhiteSpace(Ids))
            {
                throw new ResponseException(_textProvider.Get("Identity.ParameterRequired"));
            }
            var areaIds = Ids.ToIEnumerable<int>() ?? throw new ResponseException(_textProvider.Get("Common.InvalidParameter"));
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
            var list = AreasImportFormats.Parse(modelDto.JsonData)
                ?? throw new ResponseException(_textProvider.Get("System.Area.InvalidImportData"));
            await _areaService.ImportAsync(list);
            return NoContent();
        }

        /// <summary>
        /// 文件上传导入行政区划 JSON（统一任务域：业务编排在服务层，立即返回 jobId；前端按 jobId 订阅实时事件，无轮询）
        /// 示例：/admin/area/import/file
        /// </summary>
        [HttpPost("import/file")]
        [PermissionAuthorize(Permissions.System.Area.Add)]
        public async Task<IActionResult> ImportByFile(IFormFile uploadFile)
        {
            if (uploadFile == null || uploadFile.Length == 0)
            {
                throw new ResponseException(_textProvider.Get("System.Area.SelectJsonFile"));
            }

            await using var stream = uploadFile.OpenReadStream();
            var jobId = await _areaImportService.EnqueueFileImportAsync(uploadFile.FileName, uploadFile.Length, stream);
            return Ok(new { jobId });
        }

        /// <summary>
        /// 查询文件导入作业进度（兼容旧入口，新版前端已改实时事件订阅，不再轮询）
        /// 示例：/admin/area/import/status?taskId=xxx
        /// </summary>
        [HttpGet("import/status")]
        [PermissionAuthorize(Permissions.System.Area.View)]
        [Obsolete("兼容旧入口：新版前端按 jobId 订阅 job.* 实时事件，待统一任务域稳定后下线")]
        public async Task<IActionResult> ImportStatus([FromQuery] string taskId)
        {
            if (string.IsNullOrWhiteSpace(taskId))
            {
                throw new ResponseException(_textProvider.Get("System.Area.TaskIdRequired"));
            }
            var status = await _areaService.GetImportStatusAsync(taskId);
            return Ok(status ?? new AreaImportStatusDto { Status = "pending", Message = "作业已入队，等待执行" });
        }

        /// <summary>
        /// 前台：取某父节点下的一级列表（带缓存）
        /// 示例：/client/area/view/0（0 = 顶级；其余传父级地区 ID）
        /// </summary>
        [HttpGet("/client/area/view/{top}")]
        [AllowAnonymous]
        public async Task<IActionResult> ClientGetList([FromRoute] int top, [FromQuery] BaseParameter searchParam)
        {
            EnsureOrderValid(searchParam);
            EnsureFieldsValid(searchParam);

            // top 即父级地区 ID（0 = 顶级），与路由含义一致；keyword 仅作兼容（按名称解析父级）
            var parentId = await ResolveExactParentIdAsync(searchParam.Keyword);
            if (parentId == -1)
            {
                return Ok(Array.Empty<AreasDto>());
            }
            parentId = parentId > 0 ? parentId : top;
            var list = await _areaService.GetChildrenDtoAsync(BuildCacheKey(), parentId, 0, searchParam.OrderBy ?? "SortOrder,Id");
            return Ok(list.ShapeData(searchParam.Fields));
        }

        /// <summary>
        /// 前台：取地区树目录列表（带缓存）
        /// 示例：/client/area
        /// </summary>
        [HttpGet("/client/area")]
        [AllowAnonymous]
        public async Task<IActionResult> ClientGetList([FromQuery] BaseParameter param)
        {
            EnsureFieldsValid(param);
            var parentId = await RequireParentIdByKeywordAsync(param.Keyword);
            var tree = await _areaService.QueryListAsync(BuildCacheKey(), parentId);
            return Ok(tree.AsEnumerable().ShapeData(param.Fields));
        }

        private async Task<AreaEntity> RequireAreaAsync(int areaId)
            => await _areaService.GetEntityAsync(areaId) ?? throw new ResponseException(_textProvider.Get("System.Area.NotFound", areaId));

        /// <summary>校验行政区划代码唯一性（Code 为空跳过；编辑时排除自身）</summary>
        private async Task EnsureCodeUniqueAsync(string? code, int excludeId)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return;
            }
            var existing = await _areaService.GetByCodeAsync(code.Trim());
            if (existing != null && existing.Id != excludeId)
            {
                throw new ResponseException(_textProvider.Get("System.Area.CodeExists", code));
            }
        }

        /// <summary>关键字精确匹配地区；未命中返回 -1，表示查不出任何下级</summary>
        private async Task<int> ResolveExactParentIdAsync(string? keyword)
        {
            if (!keyword.IsNotNullOrEmpty())
            {
                return 0;
            }
            var matched = await _areaService.GetByExactNameAsync(keyword);
            return matched?.Id ?? -1;
        }

        /// <summary>关键字模糊匹配地区；未命中直接提示无记录</summary>
        private async Task<int> RequireParentIdByKeywordAsync(string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return 0;
            }
            var matched = await _areaService.GetByKeywordAsync(keyword)
                ?? throw new ResponseException(_textProvider.Get("System.Area.NoRecords"));
            return matched.Id;
        }

        private string BuildCacheKey()
            => $"{HttpContext.Request.Host}{HttpContext.Request.Path}{HttpContext.Request.QueryString}";

        private void EnsureFieldsValid(BaseParameter param)
        {
            if (!param.Fields.IsPropertyExists<AreasDto>())
            {
                throw new ResponseException(_textProvider.Get("Identity.InvalidFieldParameter"));
            }
        }

        private void EnsureOrderValid(BaseParameter searchParam)
        {
            if (searchParam.OrderBy != null && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<AreasDto>())
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidSortParameter"));
            }
        }
    }
}
