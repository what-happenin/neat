using AutoMapper;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Core.Extensions;
using DataAccess.Repositories;
using Contracts.Modules.Auth;
using Contracts.Modules.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using DataAccess.Extensions;
using Microsoft.AspNetCore.JsonPatch;
using System.ComponentModel.DataAnnotations;
using Server.Core.Infrastructure.Localization.Abstractions;
using Core.Models;
using Core.Enums;
using Core.Constants;

namespace Services.Modules.Identity
{
    /// <summary>
    /// 管理员角色接口实现
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 负责角色权限管理
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public partial class RoleService(Repository repository, ICacheService cacheService,
        RoleManager<ApplicationRole> roleManager, IMapper mapper, ITextProvider textProvider,
        IPermissionService permissionService, IUnitOfWork unitOfWork, IRolePermissionManager rolePermissionManager)
        : BaseService(repository, cacheService), IRoleService
    {
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;
        private readonly IPermissionService _permissionService = permissionService;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IRolePermissionManager _rolePermissionManager = rolePermissionManager;

        /// <summary>
        /// 查询一条记录
        /// </summary>
        public async Task<RolesDto> QueryAsync(Expression<Func<ApplicationRole, bool>> funcWhere)
        {
            //连接数据库

            //获取角色信息
            var role = await _repository.QueryAsync<ApplicationRole>(funcWhere)
                ?? throw new ResponseException(_textProvider.Get("System.ManagerRole.NotFound"));

            //映射成实体
            var model = _mapper.Map<RolesDto>(role);
            return model;
        }

        /// <summary>
        /// 获取角色列表（可筛选）
        /// </summary>
        public async Task<IEnumerable<RolesDto>> GetListAsync(RoleParameter searchParam)
        {
            var query = _repository.Query<ApplicationRole>().ApplyFilters(searchParam);

            // 排序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "-Id";
            query = LinqExtensions.OrderByBatch(query, orderBy);

            // Limit
            if (searchParam.Limit > 0)
            {
                query = query.Take(searchParam.Limit);
            }

            var list = await query.ToListAsync();
            return _mapper.Map<IEnumerable<RolesDto>>(list);
        }

        /// <summary>
        /// 查询分页列表
        /// </summary>
        public async Task<PaginationList<RolesDto>> GetPageAsync(PageParameter pageParam, RoleParameter searchParam)
        {
            var query = _repository.Query<ApplicationRole>()
                .Include(static r => r.RoleClaims)
                .ApplyFilters(searchParam);

            // 排序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "-Id";
            query = LinqExtensions.OrderByBatch(query, orderBy);

            // 分页
            var page = await PaginationList<ApplicationRole>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<RolesDto>>(page.Items);

            return PaginationList<RolesDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 添加一条记录
        /// </summary>
        public async Task<int> AddAsync(RolesEditDto modelDto)
        {
            //连接数据库

            //检查名称是否重复
            if (await _repository.ExistsAsync<ApplicationRole>(x => x.Name != null && x.Name.ToLower() == modelDto.Name.ToLower()))
            {
                throw new ResponseException(_textProvider.Get("System.ManagerRole.DuplicateName"));
            }

            //映射成实体
            var model = _mapper.Map<ApplicationRole>(modelDto);

            //保存角色 (Use RoleManager for Identity logic)
            var result = await _roleManager.CreateAsync(model);
            if (!result.Succeeded)
            {
                throw new ResponseException(_textProvider.Get("System.ManagerRole.SaveFailed", result.Errors.FirstOrDefault()?.Description ?? ""));
            }

            return model.Id;
        }

        /// <summary>
        /// 修改一条记录
        /// </summary>
        public async Task<bool> UpdateAsync(int id, RolesEditDto modelDto)
        {
            //根据ID获取记录
            var model = await _roleManager.FindByIdAsync(id.ToString()) ?? throw new ResponseException(_textProvider.Get("System.ManagerRole.NotFound"));

            //检查名称是否重复
            if (await _repository.ExistsAsync<ApplicationRole>(x => x.Name != null && x.Id != id && x.Name.ToLower() == modelDto.Name.ToLower()))
            {
                throw new ResponseException(_textProvider.Get("System.ManagerRole.DuplicateName"));
            }

            // 内置角色只锁「名称/标识」（程序引用锚点，改了会断鉴权）；标题/排序/描述与数据范围允许调整
            if (model.IsSystem == 1)
            {
                modelDto.Name = model.Name;
            }

            //将DTO映射到源数据
            _mapper.Map(modelDto, model);

            //保存角色
            var result = await _roleManager.UpdateAsync(model);
            if (!result.Succeeded)
            {
                throw new ResponseException(_textProvider.Get("System.ManagerRole.UpdateFailed", result.Errors.FirstOrDefault()?.Description ?? ""));
            }

            return true;
        }

        /// <summary>
        /// 局部更新记录
        /// </summary>
        public async Task<bool> PatchAsync(int id, JsonPatchDocument<RolesEditDto> patchDoc)
        {
            var model = await _roleManager.FindByIdAsync(id.ToString())
                ?? throw new ResponseException(_textProvider.Get("System.ManagerRole.NotFound"));

            var dtoToPatch = _mapper.Map<RolesEditDto>(model);

            patchDoc.ApplyTo(dtoToPatch);

            // 验证 DTO
            var validationContext = new ValidationContext(dtoToPatch);
            var validationResults = new List<ValidationResult>();
            if (!Validator.TryValidateObject(dtoToPatch, validationContext, validationResults, true))
            {
                var errors = string.Join("; ", validationResults.Select(static r => r.ErrorMessage));
                throw new ResponseException(errors);
            }

            // 内置角色只锁「名称/标识」；数据范围与权限允许调整
            if (model.IsSystem == 1)
            {
                dtoToPatch.Name = model.Name;
            }

            _mapper.Map(dtoToPatch, model);

            var result = await _roleManager.UpdateAsync(model);
            if (!result.Succeeded)
            {
                throw new ResponseException(_textProvider.Get("System.ManagerRole.UpdateFailed", result.Errors.FirstOrDefault()?.Description));
            }

            return true;
        }

        /// <summary>
        /// 根据条件删除记录
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<ApplicationRole, bool>> funcWhere)
        {
            var list = await _repository.Query<ApplicationRole>().Where(funcWhere).ToListAsync();
            if (!list.Any())
            {
                return false;
            }

            //系统默认角色不允许删除
            if (list.Any(x => x.IsSystem == 1))
            {
                throw new ResponseException(_textProvider.Get("System.ManagerRole.SystemRoleCannotDelete"));
            }

            //检查该角色下是否有用户
            var roleIds = list.Select(x => x.Id).ToList();
            if (await _repository.ExistsAsync<ApplicationUserRole>(x => roleIds.Contains(x.RoleId)))
            {
                throw new ResponseException(_textProvider.Get("System.ManagerRole.RoleHasUsers"));
            }

            foreach (var role in list)
            {
                var result = await _roleManager.DeleteAsync(role);
                if (!result.Succeeded)
                {
                    throw new ResponseException(_textProvider.Get("System.ManagerRole.DeleteFailed", result.Errors.FirstOrDefault()?.Description ?? ""));
                }
            }
            return true;
        }

        #region 角色授权
        /// <summary>
        /// 获取角色授权信息
        /// </summary>
        /// <param name="roleId">角色ID</param>
        /// <returns>授权DTO包含数据范围和权限列表</returns>
        public async Task<RoleAuthorizeDto> GetAuthorizeAsync(int roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId.ToString())
                ?? throw new ResponseException(_textProvider.Get("System.ManagerRole.NotFound"));

            // 获取该角色当前所有权限 Claims
            var claims = await _roleManager.GetClaimsAsync(role);

            // Return permission strings directly
            var menuIds = claims
                .Where(static c => !string.IsNullOrEmpty(c.Value))
                .Select(static c => c.Value)
                .ToList();

            return new RoleAuthorizeDto
            {
                RoleId = role.Id,
                DataScope = role.DataScope,
                MenuIds = menuIds
            };
        }

