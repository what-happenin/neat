using Core.Exceptions;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Services.Platform.Security;

namespace UnitTests.Services
{
    /// <summary>
    /// 密码复杂度策略冒烟单测：档位读取与各档位的放行/拒绝边界。
    /// <para>纯策略对象，无数据库依赖，通过内存配置注入档位，避免依赖宿主配置环境。</para>
    /// </summary>
    [Trait("Category", "Smoke")]
    public class PasswordComplexityValidatorTests
    {
        [Theory]
        [InlineData("P@ssw0rd1")]   // ≥8 且有字母数字
        [InlineData("Abcdef12")]    // 最小合法长度
        [InlineData("aB3!aB3!aB3!")]
        public void MediumLevel_ShouldAccept_CompliantPassword(string password)
        {
            var validator = CreateValidator("MEDIUM");

            validator.Invoking(x => x.Validate(password)).Should().NotThrow();
        }

        [Theory]
        [InlineData("short1")]      // 长度不足
        [InlineData("abcdefgh")]    // 只有字母
        [InlineData("12345678")]    // 只有数字
        [InlineData("")]            // 空密码
        public void MediumLevel_ShouldReject_NonCompliantPassword(string password)
        {
            var validator = CreateValidator("MEDIUM");

            validator.Invoking(x => x.Validate(password)).Should().Throw<ResponseException>();
        }

        [Fact]
        public void HighLevel_ShouldReject_PasswordShorterThanTen()
        {
            var validator = CreateValidator("HIGH");

            // 该口令满足接口上的正则（大小写+数字+符号、≥8），但达不到 HIGH 档的长度要求
            validator.Invoking(x => x.Validate("Test@123")).Should().Throw<ResponseException>()
                .WithMessage("*10*");
        }

        [Fact]
        public void HighLevel_ShouldAccept_PasswordWithAllCharacterClasses()
        {
            var validator = CreateValidator("HIGH");

            validator.Invoking(x => x.Validate("Test@12345")).Should().NotThrow();
        }

        [Fact]
        public void NoneLevel_ShouldSkipValidation()
        {
            var validator = CreateValidator("NONE");

            validator.Invoking(x => x.Validate("1")).Should().NotThrow();
        }

        [Fact]
        public void CurrentLevel_ShouldFallbackToMedium_WhenNotConfigured()
        {
            var configuration = new ConfigurationBuilder().Build();

            new PasswordComplexityValidator(configuration).CurrentLevel.Should().Be("MEDIUM");
        }

        /// <summary>按指定档位构造校验器（等价于配置 IdentitySettings:Password:ComplexityLevel）。</summary>
        private static PasswordComplexityValidator CreateValidator(string level)
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    [PasswordComplexityValidator.ComplexityLevelKey] = level
                })
                .Build();

            return new PasswordComplexityValidator(configuration);
        }
    }
}
