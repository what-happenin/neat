using AutoMapper;
using AutoMapper.QueryableExtensions;
using Contracts;
using Contracts.Notification;
using Core.Constants;
using Core.Enums;
using Core.Exceptions;
using Core.Extensions;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Email;
using Core.Infrastructure.IO.Factories;
using Core.Infrastructure.IO.Models;
using DataAccess.Database;
using Domain.Enums.System;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Server.Core.Infrastructure.Localization.Abstractions;
using System.Net;
using System.Security.Claims;
using Core.Abstractions.Auth;
using Core.Models;

namespace Services.Modules.Identity
{
    /// <summary>
    /// 管理员用户服务实现
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 负责管理员账户管理
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public class IdentityUserService(AppDbContext context, ICacheService cacheService,
        IMapper mapper, IUserContext userContext, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager,
        DataImporterFactory importerFactory, ITextProvider textProvider,
        IConfigService configService, INotifyTemplateService notifyTemplateService, IEmailSender emailSender, IConfiguration configuration)
        : BaseService(context, cacheService), IIdentityUserService
    {
        private readonly IMapper _mapper = mapper;
        private readonly IUserContext _userContext = userContext;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly DataImporterFactory _importerFactory = importerFactory;
        private readonly ITextProvider _textProvider = textProvider;
        private readonly IConfigService _configService = configService;
        private readonly INotifyTemplateService _notifyTemplateService = notifyTemplateService;
        private readonly IEmailSender _emailSender = emailSender;
        private readonly IConfiguration _configuration = configuration;

        #region 查询与列表 (Query & List)

        /// <summary>
        /// 分页获取管理员列表
        /// </summary>
        public async Task<PaginationList<IdentityUsersDto>> GetPageAsync(PageParameter pageParam, ManagerParameter searchParam)
        {
            // 权限控制：获取当前用户是否超管
            bool isSuperAdmin = _userContext.GetClaims().Any(static c => c.Type == ClaimTypes.Role && c.Value == "SuperAdmin");

            var query = BuildManagerQuery(searchParam);

            // 只能查询比自己角色级别低或相等的（根据业务需求调整）
            // 如果不是超管，这里可能需要过滤掉超管账号，暂时保留逻辑框架但不再依赖 RoleType
            if (!isSuperAdmin)
            {
                // 排除超管角色
                query = query.Where(static x => x.User != null && x.User.UserRoles != null && !x.User.UserRoles.Any(static r => r.Role.Name == "SuperAdmin"));
            }

            // 排序
            query = !string.IsNullOrWhiteSpace(searchParam.OrderBy)
                ? LinqExtensions.OrderByBatch(query, searchParam.OrderBy)
                : query.OrderByDescending(static x => x.CreatedTime).ThenByDescending(static x => x.Id);

            // 分页
            var page = await PaginationList<IdentityUsers>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtos = _mapper.Map<List<IdentityUsersDto>>(page.Items);
            return PaginationList<IdentityUsersDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtos);
        }

        /// <summary>
        /// 获取导出数据
        /// </summary>
        public async Task<List<IdentityUsersDto>> GetAllForExportAsync(ManagerParameter searchParam)
        {
            //获取当前用户是否超管
            byte roleType = 1; //系统管理员
            if (_userContext.GetClaims().Any(c => c.Type == ClaimTypes.Role && c.Value == "SuperAdmin"))
            {
                roleType = 2; //超级管理员
            }

            var query = BuildManagerQuery(searchParam);

            query = query.Where(x => x.User != null && x.User.UserRoles != null && x.User.UserRoles.Any(r => r.Role.RoleType <= roleType));

            if (!string.IsNullOrWhiteSpace(searchParam.OrderBy))
            {
                var orderBy = searchParam.OrderBy;
                if (orderBy.Contains("LastLoginTime", StringComparison.OrdinalIgnoreCase))
                {
                    orderBy = orderBy.Replace("LastLoginTime", "User.LastLoginTime", StringComparison.OrdinalIgnoreCase);
                }
                query = LinqExtensions.OrderByBatch(query, orderBy);
            }
            else
            {
                query = query.OrderByDescending(x => x.CreatedTime).ThenByDescending(x => x.Id);
            }

            // Take limit
            if (searchParam.Limit > 0)
            {
                query = query.Take(searchParam.Limit);
            }

            // ProjectTo 优化导出性能 (直接投影，减少内存占用)
            return await query.ProjectTo<IdentityUsersDto>(_mapper.ConfigurationProvider).ToListAsync();
        }

