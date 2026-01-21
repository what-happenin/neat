using AutoMapper;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Core.Enums;
using Core.Extensions;
using Core.Helpers;
using DataAccess.Database;
using Contracts.Manager;
using Domain.Entities;
using Domain.Dtos;
using Domain.Dtos.Manager;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Domain.Entities.System;
using Services.System;
using DataAccess.Extensions;
using System.Security.Claims;
using Microsoft.AspNetCore.JsonPatch;
using System.ComponentModel.DataAnnotations;
using Server.Core.Infrastructure.Localization.Abstractions;
using System.Text.RegularExpressions;

namespace Services.Manager
{
    /// <summary>
    /// 管理员角色接口实现
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 负责角色权限管理
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public class ManagerRoleService(IDbContextFactory contentFactory, ICacheService cacheService,
        RoleManager<ApplicationRole> roleManager, IMapper mapper, ITextProvider textProvider)
        : BaseService(contentFactory, cacheService), IManagerRoleService
    {
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 查询一条记录
        /// </summary>
        public async Task<ManagerRolesDto> QueryAsync(Expression<Func<ApplicationRole, bool>> funcWhere, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);//连接数据库

            //获取角色信息
            var role = await _context.Set<ApplicationRole>().FirstOrDefaultAsync(funcWhere) 
                ?? throw new ResponseException(_textProvider.Get("System.ManagerRole.NotFound"));
            
            //映射成实体
            var model = _mapper.Map<ManagerRolesDto>(role);
            return model;
        }

        /// <summary>
        /// 获取角色列表（可筛选）
        /// </summary>
        public async Task<IEnumerable<ManagerRolesDto>> GetListAsync(ManagerRoleParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = _context.Set<ApplicationRole>().ApplyFilters(searchParam);
            
            // 排序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "-Id";
            query = LinqExtensions.OrderByBatch<ApplicationRole>(query, orderBy);

            // Limit
            if (searchParam.Limit > 0)
            {
                query = query.Take(searchParam.Limit);
            }

            var list = await query.ToListAsync();
            return _mapper.Map<IEnumerable<ManagerRolesDto>>(list);
        }

        /// <summary>
        /// 查询分页列表
        /// </summary>
        public async Task<PaginationList<ManagerRolesDto>> GetPageAsync(PageParameter pageParam, ManagerRoleParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            
            var query = _context.Set<ApplicationRole>()
                .Include(r => r.RoleClaims)
                .ApplyFilters(searchParam);
            
            // 排序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "-Id";
            query = LinqExtensions.OrderByBatch<ApplicationRole>(query, orderBy);

            // 分页
            var page = await PaginationList<ApplicationRole>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<ManagerRolesDto>>(page.Items);
            
            return PaginationList<ManagerRolesDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 添加一条记录
        /// </summary>
        public async Task<int> AddAsync(ManagerRolesEditDto modelDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);//连接数据库

            //检查名称是否重复
            if (await _context.Set<ApplicationRole>().AnyAsync(x => x.Name != null && x.Name.ToLower() == modelDto.Name.ToLower()))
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
        public async Task<bool> UpdateAsync(int id, ManagerRolesEditDto modelDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            //根据ID获取记录
            var model = await _roleManager.FindByIdAsync(id.ToString()) ?? throw new ResponseException(_textProvider.Get("System.ManagerRole.NotFound"));

            //检查名称是否重复
            if (await _context.Set<ApplicationRole>().AnyAsync(x => x.Name != null && x.Id != id && x.Name.ToLower() == modelDto.Name.ToLower()))
            {
                throw new ResponseException(_textProvider.Get("System.ManagerRole.DuplicateName"));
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
        public async Task<bool> PatchAsync(int id, JsonPatchDocument<ManagerRolesEditDto> patchDoc)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var model = await _roleManager.FindByIdAsync(id.ToString()) 
                ?? throw new ResponseException(_textProvider.Get("System.ManagerRole.NotFound"));

            var dtoToPatch = _mapper.Map<ManagerRolesEditDto>(model);
            
            patchDoc.ApplyTo(dtoToPatch);

            // 验证 DTO
            var validationContext = new ValidationContext(dtoToPatch);
            var validationResults = new List<ValidationResult>();
            if (!Validator.TryValidateObject(dtoToPatch, validationContext, validationResults, true))
            {
                 var errors = string.Join("; ", validationResults.Select(r => r.ErrorMessage));
                 throw new ResponseException(errors);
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
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var list = await _context.Set<ApplicationRole>().Where(funcWhere).ToListAsync();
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
            if (await _context.Set<ApplicationUserRole>().AnyAsync(x => roleIds.Contains(x.RoleId)))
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
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            var role = await _roleManager.FindByIdAsync(roleId.ToString())
                ?? throw new ResponseException(_textProvider.Get("System.ManagerRole.NotFound"));

            // 获取该角色当前所有权限 Claims
            var claims = await _roleManager.GetClaimsAsync(role);

            // Return permission strings directly
            var menuIds = claims
                .Where(c => !string.IsNullOrEmpty(c.Value))
                .Select(c => c.Value)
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
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var role = await _roleManager.FindByIdAsync(dto.RoleId.ToString())
                ?? throw new ResponseException(_textProvider.Get("System.ManagerRole.NotFound"));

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
                if (string.IsNullOrWhiteSpace(perm)) continue;

                // Handle "MenuName|Permission" format if sent by frontend
                var parts = perm.Split('|');
                var value = parts.Length > 1 ? parts[1] : parts[0];

                if (!string.IsNullOrWhiteSpace(value))
                {
                    // 过滤非法格式 (如 "view.show", "view.add" 等包含点的旧数据)
                    // 只允许小写字母、数字、下划线、冒号
                    if (!Regex.IsMatch(value, "^[a-z0-9_:]+$"))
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
            var oldClaims = await _context.Set<ApplicationRoleClaim>()
                                          .Where(rc => rc.RoleId == role.Id)
                                          .ToListAsync();

            // 批量删除旧 Claims
            if (oldClaims.Any())
            {
                _context.Set<ApplicationRoleClaim>().RemoveRange(oldClaims);
            }

            // 批量添加新 Claims
            if (newClaims.Any())
            {
                await _context.Set<ApplicationRoleClaim>().AddRangeAsync(newClaims);
            }

            // 保存更改
            await this.SaveAsync();

            // 更新 Role 以刷新 ConcurrencyStamp，促使缓存失效
            await _roleManager.UpdateAsync(role);
        }
        #endregion
    }
}
