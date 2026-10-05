using Contracts.Identity;
using Core.Exceptions;
using Microsoft.Extensions.Configuration;

namespace Services.Modules.Identity
{
    /// <summary>
    /// 密码复杂度校验器实现（四档：NONE / LOW / MEDIUM / HIGH）
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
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

        public PasswordComplexityValidator(IConfiguration configuration)
        {
            var raw = configuration[ComplexityLevelKey];
            _level = string.IsNullOrWhiteSpace(raw) ? "MEDIUM" : raw.Trim().ToUpperInvariant();
        }

        /// <inheritdoc />
        public string CurrentLevel => _level;

        /// <inheritdoc />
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

        private static void RequireMinLength(string password, int minLength)
        {
            if (password.Length < minLength)
            {
                throw new ResponseException($"密码长度不能少于 {minLength} 位");
            }
        }

        private static void RequireLetterAndDigit(string password)
        {
            var hasLetter = password.Any(char.IsLetter);
            var hasDigit = password.Any(char.IsDigit);
            if (!hasLetter || !hasDigit)
            {
                throw new ResponseException("密码必须同时包含字母和数字");
            }
        }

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
