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
using System.Text.RegularExpressions;
using Core.Models;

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
        IPermissionService permissionService, IUnitOfWork unitOfWork)
        : BaseService(repository, cacheService), IRoleService
    {
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;
        private readonly IPermissionService _permissionService = permissionService;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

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

            // M8：内置角色禁止改名与改数据范围（其余无害字段如 Title/排序/描述 允许修改）
            if (model.IsSystem == 1)
            {
                modelDto.Name = model.Name;
                modelDto.DataScope = model.DataScope;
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

            // M8：内置角色禁止改名与改数据范围（其余无害字段允许局部更新）
            if (model.IsSystem == 1)
            {
                dtoToPatch.Name = model.Name;
                dtoToPatch.DataScope = model.DataScope;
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

            // M8：内置角色禁止修改权限与数据范围
            if (role.IsSystem == 1)
            {
                throw new ResponseException("内置角色禁止修改权限");
            }

            // M7：用事务包住 DataScope 更新与 Claim 覆盖写入，中途失败可整体回滚（对齐 IdentityUserService 范式）
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // 1. 更新数据范围
                role.DataScope = dto.DataScope;
                var updateResult = await _roleManager.UpdateAsync(role);
                if (!updateResult.Succeeded)
                {
                    throw new ResponseException(_textProvider.Get("System.ManagerRole.UpdateFailed", updateResult.Errors.FirstOrDefault()?.Description ?? ""));
                }

                // 2. 更新功能权限 (Claims)
                // Use (Value) for deduplication
                var distinctPerms = dto.MenuIds?.Distinct().ToList() ?? new List<string>();
                var newClaims = new List<ApplicationRoleClaim>();

                foreach (var perm in distinctPerms)
                {
                    if (string.IsNullOrWhiteSpace(perm))
                    {
                        continue;
                    }

                    // Handle "MenuName|Permission" format if sent by frontend
                    var parts = perm.Split('|');
                    var value = parts.Length > 1 ? parts[1] : parts[0];

                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        // 过滤非法格式 (如 "view.show", "view.add" 等包含点的旧数据)
                        // 只允许小写字母、数字、下划线、冒号
                        if (!MyRegex().IsMatch(value))
                        {
                            continue;
                        }

                        newClaims.Add(new ApplicationRoleClaim
                        {
                            RoleId = role.Id,
                            ClaimType = "Permission", // Constant type for permissions
                            ClaimValue = value
                        });
                    }
                }

                // 3. 批量更新 Claims (优化：使用 RemoveRange / AddRange)
                // 获取旧的 Claims 实体
                var oldClaims = await _repository.Query<ApplicationRoleClaim>()
                                              .Where(rc => rc.RoleId == role.Id)
                                              .ToListAsync();

                // 批量删除旧 Claims
                if (oldClaims.Any())
                {
                    await _repository.DeleteRangeAsync(oldClaims, autoSave: false);
                }

                // 批量添加新 Claims
                if (newClaims.Any())
                {
                    await _repository.AddRangeAsync(newClaims, autoSave: false);
                }

                // 保存更改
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

        [GeneratedRegex("^[a-z0-9_:]+$")]
        private static partial Regex MyRegex();
        #endregion
    }
}
