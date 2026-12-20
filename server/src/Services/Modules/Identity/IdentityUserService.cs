using AutoMapper;
using AutoMapper.QueryableExtensions;
using Contracts;
using Contracts.Modules.Auth;
using Contracts.Modules.Notification;
using Core.Constants;
using Core.Enums;
using Core.Exceptions;
using Core.Extensions;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Email;
using Core.Infrastructure.IO.Factories;
using Core.Infrastructure.IO.Models;
using DataAccess.Repositories;
using Domain.Enums.System;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Server.Core.Infrastructure.Localization.Abstractions;
using System.Net;
using System.Security.Claims;
using Core.Infrastructure.Security.Masking;
using Core.Infrastructure.Security.Context;
using Core.Models;
using Services.Foundation.Security;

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
    public class IdentityUserService(Repository repository, ICacheService cacheService,
        IMapper mapper, IUserContext userContext, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager,
        DataImporterFactory importerFactory, ITextProvider textProvider,
        IConfigService configService, INotifyTemplateService notifyTemplateService, IEmailSender emailSender, IConfiguration configuration,
        IAuthSessionService authSessionService, IPermissionService permissionService,
        IPasswordComplexityValidator passwordComplexityValidator, IUnitOfWork unitOfWork)
        : BaseService(repository, cacheService), IIdentityUserService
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
        private readonly IAuthSessionService _authSessionService = authSessionService;
        private readonly IPermissionService _permissionService = permissionService;
        private readonly IPasswordComplexityValidator _passwordComplexityValidator = passwordComplexityValidator;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        #region 查询与列表 (Query & List)

        /// <summary>
        /// 分页获取用户列表
        /// </summary>
        public async Task<PaginationList<IdentityUsersDto>> GetPageAsync(PageParameter pageParam, UserParameter searchParam)
        {
            // 权限控制：获取当前用户是否超管
            bool isSuperAdmin = _userContext.GetClaims().Any(static c => c.Type == ClaimTypes.Role && c.Value == RoleNames.SuperAdmin);

            var query = BuildUserQuery(searchParam);

            // 只能查询比自己角色级别低或相等的（根据业务需求调整）
            // 如果不是超管，这里可能需要过滤掉超管账号，暂时保留逻辑框架但不再依赖 RoleType
            if (!isSuperAdmin)
            {
                // 排除超管角色
                query = query.Where(static x => x.UserRoles != null && !x.UserRoles.Any(static r => r.Role.Name == RoleNames.SuperAdmin));
            }

            // 排序
            query = !string.IsNullOrWhiteSpace(searchParam.OrderBy)
                ? LinqExtensions.OrderByBatch(query, searchParam.OrderBy)
                : query.OrderByDescending(static x => x.CreatedTime).ThenByDescending(static x => x.Id);

            // 分页
            var page = await PaginationList<ApplicationUser>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtos = _mapper.Map<List<IdentityUsersDto>>(page.Items);
            MaskContactFields(dtos);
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
            var result = await query.ProjectTo<IdentityUsersDto>(_mapper.ConfigurationProvider).ToListAsync();
            // FR-8 导出链路与接口输出同口径脱敏：手机/邮箱导出文件为掩码形态
            MaskContactFields(result);
            return result;
        }

        /// <summary>
        /// 对列表/导出 DTO 的手机、邮箱字段应用统一脱敏（FR-8）。
        /// <para>仅"展示/导出"路径调用；编辑回填（GetUserAsync）保持明文方便回显。</para>
        /// </summary>
        private static void MaskContactFields(List<IdentityUsersDto> dtos)
        {
            foreach (var dto in dtos)
            {
                dto.Phone = SensitiveDataMasker.MaskPhone(dto.Phone);
                dto.Email = SensitiveDataMasker.MaskEmail(dto.Email);
            }
        }

        /// <summary>
        /// 按 ID 取用户实体（可选加载角色及角色详情）
        /// </summary>
        public async Task<ApplicationUser?> GetEntityAsync(int id, bool includeRoles = false)
        {
            if (!includeRoles)
            {
                return await _repository.QueryAsync<ApplicationUser>(x => x.Id == id);
            }

#pragma warning disable CS8620 // 参数类型的引用类型可为 null 性存在差异
            return await _repository.Query<ApplicationUser>()
                .Include(x => x.UserRoles)
                .ThenInclude(ur => ur.Role)
                .Include(x => x.Position)
                .FirstOrDefaultAsync(x => x.Id == id);
#pragma warning restore CS8620
        }

        /// <summary>
        /// 持久化已有用户实体的变更
        /// </summary>
        public async Task<bool> UpdateEntityAsync(ApplicationUser entity)
            => await _repository.UpdateAsync(entity);

        #endregion

        #region 编辑与状态 (Edit & Status)

        /// <summary>
        /// 添加用户
        /// </summary>
        /// <remarks>
        /// 初始密码策略：
        /// 1. 管理端建号（useSubmittedPassword=false，D-1）：统一走「全局默认密码」创建，忽略 DTO 里的 Password 字段，
        ///    需要自定义初始密码用「重置密码」操作；是否标记强制首次改密由全局开关（EnableForcePasswordChange）控制。
        /// 2. 公开注册（useSubmittedPassword=true）：尊重用户提交的密码，并按动态安全策略档位校验复杂度
        ///    （IdentityUserService.AddAsync 是注册/建号密码校验的统一收口，见 UserRegisterDto 备注）；
        ///    密码是用户自己定的，**不打强制改密标**。
        /// </remarks>
        public async Task<IdentityUsersDto> AddAsync(IdentityUsersEditDto modelDto, bool useSubmittedPassword = false)
        {
            // 事务仅在无外层事务时自建，确保用户和角色信息的一致性。
            // SQL Server 不允许同一连接嵌套事务，无条件开启会让本方法无法被组合调用（批量导入 / 集成测试的外层事务）。
            var ownsTransaction = await BeginTransactionIfNeededAsync();
            try
            {
                //检查角色是否存在
                var role = await _roleManager.FindByIdAsync(modelDto.RoleId.ToString())
                    ?? throw new ResponseException(_textProvider.Get("Identity.User.RoleNotFound"));

                // 岗位存在性校验：PositionId 非空时岗位必须存在（避免 FK 失败抛 500，改为明确 400）
                if (modelDto.PositionId.HasValue
                    && !await _repository.ExistsAsync<Position>(x => x.Id == modelDto.PositionId.Value))
                {
                    throw new ResponseException(_textProvider.Get("Identity.User.PositionNotFound"));
                }

                // 初始密码解析：公开注册用提交密码（空白直接拒绝，防回落默认密码造成弱口令接管），管理端建号回退默认密码（D-1）
                var initialPassword = modelDto.Password;
                if (useSubmittedPassword)
                {
                    if (string.IsNullOrWhiteSpace(initialPassword))
                    {
                        throw new ResponseException(_textProvider.Get("Foundation.Password.Required"));
                    }

                    await _passwordComplexityValidator.ValidateAsync(initialPassword);
                }
                else
                {
                    initialPassword = await GetAccountSettingAsync();
                    if (string.IsNullOrWhiteSpace(initialPassword))
                    {
                        throw new ResponseException(_textProvider.Get("Identity.User.DefaultPasswordNotConfigured"));
                    }
                }

                // 新增前唯一性检查（必须）
                if (!string.IsNullOrWhiteSpace(modelDto.UserName)
                    && await _userManager.FindByNameAsync(modelDto.UserName) != null)
                {
                    throw new ResponseException(_textProvider.Get("Identity.User.UsernameExists"));
                }

                if (!string.IsNullOrWhiteSpace(modelDto.Email)
                    && await _userManager.FindByEmailAsync(modelDto.Email) != null)
                {
                    throw new ResponseException(_textProvider.Get("Identity.User.EmailExists"));
                }

                if (!string.IsNullOrWhiteSpace(modelDto.Phone)
                    && await _userManager.Users.AnyAsync(u => u.PhoneNumber == modelDto.Phone))
                {
                    throw new ResponseException(_textProvider.Get("Identity.User.PhoneExists"));
                }

                //创建用户对象（表合并后档案字段直接落在 User 表）
                var user = new ApplicationUser()
                {
                    UserName = modelDto.UserName,
                    Email = modelDto.Email,
                    PhoneNumber = modelDto.Phone,
                    Status = modelDto.Status,
                    OrgId = modelDto.OrgId,
                    PositionId = modelDto.PositionId,
                    RealName = modelDto.RealName,
                    Avatar = modelDto.Avatar,
                    IsAudit = modelDto.IsAudit,
                    // 是否强制首次改密：仅「管理员建号/导入」等非用户自设密码场景生效（D-4）；
                    // 公开注册（useSubmittedPassword=true）用自己的密码且已过复杂度校验，强制改密无意义
                    ForceChangePassword = !useSubmittedPassword && await IsForcePasswordChangeEnabledAsync(),
                    LockoutEnabled = true
                };

                //HASH密码，保存用户
                var result = await _userManager.CreateAsync(user, initialPassword);
                if (!result.Succeeded)
                {
                    throw BuildCreateUserFailedException(result);
                }

                // 补全用户编码（唯一性由 Id 保证），确保 GetInfo 等接口可用
                if (string.IsNullOrWhiteSpace(user.UserCode))
                {
                    user.UserCode = $"U{user.Id}";
                    await _userManager.UpdateAsync(user);
                }

                // 在 CreateAsync 成功后添加角色
                await _userManager.AddToRoleAsync(user, role.Name);

                // 提交自建事务（复用外层事务时由外层统一提交/回滚）
                if (ownsTransaction)
                {
                    await _unitOfWork.CommitAsync();
                }

                //映射成DTO
                return _mapper.Map<IdentityUsersDto>(user);
            }
            catch
            {
                if (ownsTransaction)
                {
                    await _unitOfWork.RollbackAsync();
                }
                throw;
            }
        }

        /// <summary>
        /// 读取账号设置里的默认密码（D-3：配置三同步的消费端）。
        /// </summary>
        private async Task<string?> GetAccountSettingAsync()
        {
            var config = await _configService.GetAsync<SecurityPolicyConfig>();
            return config.DefaultPassword;
        }

        /// <summary>
        /// 读取强制首次改密开关（走数据库动态配置 SecurityPolicyConfig；原 appsettings 键已移除）
        /// </summary>
        private async Task<bool> IsForcePasswordChangeEnabledAsync()
        {
            var config = await _configService.GetAsync<SecurityPolicyConfig>();
            return config.EnableForcePasswordChange;
        }

        /// <summary>
        /// 修改用户
        /// </summary>
        /// <remarks>
        /// 编辑不携带密码（D-1）：DTO.Password 一律忽略（防越权改密），改密只能走「重置密码」或用户自助改密。
        /// </remarks>
        public async Task<bool> UpdateAsync(int id, IdentityUsersEditDto modelDto)
        {
            var user = await _userManager.FindByIdAsync(id.ToString())
                ?? throw new ResponseException(_textProvider.Get("Common.UserNotFound"));
            var role = await _roleManager.FindByIdAsync(modelDto.RoleId.ToString())
                ?? throw new ResponseException(_textProvider.Get("Identity.User.RoleNotFound"));

            // 岗位存在性校验：与 AddAsync 同口径，避免 FK 失败抛 500
            if (modelDto.PositionId.HasValue
                && !await _repository.ExistsAsync<Position>(x => x.Id == modelDto.PositionId.Value))
            {
                throw new ResponseException(_textProvider.Get("Identity.User.PositionNotFound"));
            }

            var ownsTransaction = await BeginTransactionIfNeededAsync();
            try
            {
                var userDisabled = await UpdateProfileAsync(user, modelDto);
                var rolesChanged = await SyncUserRolesAsync(user, role);

                if (ownsTransaction)
                {
                    await _unitOfWork.CommitAsync();
                }

                await HandleSecuritySideEffectsAsync(user, userDisabled, rolesChanged, passwordChanged: false);
                return true;
            }
            catch
            {
                if (ownsTransaction)
                {
                    await _unitOfWork.RollbackAsync();
                }

                throw;
            }
        }

        /// <summary>
        /// 批量更新状态
        /// </summary>
        public async Task<bool> UpdateStatusBatchAsync(IEnumerable<int> ids, int status)
        {
            var idList = ids.ToList();
            var count = await _repository.ExecuteUpdateAsync<ApplicationUser>(
                x => idList.Contains(x.Id),
                s => s.SetProperty(u => u.Status, (UserAccountStatus)status));

            // 状态变更联动：禁用立即踢出，恢复正常则清空登录失败计数
            foreach (var id in idList)
            {
                if ((UserAccountStatus)status == UserAccountStatus.Disable)
                {
                    await _authSessionService.KickoutAsync(id, "管理员批量禁用账号");
                }
                else
                {
                    await _authSessionService.ResetLoginFailuresAsync(id);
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
            await _authSessionService.KickoutAsync(id, "管理员删除账号");

            // 迁移脚本不生成外键，数据库层面没有级联删除，必须先显式清理关联数据
            await CleanupUserRelationsAsync(id);

            //删除用户,角色
            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded;
        }

        /// <summary>
        /// 按需开启事务：仅当当前上下文没有活跃事务时才自建。
        /// </summary>
        /// <remarks>
        /// SQL Server 同一连接不支持嵌套事务，无条件 <c>BeginTransaction</c> 会让调用方无法在
        /// 外层事务（批量导入、集成测试的测试事务等）内组合使用本服务。
        /// </remarks>
        /// <returns>true 表示本次由本方法自建事务（需由调用方提交/回滚）；复用外层事务时返回 false</returns>
        private async Task<bool> BeginTransactionIfNeededAsync()
        {
            if (_unitOfWork.HasActiveTransaction)
            {
                return false;
            }

            await _unitOfWork.BeginTransactionAsync();
            return true;
        }

        /// <summary>
        /// 清理用户的关联数据（角色绑定 / 声明 / 三方登录 / 令牌）
        /// </summary>
        /// <remarks>
        /// 迁移脚本禁用了外键生成 → 数据库无级联删除 → 仅删用户会残留孤儿数据，
        /// 表现为"角色删不掉（提示角色仍被用户占用）"等脏数据问题。
        /// </remarks>
        private async Task CleanupUserRelationsAsync(int userId)
        {
            var roleBindings = await _repository.Query<ApplicationUserRole>().Where(x => x.UserId == userId).ToListAsync();
            var claims = await _repository.Query<ApplicationUserClaim>().Where(x => x.UserId == userId).ToListAsync();
            var logins = await _repository.Query<ApplicationUserLogin>().Where(x => x.UserId == userId).ToListAsync();
            var tokens = await _repository.Query<ApplicationUserToken>().Where(x => x.UserId == userId).ToListAsync();

            if (roleBindings.Count + claims.Count + logins.Count + tokens.Count == 0)
            {
                return;
            }

            await _repository.DeleteRangeAsync(roleBindings, autoSave: false);
            await _repository.DeleteRangeAsync(claims, autoSave: false);
            await _repository.DeleteRangeAsync(logins, autoSave: false);
            await _repository.DeleteRangeAsync(tokens, autoSave: false);
            await SaveAsync();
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
        /// <remarks>
        /// D-3 三清：解锁需同时清 <c>IsManualLocked</c>（手动锁）、<c>LockoutEnd</c>（Identity 展示镜像）、
        /// <c>AccessFailedCount</c>（失败计数）与业务防爆破计数，缺一就会出现"解锁了但仍被拦"。
        /// 锁定判定真值在业务缓存（AuthService 防爆破），LockoutEnd 仅作展示镜像；
        /// 因此解锁无条件清理展示镜像与 Identity 失败计数，并清空业务防爆破计数器。
        /// </remarks>
        public async Task<bool> UnlockAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                return false;
            }

            // 清手动锁标志 + 展示镜像 + Identity 内置失败计数
            user.IsManualLocked = false;
            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.ResetAccessFailedCountAsync(user);

            // 同步清空 Redis/内存 防爆破计数器，避免"解锁了但仍被计数拦下"
            await _authSessionService.ResetLoginFailuresAsync(id);
            return true;
        }

        /// <summary>
        /// 管理员手动锁定用户。
        /// </summary>
        /// <remarks>
        /// D-3 双写：仅加自定义标志不够，需同时置远期 <c>LockoutEnd</c> 让 ASP.NET Identity 登录拦截生效，
        /// 否则"标了锁但仍能登"。重复 lock 幂等（已锁再锁不报错）。
        /// </remarks>
        public async Task<bool> LockAsync(int id, string? reason = null)
        {
            var user = await _userManager.FindByIdAsync(id.ToString())
                ?? throw new ResponseException(_textProvider.Get("Common.UserNotFound"));

            user.IsManualLocked = true;
            user.LockReason = string.IsNullOrWhiteSpace(reason) ? user.LockReason : reason;
            // 远期锁定：确保 LockoutEnd 一定在未来（Identity 登录拦截依赖该值）
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            return true;
        }

        /// <summary>
        /// 管理员重置指定用户的密码为全局默认密码，并标记强制改密（不返回明文）。
        /// </summary>
        /// <remarks>
        /// D-2：重置 = 置默认密码 + 标记强制改密（按全局开关），全程不展示明文；
        /// 同时吊销刷新令牌、刷新安全戳并踢出，避免旧会话继续存活。
        /// </remarks>
        public async Task<bool> ResetPasswordToDefaultAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString())
                ?? throw new ResponseException(_textProvider.Get("Common.UserNotFound"));

            var defaultPassword = await GetAccountSettingAsync();
            if (string.IsNullOrWhiteSpace(defaultPassword))
            {
                throw new ResponseException(_textProvider.Get("Identity.User.DefaultPasswordNotConfigured"));
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetResult = await _userManager.ResetPasswordAsync(user, token, defaultPassword);
            if (!resetResult.Succeeded)
            {
                throw new ResponseException($"{resetResult.Errors.FirstOrDefault()?.Description}");
            }

            // 标记强制改密（按全局开关 D-4）；同时吊销旧凭证并踢出在线会话
            user.ForceChangePassword = await IsForcePasswordChangeEnabledAsync();
            user.RefreshToken = null;
            user.RefreshTokenExpiredTime = null;
            await _userManager.UpdateSecurityStampAsync(user);
            await _authSessionService.KickoutAsync(id, "管理员重置用户密码");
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
            // 事务仅在无外层事务时自建，确保单行数据一致性（同 AddAsync：避免嵌套事务）
            var ownsTransaction = await BeginTransactionIfNeededAsync();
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
                    throw new ResponseException(_textProvider.Get("Identity.User.RoleNotFoundByName", item.RoleName));
                }

                // 查找用户
                var user = await _userManager.FindByNameAsync(item.UserName);
                if (user != null)
                {
                    result.Errors.Add(new ImportError(rowIndex, "用户名", $"用户[{item.UserName}]已存在"));
                    if (ownsTransaction)
                    {
                        await _unitOfWork.RollbackAsync();
                    }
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
                    await _passwordComplexityValidator.ValidateAsync(item.Password);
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

                if (ownsTransaction)
                {
                    await _unitOfWork.CommitAsync();
                }
            }
            catch (Exception ex)
            {
                if (ownsTransaction)
                {
                    await _unitOfWork.RollbackAsync();
                }

                result.Errors.Add(new ImportError(rowIndex, "系统错误", ex.Message));
            }
        }

        #endregion

        #region 密码找回 (Password Recovery)

        /// <summary>
        /// 忘记密码
        /// </summary>
        public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                // 为了安全，可能不需要明确告知用户不存在，但在API中通常会告知
                throw new ResponseException(_textProvider.Get("Identity.User.EmailNotRegistered"), ErrorCode.NotFound, 404);
            }

            // 生成 Token
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // 读取站点和邮件配置
            var siteConfig = await _configService.GetAsync<SiteBaseConfig>();
            var emailConfig = await _configService.GetAsync<EmailConfig>();
            var emailPassword = _configuration["Email:Password"];

            if (string.IsNullOrEmpty(emailConfig.EmailSmtp) || string.IsNullOrEmpty(emailConfig.EmailFrom) || string.IsNullOrEmpty(emailPassword))
            {
                throw new ResponseException(_textProvider.Get("Identity.User.EmailConfigIncomplete"));
            }

            // 生成重置链接
            var resetLink = $"{siteConfig.WebUrl?.TrimEnd('/')}/#/account/forgot-password?email={WebUtility.UrlEncode(dto.Email)}&token={WebUtility.UrlEncode(token)}";

            // 从通知模板读取
            string subject;
            string body;

            var template = await _notifyTemplateService.GetByCallIndexAsync(1, "manager_forgot_password");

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
            await _passwordComplexityValidator.ValidateAsync(dto.NewPassword);

            var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
            if (!result.Succeeded)
            {
                throw new ResponseException(result.Errors.FirstOrDefault()?.Description ?? _textProvider.Get("Identity.User.ResetPasswordFailed"));
            }

            // 重置密码后作废该用户全部旧凭证（含已签发的 access token）
            await _authSessionService.KickoutAsync(user.Id, "邮箱找回重置密码");
        }

        #endregion

        #region 个人中心 (Personal Center)

        /// <summary>
        /// 获取当前登录用户资料（防 IDOR：不接受 userId 入参，一律取当前用户上下文）
        /// </summary>
        public async Task<AccountProfileDto> GetProfileAsync()
        {
            var user = await RequireCurrentUserAsync();
            var roles = await GetRoleDisplayNamesAsync(user);
            return MapProfile(user, roles);
        }

        /// <summary>
        /// 修改当前登录用户资料（仅开放姓名与头像，避免用户自行改角色/状态等敏感字段）
        /// </summary>
        public async Task<AccountProfileDto> UpdateProfileAsync(ProfileUpdateDto dto)
        {
            var user = await RequireCurrentUserAsync();
            await DemoAccountGuard.EnsureNotDemoAsync(_userManager, user, _textProvider);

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

            var roles = await GetRoleDisplayNamesAsync(user);
            return MapProfile(user, roles);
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
                throw new ResponseException(_textProvider.Get("Identity.User.CancelConfirmRequired"));
            }

            var user = await RequireCurrentUserAsync();
            await DemoAccountGuard.EnsureNotDemoAsync(_userManager, user, _textProvider);
            if (user.IsDeleted)
            {
                throw new ResponseException(_textProvider.Get("Identity.User.AccountCancelled"));
            }

            // 已设置密码的账号必须校验密码，防止会话被盗后恶意注销
            if (await _userManager.HasPasswordAsync(user))
            {
                if (string.IsNullOrWhiteSpace(dto.Password))
                {
                    throw new ResponseException(_textProvider.Get("Identity.User.LoginPasswordRequired"));
                }

                if (!await _userManager.CheckPasswordAsync(user, dto.Password))
                {
                    throw new ResponseException(_textProvider.Get("Identity.User.PasswordIncorrect"));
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
            await _authSessionService.KickoutAsync(user.Id, "用户自助注销账号");

            return true;
        }

        #endregion

        #region 私有辅助方法 (Private Helpers)

        /// <summary>
        /// 统一构建用户查询
        /// </summary>
        private IQueryable<ApplicationUser> BuildUserQuery(UserParameter? searchParam)
        {
            var q = _repository.Query<ApplicationUser>();

            // 包含关联数据
#pragma warning disable CS8620 // 参数类型的引用类型可为 null 性存在差异
            q = q.Include(x => x.UserRoles).ThenInclude(ur => ur.Role)
                 .Include(x => x.Org)
                 .Include(x => x.Position);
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

            // 岗位筛选（主归属岗位）
            if (searchParam.PositionId.HasValue)
            {
                q = q.Where(x => x.PositionId == searchParam.PositionId.Value);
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

        /// <summary>
        /// 创建用户失败时统一收口 Identity 错误，避免把底层约束/字段细节直接暴露给调用方。
        /// </summary>
        private ResponseException BuildCreateUserFailedException(IdentityResult result)
        {
            var errorCodes = result.Errors
                .Select(static error => error.Code)
                .Where(static code => !string.IsNullOrWhiteSpace(code))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            if (errorCodes.Contains("DuplicateUserName"))
            {
                return new ResponseException(_textProvider.Get("Identity.User.UsernameExists"));
            }

            if (errorCodes.Contains("DuplicateEmail"))
            {
                return new ResponseException(_textProvider.Get("Identity.User.EmailExists"));
            }

            if (errorCodes.Contains("InvalidUserName"))
            {
                return new ResponseException(_textProvider.Get("Identity.User.UsernameInvalid"));
            }

            if (errorCodes.Contains("InvalidEmail"))
            {
                return new ResponseException(_textProvider.Get("Identity.User.EmailInvalid"));
            }

            if (errorCodes.Any(static code => code.StartsWith("Password", StringComparison.OrdinalIgnoreCase)))
            {
                return new ResponseException(_textProvider.Get("Identity.User.PasswordNotMeetRequirement"));
            }

            return new ResponseException(_textProvider.Get("Identity.User.CreateFailed"));
        }

        /// <summary>
        /// 更新用户基本信息。
        /// </summary>
        /// <param name="user">用户实体。</param>
        /// <param name="modelDto">编辑参数。</param>
        /// <returns>是否被禁用。</returns>
        private async Task<bool> UpdateProfileAsync(ApplicationUser user, IdentityUsersEditDto modelDto)
        {
            await UpdateIdentityCoreFieldsAsync(user, modelDto);

            user.Status = modelDto.Status;
            user.OrgId = modelDto.OrgId;
            user.PositionId = modelDto.PositionId;
            user.RealName = modelDto.RealName;
            user.Avatar = modelDto.Avatar;
            user.IsAudit = modelDto.IsAudit;

            var disabled = user.Status == UserAccountStatus.Disable;
            if (disabled)
            {
                user.RefreshToken = null;
                user.RefreshTokenExpiredTime = null;
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                throw new ResponseException($"{result.Errors.FirstOrDefault()?.Description}");
            }

            if (disabled)
            {
                await _userManager.UpdateSecurityStampAsync(user);
            }

            return disabled;
        }

        /// <summary>
        /// 同步 Identity 核心字段（用户名、邮箱、手机号）。
        /// </summary>
        /// <param name="user">用户实体。</param>
        /// <param name="modelDto">编辑参数。</param>
        private async Task UpdateIdentityCoreFieldsAsync(ApplicationUser user, IdentityUsersEditDto modelDto)
        {
            if (!string.IsNullOrWhiteSpace(modelDto.UserName)
                && modelDto.UserName != user.UserName)
            {
                var result = await _userManager.SetUserNameAsync(user, modelDto.UserName);
                if (!result.Succeeded)
                {
                    throw new ResponseException(result.Errors.First().Description);
                }
            }

            if (!string.IsNullOrWhiteSpace(modelDto.Email)
                && modelDto.Email != user.Email)
            {
                var result = await _userManager.SetEmailAsync(user, modelDto.Email);
                if (!result.Succeeded)
                {
                    throw new ResponseException(result.Errors.First().Description);
                }
            }

            if (!string.IsNullOrWhiteSpace(modelDto.Phone)
                && modelDto.Phone != user.PhoneNumber)
            {
                var result = await _userManager.SetPhoneNumberAsync(user, modelDto.Phone);
                if (!result.Succeeded)
                {
                    throw new ResponseException(result.Errors.First().Description);
                }
            }
        }

        /// <summary>
        /// 同步用户角色并清理权限缓存。
        /// </summary>
        /// <param name="user">用户实体。</param>
        /// <param name="role">目标角色。</param>
        /// <returns>角色是否发生变化。</returns>
        private async Task<bool> SyncUserRolesAsync(ApplicationUser user, ApplicationRole role)
        {
            var userRoles = await _userManager.GetRolesAsync(user);
            var rolesChanged = userRoles.Count != 1
                || !string.Equals(userRoles.FirstOrDefault(), role.Name, StringComparison.Ordinal);

            await _userManager.RemoveFromRolesAsync(user, userRoles);
            await _userManager.AddToRoleAsync(user, role.Name ?? string.Empty);

            return rolesChanged;
        }

        /// <summary>
        /// 重置用户密码。
        /// </summary>
        /// <param name="user">用户实体。</param>
        /// <param name="newPassword">新密码。</param>
        /// <returns>是否已重置。</returns>
        private async Task<bool> ResetPasswordAsync(ApplicationUser user, string? newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                return false;
            }

            await _passwordComplexityValidator.ValidateAsync(newPassword);

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetResult = await _userManager.ResetPasswordAsync(user, token, newPassword);
            if (!resetResult.Succeeded)
            {
                throw new ResponseException($"{resetResult.Errors.FirstOrDefault()?.Description}");
            }

            user.RefreshToken = null;
            user.RefreshTokenExpiredTime = null;
            user.ForceChangePassword = true;
            await _userManager.UpdateSecurityStampAsync(user);

            return true;
        }

        /// <summary>
        /// 统一处理禁用、改角色、重置密码后的安全联动。
        /// </summary>
        /// <param name="user">用户实体。</param>
        /// <param name="userDisabled">是否禁用。</param>
        /// <param name="rolesChanged">是否改角色。</param>
        /// <param name="passwordChanged">是否改密码。</param>
        private async Task HandleSecuritySideEffectsAsync(ApplicationUser user, bool userDisabled, bool rolesChanged, bool passwordChanged)
        {
            if (rolesChanged)
            {
                await _permissionService.ClearAsync(user.Id);
            }

            if (!userDisabled && !rolesChanged && !passwordChanged)
            {
                return;
            }

            var reason = userDisabled ? "管理员禁用账号"
                : rolesChanged ? "管理员调整用户角色"
                : "管理员重置用户密码";
            await _authSessionService.KickoutAsync(user.Id, reason);
        }

        /// <summary>
        /// 取当前登录用户，未登录/超时直接抛令牌过期
        /// </summary>
        private async Task<ApplicationUser> RequireCurrentUserAsync()
        {
            var userId = _userContext.UserId;
            if (userId <= 0)
            {
                throw new ResponseException(_textProvider.Get("Identity.User.NotLoggedIn"), ErrorCode.TokenExpired);
            }

            return await _userManager.FindByIdAsync(userId.ToString())
                ?? throw new ResponseException(_textProvider.Get("Common.UserNotFound"));
        }

        /// <summary>
        /// 用户实体 → 个人资料 DTO（联系方式的输出做脱敏处理）
        /// </summary>
        private static AccountProfileDto MapProfile(ApplicationUser user, IReadOnlyList<string> roles) => new()
        {
            Id = user.Id,
            UserCode = user.UserCode,
            UserName = user.UserName,
            RealName = user.RealName,
            Avatar = user.Avatar,
            Email = SensitiveDataMasker.MaskEmail(user.Email),
            Phone = SensitiveDataMasker.MaskPhone(user.PhoneNumber),
            Roles = [.. roles]
        };

        /// <summary>
        /// 取用户角色的显示名（Title 优先，回退 Name）。
        /// </summary>
        /// <remarks>只读查询，用于个人资料页展示"我是什么角色"；不参与鉴权。</remarks>
        private async Task<IReadOnlyList<string>> GetRoleDisplayNamesAsync(ApplicationUser user)
        {
            var roleNames = await _userManager.GetRolesAsync(user);
            if (roleNames.Count == 0)
            {
                return [];
            }

            return await _roleManager.Roles
                .Where(r => r.Name != null && roleNames.Contains(r.Name))
                .Select(r => r.Title ?? r.Name!)
                .ToListAsync();
        }

        /// <summary>
        /// 追加注销后缀，用于释放唯一字段占用
        /// </summary>
        private static string? AppendSuffix(string? value, string suffix)
            => string.IsNullOrWhiteSpace(value) ? value : $"{value}{suffix}";

        /// <summary>
        /// 生成注销账号的占位邮箱，避免把非法邮箱格式写入库
        /// </summary>
        private static string BuildDeletedEmail(int userId, string suffix)
            => $"deleted_{userId}{suffix}@deleted.local";

        #region 周期任务 (Scheduled Cleanup)

        /// <summary>
        /// 清理过期刷新令牌：将令牌已过期且仍持有令牌用户的刷新令牌置空（周期任务调用）
        /// </summary>
        /// <returns>置空令牌的用户数</returns>
        public async Task<int> CleanupExpiredRefreshTokensAsync()
        {
            var threshold = DateTime.Now;
            // 单条 SQL 批量更新；软删除/数据权限过滤由全局作业过滤器兜底
            return await _repository.ExecuteUpdateAsync<ApplicationUser>(
                user => user.RefreshToken != null
                        && user.RefreshTokenExpiredTime != null
                        && user.RefreshTokenExpiredTime < threshold,
                setter => setter
                    .SetProperty(user => user.RefreshToken, (string?)null)
                    .SetProperty(user => user.RefreshTokenExpiredTime, (DateTime?)null));
        }

        #endregion

        #endregion
    }
}
