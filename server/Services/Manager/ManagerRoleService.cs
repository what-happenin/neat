using AutoMapper;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using Common.Enums;
using Common.Extensions;
using Common.Helpers;
using DBFactory.Database;
using IServices.Manager;
using Model.Entities;
using Model.Dtos;
using Model.Dtos.Manager;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Model.Entities.System;
using Services.System;
using DBFactory.Extensions;
using System.Security.Claims;
using Microsoft.AspNetCore.JsonPatch;
using System.ComponentModel.DataAnnotations;
using Server.Common.Infrastructure.Localization.Abstractions;

namespace Services.Manager
{
    /// <summary>
    /// 管理员角色接口实现
    /// </summary>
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

            var claims = await _roleManager.GetClaimsAsync(role);

            // 提取权限标识 (Controller.Action)
            // ManagerMenuService 存储权限时，Type=MenuName, Value=Controller.Action
            // 过滤掉不包含 '.' 的 Claim (例如可能是其他类型的 Claim)
            var menuIds = claims
                .Where(c => c.Value.Contains('.'))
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
            // 获取所有菜单以匹配 Controller -> MenuName (Claim Type)
            var menus = await _context.Set<ManagerMenus>().ToListAsync();

            // 构造新的 Claims
            var newClaims = new List<Claim>();
            foreach (var perm in dto.MenuIds)
            {
                // perm 格式应为 "Controller.Action" (例如 "ManagerRole.Edit")
                var parts = perm.Split('.');
                if (parts.Length < 2) continue;

                var controller = parts[0];
                
                // 根据 Controller 查找对应的菜单名称 (作为 Claim Type)
                // 注意：若多个菜单使用相同 Controller，通常它们属于同一模块，任选一个匹配的 Menu Name 即可
                // ManagerMenuService 校验逻辑：x.Type == modelt.Name && x.Value == $"{modelt.Controller}.{item}"
                var menu = menus.FirstOrDefault(m => m.Controller == controller);

                if (menu != null && !string.IsNullOrEmpty(menu.Name))
                {
                    // Claim Type = 菜单标识(Name), Claim Value = 具体权限(Controller.Action)
                    newClaims.Add(new Claim(menu.Name, perm));
                }
            }

            // 获取并移除旧的权限 Claims
            var existingClaims = await _roleManager.GetClaimsAsync(role);
            if (existingClaims.Any())
            {
                // 移除所有现有 Claims (假设角色只存储权限 Claims)
                // 如果系统中有其他类型的 Claims 存储在角色上，这里需要加过滤条件
                foreach (var claim in existingClaims)
                {
                    await _roleManager.RemoveClaimAsync(role, claim);
                }
            }

            // 添加新 Claims
            if (newClaims.Any())
            {
                foreach (var claim in newClaims)
                {
                    await _roleManager.AddClaimAsync(role, claim);
                }
            }
        }
    }
}
