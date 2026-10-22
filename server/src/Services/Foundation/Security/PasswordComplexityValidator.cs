using Contracts;
using Contracts.Foundation.Security;
using Core.Exceptions;
using Domain.Dtos.Config;

namespace Services.Foundation.Security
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
    ///
    /// 档位来源：动态安全策略配置（SecurityPolicyConfig.PasswordComplexityLevel），
    /// 由后台「系统设置-安全设置」维护；保存后清缓存，下次校验即按新档位生效。
    /// </remarks>
    public class PasswordComplexityValidator(IConfigService configService) : IPasswordComplexityValidator
    {
        private readonly IConfigService _configService = configService;

        /// <summary>当前生效的复杂度档位（运行时读取，随配置变化）</summary>
        public async Task<string> GetCurrentLevelAsync()
        {
            var config = await _configService.GetAsync<SecurityPolicyConfig>();
            var raw = string.IsNullOrWhiteSpace(config.PasswordComplexityLevel)
                ? "MEDIUM"
                : config.PasswordComplexityLevel.Trim().ToUpperInvariant();
            return raw;
        }

        /// <summary>校验密码复杂度，不满足时抛出业务异常</summary>
        /// <param name="password">待校验的明文密码</param>
        public async Task ValidateAsync(string? password)
        {
            var level = await GetCurrentLevelAsync();

            if (level == "NONE")
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ResponseException("密码不能为空");
            }

            switch (level)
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