using Contracts.Foundation.Config;
using Core.Exceptions;
using Domain.Dtos.Config;
using Domain.Entities.System;
using Domain.Enums.System;
using FluentAssertions;
using Server.Core.Infrastructure.Localization.Abstractions;
using Services.Foundation.Security;

namespace UnitTests.Services
{
    /// <summary>
    /// 密码复杂度策略冒烟单测：档位读取与各档位的放行/拒绝边界。
    /// <para>纯策略对象，无数据库依赖，通过内存 IConfigService 假实现注入档位，避免依赖宿主配置环境。</para>
    /// </summary>
    [Trait("Category", "Smoke")]
    public class PasswordComplexityValidatorTests
    {
        [Theory]
        [InlineData("P@ssw0rd1")]   // ≥8 且有字母数字
        [InlineData("Abcdef12")]    // 最小合法长度
        [InlineData("aB3!aB3!aB3!")]
        public async Task MediumLevel_ShouldAccept_CompliantPassword(string password)
        {
            var validator = CreateValidator("MEDIUM");

            await FluentActions.Invoking(async () => await validator.ValidateAsync(password)).Should().NotThrowAsync();
        }

        [Theory]
        [InlineData("short1")]      // 长度不足
        [InlineData("abcdefgh")]    // 只有字母
        [InlineData("12345678")]    // 只有数字
        [InlineData("")]            // 空密码
        public async Task MediumLevel_ShouldReject_NonCompliantPassword(string password)
        {
            var validator = CreateValidator("MEDIUM");

            await FluentActions.Invoking(async () => await validator.ValidateAsync(password)).Should().ThrowAsync<ResponseException>();
        }

        [Fact]
        public async Task HighLevel_ShouldReject_PasswordShorterThanTen()
        {
            var validator = CreateValidator("HIGH");

            // 该口令满足接口上的正则（大小写+数字+符号、≥8），但达不到 HIGH 档的长度要求；
            // 只校验拒绝边界，不校验消息内容（见 CreateValidator 的 FakeTextProvider 注释）。
            await FluentActions.Invoking(async () => await validator.ValidateAsync("Test@123")).Should().ThrowAsync<ResponseException>();
        }

        [Fact]
        public async Task HighLevel_ShouldAccept_PasswordWithAllCharacterClasses()
        {
            var validator = CreateValidator("HIGH");

            await FluentActions.Invoking(async () => await validator.ValidateAsync("Test@12345")).Should().NotThrowAsync();
        }

        [Fact]
        public async Task NoneLevel_ShouldSkipValidation()
        {
            var validator = CreateValidator("NONE");

            await FluentActions.Invoking(async () => await validator.ValidateAsync("1")).Should().NotThrowAsync();
        }

        [Fact]
        public async Task CurrentLevel_ShouldFallbackToMedium_WhenNotConfigured()
        {
            // 配置未落库（返回空字符串）时，默认兜底 MEDIUM
            var validator = CreateValidator("");

            (await validator.GetCurrentLevelAsync()).Should().Be("MEDIUM");
        }

        /// <summary>
        /// 按指定档位构造校验器（等价于安全策略配置 SecurityPolicyConfig.PasswordComplexityLevel）。
        /// </summary>
        private static PasswordComplexityValidator CreateValidator(string level)
        {
            var configService = new InMemoryConfigService(() => new SecurityPolicyConfig
            {
                PasswordComplexityLevel = level
            });

            // ITextProvider 假实现：返回 key 本身即可（本用例只验证放行/拒绝边界，不校验消息内容）
            ITextProvider textProvider = new FakeTextProvider();

            return new PasswordComplexityValidator(configService, textProvider);
        }

        /// <summary>
        /// 内存版 ITextProvider 假实现：直接返回 key（测试不关心本地化文案的正确性）。
        /// </summary>
        private sealed class FakeTextProvider : ITextProvider
        {
            public string Get(string key) => key;

            public string Get(string key, params object[] args) => key;
        }

        /// <summary>
        /// 内存版 IConfigService 假实现：仅承载强类型配置的读取，专供纯策略单测使用。
        /// </summary>
        private sealed class InMemoryConfigService(Func<SecurityPolicyConfig> factory) : IConfigService
        {
            public Task<SystemConfig?> QueryByTypeAsync(ConfigType configType) => Task.FromResult<SystemConfig?>(null);

            public Task<SystemConfig?> QueryByTypeAsync(string cacheKey, ConfigType configType) => Task.FromResult<SystemConfig?>(null);

            public Task<T> GetAsync<T>() where T : class, new()
                => Task.FromResult((factory() as T) ?? new T());

            public Task SaveConfigAsync<T>(T config) where T : class, new() => Task.CompletedTask;
        }
    }
}
