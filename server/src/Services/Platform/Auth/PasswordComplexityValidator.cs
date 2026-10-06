using Contracts.Modules.Auth;
using Core.Exceptions;
using Microsoft.Extensions.Configuration;

namespace Services.Platform.Auth
{
    /// <summary>
    /// 密码复杂度校验器实现（四档：NONE / LOW / MEDIUM / HIGH）
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 档位规则：
    /// 1. NONE：不校验（仅供兼容存量弱口令场景，不建议生产使用）
    /// 2. LOW：长度 ≥ 6
    /// 3. MEDIUM（默认）：长度 ≥ 8，且同时包含字母与数字
    /// 4. HIGH：长度 ≥ 10，且包含大写、小写、数字、特殊字符
    /// </remarks>
    public class PasswordComplexityValidator : IPasswordComplexityValidator
    {
        /// <summary>配置键：密码复杂度档位</summary>
        public const string ComplexityLevelKey = "IdentitySettings:Password:ComplexityLevel";

        private readonly string _level;

        /// <summary>
        /// 构造函数：读取配置中的复杂度档位，缺省为 MEDIUM
        /// </summary>
        /// <param name="configuration">应用配置</param>
        public PasswordComplexityValidator(IConfiguration configuration, IConfigService? configService = null)
        {
            // 优先 DB（SysConfig:SecurityPolicy），其次 appsettings，缺省 MEDIUM
            var raw = configService?.GetAsync<SecurityPolicyConfig>().GetAwaiter().GetResult().PasswordComplexityLevel;
            if (string.IsNullOrWhiteSpace(raw))
            {
                raw = configuration[ComplexityLevelKey];
            }
            _level = string.IsNullOrWhiteSpace(raw) ? "MEDIUM" : raw.Trim().ToUpperInvariant();
        }

        /// <summary>当前生效的复杂度档位</summary>
        public string CurrentLevel => _level;

        /// <summary>校验密码复杂度，不满足时抛出业务异常</summary>
        /// <param name="password">待校验的明文密码</param>
        public void Validate(string? password)
        {
            if (_level == "NONE")
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ResponseException("密码不能为空");
            }

            switch (_level)
            {
                case "LOW":
                    RequireMinLength(password, 6);
                    break;

                case "HIGH":
                    RequireMinLength(password, 10);
                    RequireAllClasses(password);
                    break;

                case "MEDIUM":
                default:
                    RequireMinLength(password, 8);
                    RequireLetterAndDigit(password);
                    break;
            }
        }

        /// <summary>校验最小长度</summary>
        private static void RequireMinLength(string password, int minLength)
        {
            if (password.Length < minLength)
            {
                throw new ResponseException($"密码长度不能少于 {minLength} 位");
            }
        }

        /// <summary>校验必须同时包含字母与数字</summary>
        private static void RequireLetterAndDigit(string password)
        {
            var hasLetter = password.Any(char.IsLetter);
            var hasDigit = password.Any(char.IsDigit);
            if (!hasLetter || !hasDigit)
            {
                throw new ResponseException("密码必须同时包含字母和数字");
            }
        }

        /// <summary>校验必须包含大写、小写、数字与特殊字符</summary>
        private static void RequireAllClasses(string password)
        {
            var hasUpper = password.Any(char.IsUpper);
            var hasLower = password.Any(char.IsLower);
            var hasDigit = password.Any(char.IsDigit);
            var hasSpecial = password.Any(static c => !char.IsLetterOrDigit(c));

            if (!hasUpper || !hasLower || !hasDigit || !hasSpecial)
            {
                throw new ResponseException("密码必须同时包含大写字母、小写字母、数字和特殊字符");
            }
        }
    }
}