        /// <summary>
        /// 保存角色授权信息
        /// </summary>
        /// <param name="dto">授权信息DTO</param>
        public async Task SaveAuthorizeAsync(RoleAuthorizeDto dto)
        {
            var role = await _roleManager.FindByIdAsync(dto.RoleId.ToString())
                ?? throw new ResponseException(_textProvider.Get("System.ManagerRole.NotFound"));

            // 只有超级管理员保持只读：它在 PermissionAuthorizationHandler 里按角色名直通，
            // 允许配置只会制造“改了不生效”的假象。Member / SystemAdmin 允许调整（含数据范围与菜单权限）。
            if (string.Equals(role.Name, RoleNames.SuperAdmin, StringComparison.OrdinalIgnoreCase))
            {
                throw new ResponseException(_textProvider.Get("Identity.Role.SystemRoleCannotModifyPermission"));
            }

            // 防自锁：SystemAdmin 必须保留「角色授权」权限，否则去掉后再也进不了授权页（只能靠超管救）
            if (string.Equals(role.Name, RoleNames.SystemAdmin, StringComparison.OrdinalIgnoreCase)
                && dto.MenuIds != null
                && !dto.MenuIds.Contains(Permissions.Identity.Role.Auth, StringComparer.OrdinalIgnoreCase))
            {
                throw new ResponseException(_textProvider.Get("Identity.Role.SystemAdminMustKeepAuth"));
            }

            // M7：用事务包住 DataScope 更新与 Claim 覆盖写入，中途失败可整体回滚（对齐 IdentityUserService 范式）
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                await UpdateRoleAuthorizeStateAsync(role, dto.DataScope);
                await _rolePermissionManager.ReplaceRolePermissionsAsync(role.Id, dto.MenuIds);
                await SaveAsync();

                // 更新 Role 以刷新 ConcurrencyStamp，促使缓存失效
                await _roleManager.UpdateAsync(role);

                await _unitOfWork.CommitAsync();
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }

            // 权限缓存联动：清空该角色下所有用户的权限码缓存，下次请求重新加载（无需踢出，令牌不含权限）
            await _permissionService.ClearByRoleAsync(role.Id);
        }

        /// <summary>
        /// 更新角色授权元数据（当前仅含 DataScope）。
        /// </summary>
        /// <param name="role">角色实体。</param>
        /// <param name="dataScope">新的数据范围。</param>
        private async Task UpdateRoleAuthorizeStateAsync(ApplicationRole role, DataScopeMode dataScope)
        {
            role.DataScope = dataScope;
            var updateResult = await _roleManager.UpdateAsync(role);
            if (!updateResult.Succeeded)
            {
                throw new ResponseException(_textProvider.Get("System.ManagerRole.UpdateFailed", updateResult.Errors.FirstOrDefault()?.Description ?? ""));
            }
        }
        #endregion
    }
}