        #endregion

        #region 编辑与状态 (Edit & Status)

        /// <summary>
        /// 添加管理员
        /// </summary>
        public async Task<IdentityUsersDto> AddAsync(IdentityUsersEditDto modelDto)
        {
            // 使用事务确保用户和管理员信息的一致性
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                //检查角色是否存在
                var role = await _roleManager.FindByIdAsync(modelDto.RoleId.ToString())
                    ?? throw new ResponseException("指定的角色不存在");
                if (string.IsNullOrWhiteSpace(modelDto.Password))
                {
                    throw new ResponseException("密码不能为空");
                }

                // 新增前唯一性检查（必须）
                if (!string.IsNullOrWhiteSpace(modelDto.UserName)
                    && await _userManager.FindByNameAsync(modelDto.UserName) != null)
                {
                    throw new ResponseException("用户名已存在");
                }

                if (!string.IsNullOrWhiteSpace(modelDto.Email)
                    && await _userManager.FindByEmailAsync(modelDto.Email) != null)
                {
                    throw new ResponseException("邮箱已存在");
                }

                if (!string.IsNullOrWhiteSpace(modelDto.Phone)
                    && await _userManager.Users.AnyAsync(u => u.PhoneNumber == modelDto.Phone))
                {
                    throw new ResponseException("手机号已存在");
                }

                //创建用户对象
                var user = new ApplicationUser()
                {
                    UserName = modelDto.UserName,
                    Email = modelDto.Email,
                    PhoneNumber = modelDto.Phone,
                    Status = modelDto.Status,
                    OrgId = modelDto.OrgId,
                    ForceChangePassword = true,
                    LockoutEnabled = true
                };

                //将用户管理员信息关联
                //始终创建管理员信息表，即使是普通用户(RoleType=0)，以确保GetInfo等接口可用
                user.Manager = new IdentityUsers()
                {
                    UserId = user.Id,
                    Avatar = modelDto.Avatar,
                    RealName = modelDto.RealName,
                    IsAudit = modelDto.IsAudit,
                    CreatedTime = DateTime.Now,
                    OrgId = modelDto.OrgId
                };
                //HASH密码，保存用户
                var result = await _userManager.CreateAsync(user, modelDto.Password);
                if (!result.Succeeded)
                {
                    throw new ResponseException($"{result.Errors.FirstOrDefault()?.Description}");
                }

                // 在 CreateAsync 成功后添加角色
                await _userManager.AddToRoleAsync(user, role.Name);

                // 提交事务
                await transaction.CommitAsync();

                //映射成DTO
                return _mapper.Map<IdentityUsersDto>(user.Manager);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// 修改管理员
        /// </summary>
        public async Task<bool> UpdateAsync(int id, IdentityUsersEditDto modelDto)
        {
            //检查管理员信息是否存在
            var manager = await QueryAsync<IdentityUsers>(x => x.Id == id)
                ?? throw new ResponseException("管理员不存在或已删除");

            var user = await _userManager.FindByIdAsync(manager.UserId.ToString())
                ?? throw new ResponseException("用户不存在或已删除");

            //检查角色是否存在
            var role = await _roleManager.FindByIdAsync(modelDto.RoleId.ToString())
                ?? throw new ResponseException("指定的角色不存在");

            // 1. 使用 Identity 的 SetXXXAsync 方法更新字段 (会自动处理 Normalized 字段和唯一性检查)

            // UserName
            if (!string.IsNullOrWhiteSpace(modelDto.UserName)
                && modelDto.UserName != user.UserName)
            {
                var r = await _userManager.SetUserNameAsync(user, modelDto.UserName);
                if (!r.Succeeded)
                {
                    throw new ResponseException(r.Errors.First().Description);
                }
            }

            // Email
            if (!string.IsNullOrWhiteSpace(modelDto.Email)
                && modelDto.Email != user.Email)
            {
                var r = await _userManager.SetEmailAsync(user, modelDto.Email);
                if (!r.Succeeded)
                {
                    throw new ResponseException(r.Errors.First().Description);
                }
            }

            // Phone
            if (!string.IsNullOrWhiteSpace(modelDto.Phone)
                && modelDto.Phone != user.PhoneNumber)
            {
                var r = await _userManager.SetPhoneNumberAsync(user, modelDto.Phone);
                if (!r.Succeeded)
                {
                    throw new ResponseException(r.Errors.First().Description);
                }
            }

            // 2. 更新自定义字段
            user.Status = modelDto.Status;
            user.OrgId = modelDto.OrgId;

            // 如果用户被锁定，强制下线
            bool isLocked = user.Status == UserAccountStatus.Disable;
            if (isLocked)
            {
                user.RefreshToken = null;
                user.RefreshTokenExpiredTime = null;
            }

            //管理员信息
            manager.Avatar = modelDto.Avatar;
            manager.RealName = modelDto.RealName;
            manager.IsAudit = modelDto.IsAudit;

            user.Manager = manager;

            // 确保 Status 和 Manager 字段被保存
            var result = await _userManager.UpdateAsync(user);
            //异常错误提示
            if (!result.Succeeded)
            {
                throw new ResponseException($"{result.Errors.FirstOrDefault()?.Description}");
            }

            // 如果锁定，更新 SecurityStamp
            if (isLocked)
            {
                await _userManager.UpdateSecurityStampAsync(user);
            }

            //角色信息更新，查找该用户拥有的角色删除
            var userRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, userRoles);
            //添加新角色
            await _userManager.AddToRoleAsync(user, role.Name ?? string.Empty);

            //如果密码不为空，则重置密码
            if (!string.IsNullOrWhiteSpace(modelDto.Password))
            {
                //生成token，用于重置密码
                string token = await _userManager.GeneratePasswordResetTokenAsync(user);
                //重置密码
                await _userManager.ResetPasswordAsync(user, token, modelDto.Password);

                // 强制下线：清空刷新令牌并更新SecurityStamp
                user.RefreshToken = null;
                user.RefreshTokenExpiredTime = null;
                user.ForceChangePassword = true;
                await _userManager.UpdateSecurityStampAsync(user);
            }
            return true;
        }

