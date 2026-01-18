using AutoMapper;
using API.Filters;
using Common.Enums;
using Common.Extensions;
using Common.Helpers;
using Common.Exceptions;
using IServices;
using Model.Entities;
using Model.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Common.Constants;
using System.Linq.Expressions;

namespace API.Controllers
{
    /// <summary>
    /// 消息模板
    /// </summary>
    [Route("admin/notify/template")]
    [Route("api/system/notify-templates")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "system")]
    public class NotifyTemplateController(INotifyTemplateService notifyTemplateService, IMapper mapper, IAuthorizationService authorizationService) : ControllerBase
    {
        private readonly INotifyTemplateService _notifyTemplateService = notifyTemplateService;
        private readonly IMapper _mapper = mapper;
        private readonly IAuthorizationService _authorizationService = authorizationService;

        #region 管理员调用接口==========================
        /// <summary>
        /// 获取分页列表
        /// 示例：/admin/notify/template?pageSize=10&amp;pageIndex=1
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] BaseParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            // 权限检查
            var sysAuth = await _authorizationService.AuthorizeAsync(User, null, new OperationAuthorizationRequirement() { Name = Permissions.System.NotifyTemplate.View });
            var memAuth = await _authorizationService.AuthorizeAsync(User, null, new OperationAuthorizationRequirement() { Name = Permissions.Member.NotifyTemplate.View });

            if (!sysAuth.Succeeded && !memAuth.Succeeded)
            {
                throw new ResponseException($"您没有权限执行此操作", ErrorCode.NoPermission);
            }

            //检测参数是否合法
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.TrimStart('-').IsPropertyExists<NotifyTemplatesDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }
            if (!searchParam.Fields.IsPropertyExists<NotifyTemplatesDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }

            // 构建查询条件
            Expression<Func<NotifyTemplates, bool>> whereExpression = x => (string.IsNullOrWhiteSpace(searchParam.Keyword) || (x.Title != null && x.Title.Contains(searchParam.Keyword)));

            // 如果仅有会员权限，限制 Type = 2 (Member)
            if (!sysAuth.Succeeded && memAuth.Succeeded)
            {
                whereExpression = x => (string.IsNullOrWhiteSpace(searchParam.Keyword) || (x.Title != null && x.Title.Contains(searchParam.Keyword))) && x.Type == 2;
            }

            //获取数据列表
            var list = await _notifyTemplateService.QueryPageAsync<NotifyTemplates>(
                pageParam.PageSize,
                pageParam.PageIndex,
                whereExpression,
                null,
                searchParam.OrderBy ?? "-Id");

            //x-pagination
            var paginationMetadata = new
            {
                totalCount = list.TotalCount,
                pageSize = list.PageSize,
                pageIndex = list.PageIndex,
                totalPages = list.TotalPages
            };
            Response.Headers.Append("x-pagination", JsonHelper.ToJson(paginationMetadata));

            //映射成DTO
            var resultDto = _mapper.Map<IEnumerable<NotifyTemplatesDto>>(list.Items).ShapeData(searchParam.Fields);
            return Ok(resultDto);
        }

        /// <summary>
        /// 根据ID获取数据
        /// 示例：/admin/notify/template/1
        /// </summary>
        [HttpGet("{id}")]
        
        [PermissionAuthorize(Permissions.System.NotifyTemplate.View)]
        public async Task<IActionResult> GetById([FromRoute] int id, [FromQuery] BaseParameter param)
        {
            //检测参数是否合法
            if (!param.Fields.IsPropertyExists<NotifyTemplatesDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
            //查询数据库获取实体
            var model = await _notifyTemplateService.QueryAsync<NotifyTemplates>(x => x.Id == id, null, WriteRoRead.Write);
            if (model == null)
            {
                throw new ResponseException($"数据[{id}]不存在或已删除");
            }
            //使用AutoMapper转换成ViewModel
            //根据字段进行塑形
            var result = _mapper.Map<NotifyTemplatesDto>(model).ShapeData(param.Fields);
            return Ok(result);
        }

        /// <summary>
        /// 根据别名获取数据
        /// </summary>
        [HttpGet("{type}/{callIndex}")]
        
        [PermissionAuthorize(Permissions.System.NotifyTemplate.View)]
        public async Task<IActionResult> GetCallIndex([FromRoute] int type, [FromRoute] string callIndex, [FromQuery] BaseParameter param)
        {
            //检测参数是否合法
            if (!param.Fields.IsPropertyExists<NotifyTemplatesDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
            //查询数据库获取实体
            var model = await _notifyTemplateService.QueryAsync<NotifyTemplates>(
                x => x.Type == type
                && x.CallIndex != null
                && x.CallIndex.Equals(callIndex, StringComparison.CurrentCultureIgnoreCase),
                null,
                WriteRoRead.Write);
            if (model == null)
            {
                throw new ResponseException($"数据{callIndex}不存在或已删除");
            }
            //根据字段进行塑形
            var result = _mapper.Map<NotifyTemplatesDto>(model).ShapeData(param.Fields);
            return Ok(result);
        }

        /// <summary>
        /// 添加一条记录
        /// 示例：/admin/notify/template
        /// </summary>
        [HttpPost]
        
        [PermissionAuthorize(Permissions.System.NotifyTemplate.Add)]
        public async Task<IActionResult> Add([FromBody] NotifyTemplatesEditDto modelDto)
        {
            //映射成实体
            var model = _mapper.Map<NotifyTemplates>(modelDto);
            //写入数据库
            await _notifyTemplateService.AddAsync(model);
            //映射成DTO再返回，否则出错
            var result = _mapper.Map<NotifyTemplatesDto>(model);
            return Ok(result);
        }

        /// <summary>
        /// 修改一条记录
        /// 示例：/admin/notify/template/1
        /// </summary>
        [HttpPut("{id}")]
        
        [PermissionAuthorize(Permissions.System.NotifyTemplate.Edit)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] NotifyTemplatesEditDto modelDto)
        {
            //查找记录
            var model = await _notifyTemplateService.QueryAsync<NotifyTemplates>(x => x.Id == id)
                ?? throw new ResponseException($"数据[{id}]不存在或已删除");

            model.UpdateTime = DateTime.Now; //更新时间
            //更新操作AutoMapper替我们完成，只需要调用保存即可
            _mapper.Map(modelDto, model);
            var result = await _notifyTemplateService.SaveAsync();
            //由于没有调用方法，手动清空缓存
            if (result)
            {
                await _notifyTemplateService.RemoveCacheAsync<NotifyTemplates>(true);
            }
            return NoContent();
        }

        /// <summary>
        /// 局部更新一条记录
        /// 示例：/admin/notify/template/1
        /// Body：[{"op":"replace","path":"/title","value":"new title"}]
        /// </summary>
        [HttpPatch("{id}")]
        
        [PermissionAuthorize(Permissions.System.NotifyTemplate.Edit)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] JsonPatchDocument<NotifyTemplatesEditDto> patchDocument)
        {
            var model = await _notifyTemplateService.QueryAsync<NotifyTemplates>(x => x.Id == id, null, WriteRoRead.Write)
                ?? throw new ResponseException($"数据[{id}]不存在或已删除");
            var modelToPatch = _mapper.Map<NotifyTemplatesEditDto>(model);
            patchDocument.ApplyTo(modelToPatch, ModelState);
            //验证数据是否合法
            if (!TryValidateModel(modelToPatch))
            {
                return ValidationProblem(ModelState);
            }
            //更新操作AutoMapper替我们完成，只需要调用保存即可
            _mapper.Map(modelToPatch, model);
            var result = await _notifyTemplateService.SaveAsync();
            //由于没有调用方法，手动清空缓存
            if (result)
            {
                await _notifyTemplateService.RemoveCacheAsync<NotifyTemplates>(true);
            }
            return NoContent();
        }

        /// <summary>
        /// 删除一条记录
        /// 示例：/admin/notify/template/1
        /// </summary>
        [HttpDelete("{id}")]
        
        [PermissionAuthorize(Permissions.System.NotifyTemplate.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            //系统默认不允许删除
            if (!await _notifyTemplateService.ExistsAsync<NotifyTemplates>(x => x.Id == id && x.IsSystem == 0))
            {
                throw new ResponseException($"数据[{id}]不存在或无权删除");
            }
            var result = await _notifyTemplateService.DeleteAsync<NotifyTemplates>(x => x.Id == id);

            return NoContent();
        }

        /// <summary>
        /// 批量删除记录(级联数据)
        /// 示例：/admin/notify/template?ids=1,2,3
        /// </summary>
        [HttpDelete]
        
        [PermissionAuthorize(Permissions.System.NotifyTemplate.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] string Ids)
        {
            if (Ids == null)
            {
                throw new ResponseException("传输参数不可为空");
            }
            //将ID列表转换成IEnumerable
            var listIds = Ids.ToIEnumerable<int>();
            if (listIds == null)
            {
                throw new ResponseException("传输参数不符合规范");
            }
            //执行批量删除操作
            await _notifyTemplateService.DeleteAsync<NotifyTemplates>(x => listIds.Contains(x.Id) && x.IsSystem == 0);

            return NoContent();
        }
        #endregion
    }
}

