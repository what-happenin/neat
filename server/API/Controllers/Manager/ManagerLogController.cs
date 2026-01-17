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
using Microsoft.AspNetCore.Mvc;
using Common.Constants;

namespace API.Controllers.Manager
{
    /// <summary>
    /// 管理日志
    /// </summary>
    [Route("admin/manager/log")]
    [Route("api/system/manager-logs")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "system")]
    public class ManagerLogController(IManagerLogService managerLogService, IMapper mapper) : ControllerBase
    {
        private readonly IManagerLogService _managerLogService = managerLogService;
        private readonly IMapper _mapper = mapper;

        #region 管理员调用接口==========================
        /// <summary>
        /// 获取分页列表
        /// 示例：/admin/manager/log?pageSize=10&amp;pageIndex=1
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.Log.View)]
        public async Task<IActionResult> GetList([FromQuery] ManagerLogParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            //检测参数是否合法
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.TrimStart('-').IsPropertyExists<ManagerLogsDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }
            if (!searchParam.Fields.IsPropertyExists<ManagerLogsDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }

            // 调用 Service 获取分页数据
            var list = await _managerLogService.GetPagedListAsync(searchParam, pageParam);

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
            var resultDto = _mapper.Map<IEnumerable<ManagerLogsDto>>(list.Items).ShapeData(searchParam.Fields);
            return Ok(resultDto);
        }

        /// <summary>
        /// 获取日志详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        [PermissionAuthorize(Permissions.System.Log.View)]
        public async Task<IActionResult> Get(int id)
        {
            var entity = await _managerLogService.GetDetailAsync(id);
            if (entity == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<ManagerLogsDto>(entity));
        }

        /// <summary>
        /// 批量删除记录
        /// 示例：/admin/manager/log
        /// </summary>
        [HttpDelete]
        [PermissionAuthorize(Permissions.System.Log.Delete)]
        public async Task<IActionResult> Delete()
        {
            // 调用 Service 清理 30 天前的日志
            // TODO: 参数可改为从配置读取
            await _managerLogService.CleanupLogsAsync(30);
            return NoContent();
        }
        #endregion
    }
}