        /// <summary>
        /// 批量更新状态
        /// </summary>
        public async Task<bool> UpdateStatusBatchAsync(IEnumerable<int> ids, int status)
        {
            var userIds = await _context.Set<IdentityUsers>()
                .Where(x => ids.Contains(x.Id))
                .Select(x => x.UserId)
                .ToListAsync();

            if (!userIds.Any())
            {
                return false;
            }

            await _context.Set<ApplicationUser>()
                .Where(x => userIds.Contains(x.Id))
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.Status, (UserAccountStatus)status));

            return true;
        }

        /// <summary>
        /// 删除管理员
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var manager = await QueryAsync<IdentityUsers>(x => x.Id == id);
            if (manager == null)
            {
                return false;
            }

            //检查管理员信息是否存在
            var user = await _userManager.FindByIdAsync(manager.UserId.ToString());
            if (user == null)
            {
                // Only delete manager?
                await base.DeleteAsync<IdentityUsers>(x => x.Id == manager.Id);
                return true;
            }

            //删除管理员,角色,用户
            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded;
        }

        /// <summary>
        /// 批量删除管理员
        /// </summary>
        public async Task<bool> DeleteBatchAsync(IEnumerable<int> ids)
        {
            foreach (var id in ids)
            {
                await DeleteAsync(id);
            }
            return true;
        }

        /// <summary>
        /// 解锁管理员
        /// </summary>
        public async Task<bool> UnlockAsync(int id)
        {
            var manager = await QueryAsync<IdentityUsers>(x => x.Id == id);
            if (manager == null)
            {
                return false;
            }

            var user = await _userManager.FindByIdAsync(manager.UserId.ToString());
            if (user == null)
            {
                return false;
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
                await _userManager.ResetAccessFailedCountAsync(user);
            }
            return true;
        }

        #endregion

        #region 导入与导出 (Import & Export)

        /// <summary>
        /// 批量导入
        /// </summary>
        public async Task<ImportResult<ManagerImportDto>> ImportAsync(Stream fileStream, string fileExtension)
        {
            var importer = _importerFactory.GetImporter(fileExtension);
            var result = await importer.ImportAsync<ManagerImportDto>(fileStream, ManagerImportConfig.GetColumns());

            if (result.SuccessData.Any())
            {
                // 预先加载所有角色
                var allRoles = await _roleManager.Roles.ToListAsync();
                var roleMap = allRoles
                    .Where(static r => !string.IsNullOrEmpty(r.Name))
                    .ToDictionary(static r => r.Name!, static r => r, StringComparer.OrdinalIgnoreCase);
                var roleTitleMap = allRoles
                    .Where(static r => !string.IsNullOrEmpty(r.Title))
                    .ToDictionary(static r => r.Title!, static r => r, StringComparer.OrdinalIgnoreCase);

                int rowIndex = 1; // 假设第一行是标题
                foreach (var item in result.SuccessData)
                {
                    rowIndex++;
                    await ProcessImportRowAsync(item, rowIndex, roleMap, roleTitleMap, result);
                }

                // 清空成功数据，避免返回过大
                result.SuccessData.Clear();
            }
            return result;
        }

        /// <summary>
        /// 生成导入模板
        /// </summary>
        public async Task<ExportResult> GenerateTemplateAsync(string format)
        {
            var importer = _importerFactory.GetImporter("." + format);
            var options = new TemplateOptions
            {
                ColumnMapping = ManagerImportConfig.GetColumns(),
                GetFieldDescription = ManagerImportConfig.GetFieldDescription,
                MinColumnWidth = 15,
                MaxColumnWidth = 40
            };
            return await importer.GenerateTemplateAsync(options);
        }

        /// <summary>
        /// 处理单行导入数据
        /// </summary>
        private async Task ProcessImportRowAsync(ManagerImportDto item, int rowIndex,
            Dictionary<string, ApplicationRole> roleMap,
            Dictionary<string, ApplicationRole> roleTitleMap,
            ImportResult<ManagerImportDto> result)
        {
            // 使用事务确保单行数据一致性
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 查找角色
                ApplicationRole? role = null;
                if (!string.IsNullOrWhiteSpace(item.RoleName))
                {
                    if (roleMap.TryGetValue(item.RoleName, out var r1))
                    {
                        role = r1;
                    }
                    else if (roleTitleMap.TryGetValue(item.RoleName, out var r2))
                    {
                        role = r2;
                    }
                }

                if (role == null)
                {
                    throw new ResponseException($"角色[{item.RoleName}]不存在");
                }

                // 查找用户
                var user = await _userManager.FindByNameAsync(item.UserName);
                if (user != null)
                {
                    result.Errors.Add(new ImportError(rowIndex, "用户名", $"用户[{item.UserName}]已存在"));
                    return;
                }

                // 转换状态
                UserAccountStatus status = ParseStatus(item.Status);

                // 创建用户
                user = new ApplicationUser
                {
                    UserName = item.UserName,
                    Email = item.Email,
                    PhoneNumber = item.Phone,
                    Status = status,
                    SecurityStamp = Guid.NewGuid().ToString("N"),
                    ForceChangePassword = true
                };

                var password = !string.IsNullOrWhiteSpace(item.Password) ? item.Password : "123456";
                var createResult = await _userManager.CreateAsync(user, password);
                if (!createResult.Succeeded)
                {
                    throw new ResponseException(string.Join(",", createResult.Errors.Select(static e => e.Description)));
                }

                // 分配角色
                await _userManager.AddToRoleAsync(user, role.Name);

                // 创建管理员信息
                var manager = new IdentityUsers
                {
                    UserId = user.Id,
                    RealName = item.RealName,
                    CreatedTime = DateTime.Now,
                    IsAudit = 0,
                    IsSuperAdmin = false
                };

                // 使用当前服务的上下文保存管理员信息
                await _context.Set<IdentityUsers>().AddAsync(manager);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                result.Errors.Add(new ImportError(rowIndex, "系统错误", ex.Message));
            }
        }

        #endregion

        #region 注册与安全 (Auth & Security)

        /// <summary>
        /// 注册管理员
        /// </summary>
        public async Task<IdentityUsersDto> RegisterManagerAsync(ManagerRegisterDto dto)
        {
            // 用户名预校验
            if (await ExistsAsync<ApplicationUser>(x => x.UserName == dto.UserName))
            {
                throw new ResponseException("用户名已存在，请更换");
            }

            // 查找 Teacher 角色
            var role = await _roleManager.FindByNameAsync(RoleNames.Teacher);
            role ??= await QueryAsync<ApplicationRole>(x => x.Title == "教师");
            if (role == null)
            {
                throw new ResponseException("教师角色未初始化，请联系管理员");
            }

            var modelDto = new IdentityUsersEditDto
            {
                UserName = dto.UserName,
                Password = dto.Password,
                RoleId = role.Id,
                Status = 0
            };

            return await AddAsync(modelDto);
        }

        /// <summary>
        /// 忘记密码
        /// </summary>
        public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                // 为了安全，可能不需要明确告知用户不存在，但在API中通常会告知
                throw new ResponseException("该邮箱未注册或不存在，请检查后重试。", ErrorCode.NotFound, 404);
            }

            // 生成 Token
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // 读取站点和邮件配置
            var siteConfig = await _configService.GetAsync<SiteBaseConfig>();
            var emailConfig = await _configService.GetAsync<EmailConfig>();
            var emailPassword = _configuration["Email:Password"];

            if (string.IsNullOrEmpty(emailConfig.EmailSmtp) || string.IsNullOrEmpty(emailConfig.EmailFrom) || string.IsNullOrEmpty(emailPassword))
            {
                throw new ResponseException("系统邮件配置不完整，请联系管理员。");
            }

            // 生成重置链接
            var resetLink = $"{siteConfig.WebUrl?.TrimEnd('/')}/#/account/forgot-password?email={WebUtility.UrlEncode(dto.Email)}&token={WebUtility.UrlEncode(token)}";

            // 从通知模板读取
            string subject;
            string body;

            var template = await _notifyTemplateService.QueryAsync<Domain.Entities.Notification.NotifyTemplate>(
                static x => x.Type == 1
                     && x.CallIndex != null
                     && EF.Functions.Like(x.CallIndex, "manager_forgot_password"));

            var tokens = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
            {
                ["ResetLink"] = resetLink,
                ["Email"] = dto.Email,
                ["UserName"] = user.UserName ?? dto.Email
            };

            if (template != null)
            {
                subject = ReplaceTokens(template.Title, tokens);
                body = ReplaceTokens(template.Content, tokens);
            }
            else
            {
                // Fallback
                subject = "重置您的密码";
                body = $"请点击以下链接重置密码：<a href='{resetLink}'>{resetLink}</a>";
            }

            var emailOptions = new EmailOptions
            {
                Host = emailConfig.EmailSmtp,
                Port = emailConfig.EmailPort.GetValueOrDefault(),
                UseSsl = emailConfig.EmailSSL > 0,
                UserName = emailConfig.EmailUserName,
                Password = emailPassword,
                FromName = emailConfig.EmailNickname,
                FromAddress = emailConfig.EmailFrom
            };

            await _emailSender.SendAsync(emailOptions, dto.Email, subject, body);
        }

        /// <summary>
        /// 重置密码
        /// </summary>
        public async Task ResetPasswordAsync(ResetPasswordByEmailDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                // 同样避免邮箱枚举
                return;
            }
            var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
            if (!result.Succeeded)
            {
                throw new ResponseException(result.Errors.FirstOrDefault()?.Description ?? "重置密码失败");
            }
            // 可选：使刷新令牌失效/登出所有会话
        }

        #endregion

        #region 私有辅助方法 (Private Helpers)

        /// <summary>
        /// 统一构建管理员查询
        /// </summary>
        private IQueryable<IdentityUsers> BuildManagerQuery(ManagerParameter? searchParam)
        {
            var ctx = _context;
            var q = ctx.Set<IdentityUsers>().AsQueryable();

            // 包含关联数据
#pragma warning disable CS8620 // 参数类型的引用类型可为 null 性存在差异
            q = q.Include(x => x.User).ThenInclude(x => x.UserRoles).ThenInclude(ur => ur.Role)
                 .Include(x => x.User).ThenInclude(x => x.Org);
#pragma warning restore CS8620

            if (searchParam == null)
            {
                return q;
            }

            // 关键词搜索
            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword.Trim();
                q = q.Where(x => (x.User != null && x.User.UserName != null && x.User.UserName.Contains(kw))
                              || (x.User != null && x.User.Email != null && x.User.Email.Contains(kw))
                              || (x.User != null && x.User.PhoneNumber != null && x.User.PhoneNumber.Contains(kw))
                              || (x.RealName != null && x.RealName.Contains(kw)));
            }

            // 角色筛选
            if (searchParam.RoleId.HasValue)
            {
                q = q.Where(x => x.User != null && x.User.UserRoles != null && x.User.UserRoles.Any(ur => ur.RoleId == searchParam.RoleId.Value));
            }

            // 组织筛选
            if (searchParam.OrgId.HasValue)
            {
                q = q.Where(x => x.User != null && x.User.OrgId == searchParam.OrgId.Value);
            }

            // 状态筛选
            if (searchParam.Status >= 0)
            {
                // Assuming ApplicationUser.Status is byte/int
                q = q.Where(x => x.User != null && x.User.Status == (UserAccountStatus)searchParam.Status);
            }

            // 锁定筛选
            if (searchParam.IsLocked.HasValue)
            {
                var now = DateTimeOffset.Now;
                q = searchParam.IsLocked.Value
                    ? q.Where(x => x.User != null && x.User.LockoutEnabled && x.User.LockoutEnd > now)
                    : q.Where(x => x.User != null && (!x.User.LockoutEnabled || x.User.LockoutEnd <= now || x.User.LockoutEnd == null));
            }

            // 创建时间范围
            if (searchParam.CreateTimeStart.HasValue)
            {
                q = q.Where(x => x.CreatedTime >= searchParam.CreateTimeStart.Value);
            }
            if (searchParam.CreateTimeEnd.HasValue)
            {
                q = q.Where(x => x.CreatedTime <= searchParam.CreateTimeEnd.Value);
            }

            // 登录时间范围
            if (searchParam.LoginTimeStart.HasValue)
            {
                q = q.Where(x => x.User != null && x.User.LastLoginTime >= searchParam.LoginTimeStart.Value);
            }
            if (searchParam.LoginTimeEnd.HasValue)
            {
                q = q.Where(x => x.User != null && x.User.LastLoginTime <= searchParam.LoginTimeEnd.Value);
            }

            return q;
        }

        private static UserAccountStatus ParseStatus(string? statusStr)
        {
            if (string.IsNullOrWhiteSpace(statusStr))
            {
                return UserAccountStatus.Normal;
            }

            return statusStr switch
            {
                "待验证" => UserAccountStatus.PendingVerification,
                "待审核" => UserAccountStatus.PendingReview,
                "锁定" => UserAccountStatus.Disable,
                _ => UserAccountStatus.Normal
            };
        }

        private static string ReplaceTokens(string? text, IDictionary<string, string> tks)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            foreach (var kv in tks)
            {
                text = text.Replace("{" + kv.Key + "}", kv.Value, StringComparison.InvariantCulture);
            }
            return text;
        }

        #endregion
    }
}
