using AutoMapper;
using AutoMapper.QueryableExtensions;
using Contracts;
using Contracts.Auth;
using Contracts.Notification;
using Core.Constants;
using Core.Enums;
using Core.Exceptions;
using Core.Extensions;
using Core.Helpers;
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
    /// 用户服务实现
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 负责用户账户管理
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public class IdentityUserService(AppDbContext context, ICacheService cacheService,
        IMapper mapper, IUserContext userContext, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager,
        DataImporterFactory importerFactory, ITextProvider textProvider,
        IConfigService configService, INotifyTemplateService notifyTemplateService, IEmailSender emailSender, IConfiguration configuration,
        IAuthSecurityService authSecurityService, IPermissionCacheService permissionCacheService,
        IPasswordComplexityValidator passwordComplexityValidator)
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
        private readonly IAuthSecurityService _authSecurityService = authSecurityService;
        private readonly IPermissionCacheService _permissionCacheService = permissionCacheService;
        private readonly IPasswordComplexityValidator _passwordComplexityValidator = passwordComplexityValidator;

        #region 查询与列表 (Query & List)

        /// <summary>
        /// 分页获取用户列表
        /// </summary>
        public async Task<PaginationList<IdentityUsersDto>> GetPageAsync(PageParameter pageParam, UserParameter searchParam)
        {
            // 权限控制：获取当前用户是否超管
            bool isSuperAdmin = _userContext.GetClaims().Any(static c => c.Type == ClaimTypes.Role && c.Value == "SuperAdmin");

            var query = BuildUserQuery(searchParam);

            // 只能查询比自己角色级别低或相等的（根据业务需求调整）
            // 如果不是超管，这里可能需要过滤掉超管账号，暂时保留逻辑框架但不再依赖 RoleType
            if (!isSuperAdmin)
            {
                // 排除超管角色
                query = query.Where(static x => x.UserRoles != null && !x.UserRoles.Any(static r => r.Role.Name == "SuperAdmin"));
            }

            // 排序
            query = !string.IsNullOrWhiteSpace(searchParam.OrderBy)
                ? LinqExtensions.OrderByBatch(query, searchParam.OrderBy)
                : query.OrderByDescending(static x => x.CreatedTime).ThenByDescending(static x => x.Id);

            // 分页
            var page = await PaginationList<ApplicationUser>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtos = _mapper.Map<List<IdentityUsersDto>>(page.Items);
            return PaginationList<IdentityUsersDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtos);
        }

        /// <summary>
        /// 获取导出数据
        /// </summary>
        public async Task<List<IdentityUsersDto>> GetAllForExportAsync(UserParameter searchParam)
        {
            //获取当前用户是否超管
            byte roleType = 1; //系统管理员
            if (_userContext.GetClaims().Any(c => c.Type == ClaimTypes.Role && c.Value == "SuperAdmin"))
            {
                roleType = 2; //超级管理员
            }

            var query = BuildUserQuery(searchParam);

            query = query.Where(x => x.UserRoles != null && x.UserRoles.Any(r => r.Role.RoleType <= roleType));

            if (!string.IsNullOrWhiteSpace(searchParam.OrderBy))
            {
                var orderBy = searchParam.OrderBy;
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
        /// 添加用户
        /// </summary>
        public async Task<IdentityUsersDto> AddAsync(IdentityUsersEditDto modelDto)
        {
            // 使用事务确保用户和角色信息的一致性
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

                // 后端强校验密码复杂度
                _passwordComplexityValidator.Validate(modelDto.Password);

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

                //创建用户对象（表合并后档案字段直接落在 User 表）
                var user = new ApplicationUser()
                {
                    UserName = modelDto.UserName,
                    Email = modelDto.Email,
                    PhoneNumber = modelDto.Phone,
                    Status = modelDto.Status,
                    OrgId = modelDto.OrgId,
                    RealName = modelDto.RealName,
                    Avatar = modelDto.Avatar,
                    IsAudit = modelDto.IsAudit,
                    ForceChangePassword = true,
                    LockoutEnabled = true
                };

                //HASH密码，保存用户
                var result = await _userManager.CreateAsync(user, modelDto.Password);
                if (!result.Succeeded)
                {
                    throw new ResponseException($"{result.Errors.FirstOrDefault()?.Description}");
                }

                // 补全用户编码（唯一性由 Id 保证），确保 GetInfo 等接口可用
                if (string.IsNullOrWhiteSpace(user.UserCode))
                {
                    user.UserCode = $"U{user.Id}";
                    await _userManager.UpdateAsync(user);
                }

                // 在 CreateAsync 成功后添加角色
                await _userManager.AddToRoleAsync(user, role.Name);

                // 提交事务
                await transaction.CommitAsync();

                //映射成DTO
                return _mapper.Map<IdentityUsersDto>(user);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// 修改用户
        /// </summary>
        public async Task<bool> UpdateAsync(int id, IdentityUsersEditDto modelDto)
        {
            //按用户ID查找
            var user = await _userManager.FindByIdAsync(id.ToString())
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

            // 2. 更新自定义字段（档案字段已上浮至 User 表）
            user.Status = modelDto.Status;
            user.OrgId = modelDto.OrgId;
            user.RealName = modelDto.RealName;
            user.Avatar = modelDto.Avatar;
            user.IsAudit = modelDto.IsAudit;

            // 如果用户被禁用，强制下线
            bool isLocked = user.Status == UserAccountStatus.Disable;
            if (isLocked)
            {
                user.RefreshToken = null;
                user.RefreshTokenExpiredTime = null;
            }

            // 保存用户字段
            var result = await _userManager.UpdateAsync(user);
            //异常错误提示
            if (!result.Succeeded)
            {
                throw new ResponseException($"{result.Errors.FirstOrDefault()?.Description}");
            }

            // 如果禁用，更新 SecurityStamp
            if (isLocked)
            {
                await _userManager.UpdateSecurityStampAsync(user);
            }

            //角色信息更新，查找该用户拥有的角色删除
            var userRoles = await _userManager.GetRolesAsync(user);
            // 角色是否发生变化：令牌中承载角色名，角色变更后必须即时失效
            bool rolesChanged = userRoles.Count != 1
                || !string.Equals(userRoles.FirstOrDefault(), role.Name, StringComparison.Ordinal);
            await _userManager.RemoveFromRolesAsync(user, userRoles);
            //添加新角色
            await _userManager.AddToRoleAsync(user, role.Name ?? string.Empty);

            //如果密码不为空，则重置密码
            var newPassword = modelDto.Password;
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                // 后端强校验密码复杂度
                _passwordComplexityValidator.Validate(newPassword);

                //生成token，用于重置密码
                string token = await _userManager.GeneratePasswordResetTokenAsync(user);
                //重置密码
                var resetResult = await _userManager.ResetPasswordAsync(user, token, newPassword);
                if (!resetResult.Succeeded)
                {
                    throw new ResponseException($"{resetResult.Errors.FirstOrDefault()?.Description}");
                }

                // 强制下线：清空刷新令牌并更新SecurityStamp
                user.RefreshToken = null;
                user.RefreshTokenExpiredTime = null;
                user.ForceChangePassword = true;
                await _userManager.UpdateSecurityStampAsync(user);
            }

            // 权限缓存清理：角色变更后旧的权限码必须失效
            if (rolesChanged)
            {
                await _permissionCacheService.ClearAsync(user.Id);
            }

            // 统一收口：禁用 / 改角色 / 重置密码 三种场景都要让存量 access token 立即失效
            if (isLocked || rolesChanged || !string.IsNullOrWhiteSpace(newPassword))
            {
                var reason = isLocked ? "管理员禁用账号"
                    : rolesChanged ? "管理员调整用户角色"
                    : "管理员重置用户密码";
                await _authSecurityService.KickoutAsync(user.Id, reason);
            }
            return true;
        }

        /// <summary>
        /// 批量更新状态
        /// </summary>
        public async Task<bool> UpdateStatusBatchAsync(IEnumerable<int> ids, int status)
        {
            var idList = ids.ToList();
            var count = await _context.Set<ApplicationUser>()
                .Where(x => idList.Contains(x.Id))
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.Status, (UserAccountStatus)status));

            // 状态变更联动：禁用立即踢出，恢复正常则清空登录失败计数
            foreach (var id in idList)
            {
                if ((UserAccountStatus)status == UserAccountStatus.Disable)
                {
                    await _authSecurityService.KickoutAsync(id, "管理员批量禁用账号");
                }
                else
                {
                    await _authSecurityService.ResetLoginFailuresAsync(id);
                }
            }

            return count > 0;
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                return false;
            }

            // 删除前先踢出：确保存量 access token 立即失效（删除后已无法按用户查询）
            await _authSecurityService.KickoutAsync(id, "管理员删除账号");

            //删除用户,角色
            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded;
        }

        /// <summary>
        /// 批量删除用户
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
        /// 解锁用户
        /// </summary>
        public async Task<bool> UnlockAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                return false;
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
                await _userManager.ResetAccessFailedCountAsync(user);
            }

            // 同步清空 Redis/内存 防爆破计数器，避免"解锁了但仍被计数拦下"
            await _authSecurityService.ResetLoginFailuresAsync(id);
            return true;
        }

        #endregion

        #region 导入与导出 (Import & Export)

        /// <summary>
        /// 批量导入
        /// </summary>
        public async Task<ImportResult<UserImportDto>> ImportAsync(Stream fileStream, string fileExtension)
        {
            var importer = _importerFactory.GetImporter(fileExtension);
            var result = await importer.ImportAsync<UserImportDto>(fileStream, UserImportConfig.GetColumns());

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
                ColumnMapping = UserImportConfig.GetColumns(),
                GetFieldDescription = UserImportConfig.GetFieldDescription,
                MinColumnWidth = 15,
                MaxColumnWidth = 40
            };
            return await importer.GenerateTemplateAsync(options);
        }

        /// <summary>
        /// 处理单行导入数据
        /// </summary>
        private async Task ProcessImportRowAsync(UserImportDto item, int rowIndex,
            Dictionary<string, ApplicationRole> roleMap,
            Dictionary<string, ApplicationRole> roleTitleMap,
            ImportResult<UserImportDto> result)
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

                // 创建用户（档案字段上浮至 User 表）
                user = new ApplicationUser
                {
                    UserName = item.UserName,
                    Email = item.Email,
                    PhoneNumber = item.Phone,
                    Status = status,
                    RealName = item.RealName,
                    SecurityStamp = Guid.NewGuid().ToString("N"),
                    ForceChangePassword = true
                };

                // 导入行显式给了密码才校验复杂度；兜底弱口令由 ForceChangePassword 强制首次改密兜住
                if (!string.IsNullOrWhiteSpace(item.Password))
                {
                    _passwordComplexityValidator.Validate(item.Password);
                }

                var password = !string.IsNullOrWhiteSpace(item.Password) ? item.Password : "123456";
                var createResult = await _userManager.CreateAsync(user, password);
                if (!createResult.Succeeded)
                {
                    throw new ResponseException(string.Join(",", createResult.Errors.Select(static e => e.Description)));
                }

                // 补全用户编码
                if (string.IsNullOrWhiteSpace(user.UserCode))
                {
                    user.UserCode = $"U{user.Id}";
                    await _userManager.UpdateAsync(user);
                }

                // 分配角色
                await _userManager.AddToRoleAsync(user, role.Name);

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
        /// 注册用户（公开注册入口，遵守"账户注册设置"中的开关、保留关键字、审核与间隔限制）
        /// </summary>
        public async Task<IdentityUsersDto> RegisterAsync(UserRegisterDto dto)
        {
            var registerConfig = await TryLoadAccountRegisterConfigAsync();

            // 1. 注册开关：0 开放注册 / 1 关闭注册
            if (registerConfig?.RegStatus == 1)
            {
                throw new ResponseException("系统已关闭注册，请联系管理员");
            }

            // 2. 用户名保留关键字校验
            EnsureUserNameNotReserved(dto.UserName, registerConfig);

            // 3. 用户名唯一性预校验
            if (await ExistsAsync<ApplicationUser>(x => x.UserName == dto.UserName))
            {
                throw new ResponseException("用户名已存在，请更换");
            }

            // 4. 同一 IP 的注册间隔限制
            await EnsureRegisterIntervalAsync(registerConfig);

            // 5. 解析默认注册角色（可配置，缺省为教师）
            var role = await ResolveRegisterRoleAsync();

            var modelDto = new IdentityUsersEditDto
            {
                UserName = dto.UserName,
                Password = dto.Password,
                RoleId = role.Id,
                // 开启人工审核时置为待审核，由管理员审核通过后方可登录
                Status = registerConfig?.RegVerify == 1 ? UserAccountStatus.PendingReview : UserAccountStatus.Normal
            };

            var created = await AddAsync(modelDto);

            // 6. 注册成功后才记录 IP，避免被恶意请求反复刷新间隔
            await MarkRegisterIntervalAsync(registerConfig);

            return created;
        }

        /// <summary>读出账户注册设置，未配置时返回 null（按"开放注册"的默认策略放行）</summary>
        private async Task<AccountRegisterConfig?> TryLoadAccountRegisterConfigAsync()
        {
            var jsonData = await _configService.QueryByTypeAsync(ConfigType.AccountRegister);
            if (jsonData == null || string.IsNullOrWhiteSpace(jsonData.JsonData))
            {
                return null;
            }

            return JsonHelper.ToJson<AccountRegisterConfig>(jsonData.JsonData);
        }

        /// <summary>校验用户名是否命中保留关键字（配置项 RegKeywords，逗号分隔）</summary>
        private static void EnsureUserNameNotReserved(string? userName, AccountRegisterConfig? config)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(config?.RegKeywords))
            {
                return;
            }

            var name = userName.Trim();
            var reserved = config.RegKeywords.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (reserved.Any(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ResponseException("该用户名不可注册，请更换");
            }
        }

        /// <summary>校验同一 IP 的注册间隔（配置项 RegCtrl，单位小时；0 表示不限制）</summary>
        private async Task EnsureRegisterIntervalAsync(AccountRegisterConfig? config)
        {
            var hours = config?.RegCtrl ?? 0;
            if (hours <= 0)
            {
                return;
            }

            var ip = _authSecurityService.GetClientInfo().Ip;
            if (string.IsNullOrWhiteSpace(ip))
            {
                return;
            }

            var lastTime = await _cacheService.GetAsync<DateTime?>(AuthCacheKeys.RegisterByIp(ip));
            if (lastTime.HasValue && lastTime.Value.AddHours(hours) > DateTime.Now)
            {
                throw new ResponseException($"同一 IP 注册过于频繁，请 {hours} 小时后再试");
            }
        }

        /// <summary>记录本次注册 IP 与时间，用于注册间隔限制</summary>
        private async Task MarkRegisterIntervalAsync(AccountRegisterConfig? config)
        {
            var hours = config?.RegCtrl ?? 0;
            if (hours <= 0)
            {
                return;
            }

            var ip = _authSecurityService.GetClientInfo().Ip;
            if (string.IsNullOrWhiteSpace(ip))
            {
                return;
            }

            await _cacheService.SetAsync(AuthCacheKeys.RegisterByIp(ip), DateTime.Now, TimeSpan.FromHours(hours));
        }

        /// <summary>解析默认注册角色：优先取配置 IdentitySettings:Register:DefaultRole，缺省为教师角色</summary>
        private async Task<ApplicationRole> ResolveRegisterRoleAsync()
        {
            var roleName = _configuration["IdentitySettings:Register:DefaultRole"];
            if (string.IsNullOrWhiteSpace(roleName))
            {
                roleName = RoleNames.Teacher;
            }

            var role = await _roleManager.FindByNameAsync(roleName);
            role ??= await QueryAsync<ApplicationRole>(x => x.Title == "教师");

            return role ?? throw new ResponseException(
                $"默认注册角色「{roleName}」不存在，请先在角色管理中创建该角色，或调整配置 IdentitySettings:Register:DefaultRole");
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
            // 后端强校验密码复杂度
            _passwordComplexityValidator.Validate(dto.NewPassword);

            var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
            if (!result.Succeeded)
            {
                throw new ResponseException(result.Errors.FirstOrDefault()?.Description ?? "重置密码失败");
            }

            // 重置密码后作废该用户全部旧凭证（含已签发的 access token）
            await _authSecurityService.KickoutAsync(user.Id, "邮箱找回重置密码");
        }

        #endregion

        #region 个人中心 (Personal Center)

        /// <summary>
        /// 获取当前登录用户资料（防 IDOR：不接受 userId 入参，一律取当前用户上下文）
        /// </summary>
        public async Task<AccountProfileDto> GetProfileAsync()
        {
            var user = await RequireCurrentUserAsync();
            return MapProfile(user);
        }

        /// <summary>
        /// 修改当前登录用户资料（仅开放姓名与头像，避免用户自行改角色/状态等敏感字段）
        /// </summary>
        public async Task<AccountProfileDto> UpdateProfileAsync(ProfileUpdateDto dto)
        {
            var user = await RequireCurrentUserAsync();

            if (dto.RealName != null)
            {
                user.RealName = string.IsNullOrWhiteSpace(dto.RealName) ? null : dto.RealName.Trim();
            }

            if (dto.Avatar != null)
            {
                user.Avatar = string.IsNullOrWhiteSpace(dto.Avatar) ? null : dto.Avatar.Trim();
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                throw new ResponseException($"{result.Errors.FirstOrDefault()?.Description}");
            }

            return MapProfile(user);
        }

        /// <summary>
        /// 账号注销（逻辑删除 + 唯一字段混淆 + 作废全部凭证）
        /// </summary>
        /// <remarks>
        /// 1. 不做物理删除，IsDeleted=1 后由全局查询过滤器屏蔽
        /// 2. 用户名/邮箱/手机号追加随机后缀，释放唯一索引占用，允许同号重新注册
        /// 3. 注销即时踢出，存量 access token 与 refresh token 一并失效
        /// </remarks>
        public async Task<bool> SelfCancelAccountAsync(AccountCancelDto dto)
        {
            if (dto == null || !dto.Confirm)
            {
                throw new ResponseException("请先确认注销操作");
            }

            var user = await RequireCurrentUserAsync();
            if (user.IsDeleted)
            {
                throw new ResponseException("账号已注销");
            }

            // 已设置密码的账号必须校验密码，防止会话被盗后恶意注销
            if (await _userManager.HasPasswordAsync(user))
            {
                if (string.IsNullOrWhiteSpace(dto.Password))
                {
                    throw new ResponseException("请输入登录密码");
                }

                if (!await _userManager.CheckPasswordAsync(user, dto.Password))
                {
                    throw new ResponseException("登录密码不正确");
                }
            }

            var suffix = $"_del_{DateTime.Now:yyyyMMddHHmmss}{Random.Shared.Next(1000, 9999)}";

            user.IsDeleted = true;
            user.DeletedTime = DateTime.Now;
            user.Status = UserAccountStatus.Disable;
            user.ForceChangePassword = false;

            user.UserName = AppendSuffix(user.UserName, suffix);
            user.NormalizedUserName = user.UserName?.ToUpperInvariant();
            user.Email = BuildDeletedEmail(user.Id, suffix);
            user.NormalizedEmail = user.Email?.ToUpperInvariant();
            user.PhoneNumber = AppendSuffix(user.PhoneNumber, suffix);
            user.RefreshToken = null;
            user.RefreshTokenExpiredTime = null;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                throw new ResponseException($"{result.Errors.FirstOrDefault()?.Description}");
            }

            await _userManager.UpdateSecurityStampAsync(user);

            // 注销后作废该用户全部凭证
            await _authSecurityService.KickoutAsync(user.Id, "用户自助注销账号");

            return true;
        }

        #endregion

        #region 私有辅助方法 (Private Helpers)

        /// <summary>
        /// 统一构建用户查询
        /// </summary>
        private IQueryable<ApplicationUser> BuildUserQuery(UserParameter? searchParam)
        {
            var ctx = _context;
            var q = ctx.Set<ApplicationUser>().AsQueryable();

            // 包含关联数据
#pragma warning disable CS8620 // 参数类型的引用类型可为 null 性存在差异
            q = q.Include(x => x.UserRoles).ThenInclude(ur => ur.Role)
                 .Include(x => x.Org);
#pragma warning restore CS8620

            if (searchParam == null)
            {
                return q;
            }

            // 关键词搜索
            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword.Trim();
                q = q.Where(x => (x.UserName != null && x.UserName.Contains(kw))
                              || (x.Email != null && x.Email.Contains(kw))
                              || (x.PhoneNumber != null && x.PhoneNumber.Contains(kw))
                              || (x.RealName != null && x.RealName.Contains(kw)));
            }

            // 角色筛选
            if (searchParam.RoleId.HasValue)
            {
                q = q.Where(x => x.UserRoles != null && x.UserRoles.Any(ur => ur.RoleId == searchParam.RoleId.Value));
            }

            // 组织筛选
            if (searchParam.OrgId.HasValue)
            {
                q = q.Where(x => x.OrgId == searchParam.OrgId.Value);
            }

            // 状态筛选
            if (searchParam.Status >= 0)
            {
                q = q.Where(x => x.Status == (UserAccountStatus)searchParam.Status);
            }

            // 锁定筛选
            if (searchParam.IsLocked.HasValue)
            {
                var now = DateTimeOffset.Now;
                q = searchParam.IsLocked.Value
                    ? q.Where(x => x.LockoutEnabled && x.LockoutEnd > now)
                    : q.Where(x => (!x.LockoutEnabled || x.LockoutEnd <= now || x.LockoutEnd == null));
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
                q = q.Where(x => x.LastLoginTime >= searchParam.LoginTimeStart.Value);
            }
            if (searchParam.LoginTimeEnd.HasValue)
            {
                q = q.Where(x => x.LastLoginTime <= searchParam.LoginTimeEnd.Value);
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

        /// <summary>取当前登录用户，未登录/超时直接抛令牌过期</summary>
        private async Task<ApplicationUser> RequireCurrentUserAsync()
        {
            var userId = _userContext.UserId;
            if (userId <= 0)
            {
                throw new ResponseException("尚未登录或已超时，请登录后操作", ErrorCode.TokenExpired);
            }

            return await _userManager.FindByIdAsync(userId.ToString())
                ?? throw new ResponseException("用户不存在或已删除");
        }

        /// <summary>用户实体 → 个人资料 DTO（联系方式的输出做脱敏处理）</summary>
        private static AccountProfileDto MapProfile(ApplicationUser user) => new()
        {
            Id = user.Id,
            UserCode = user.UserCode,
            UserName = user.UserName,
            RealName = user.RealName,
            Avatar = user.Avatar,
            Email = MaskEmail(user.Email),
            Phone = MaskPhone(user.PhoneNumber)
        };

        /// <summary>追加注销后缀，用于释放唯一字段占用</summary>
        private static string? AppendSuffix(string? value, string suffix)
            => string.IsNullOrWhiteSpace(value) ? value : $"{value}{suffix}";

        /// <summary>生成注销账号的占位邮箱，避免把非法邮箱格式写入库</summary>
        private static string BuildDeletedEmail(int userId, string suffix)
            => $"deleted_{userId}{suffix}@deleted.local";

        /// <summary>邮箱脱敏：ab***@domain.com</summary>
        private static string? MaskEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return email;
            }

            var at = email.IndexOf('@');
            if (at <= 0)
            {
                return "***";
            }

            var name = email[..at];
            var domain = email[at..];
            var head = name.Length <= 2 ? name[..1] : name[..2];
            return $"{head}***{domain}";
        }

        /// <summary>手机号脱敏：138****1234</summary>
        private static string? MaskPhone(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return phone;
            }

            return phone.Length >= 7 ? $"{phone[..3]}****{phone[^4..]}" : "****";
        }

        #endregion
    }
}
