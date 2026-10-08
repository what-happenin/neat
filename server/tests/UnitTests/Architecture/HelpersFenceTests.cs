using System.Collections.Generic;
using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace UnitTests.Architecture
{
    /// <summary>
    /// H. Core/Helpers 准入围栏（《07-方案》§5）：Helpers 下的类必须是"无外部依赖的纯算法"，
    /// 禁止引用配置、HTTP、EF Core、缓存等命名空间。把这条边界从文档约定变成会失败的断言。
    /// </summary>
    public class HelpersFenceTests
    {
        private static string HelpersDir =>
            Path.Combine(RepoRoot.Find(), "server", "src", "Core", "Helpers");

        /// <summary>Helpers 目录下禁止出现的命名空间片段（准入规范中的"无外部依赖"边界）。</summary>
        private static readonly string[] ForbiddenNamespaces =
        {
            "Microsoft.Extensions.Configuration", // 配置
            "Microsoft.AspNetCore.Http",          // HTTP
            "Microsoft.EntityFrameworkCore",       // EF Core
            "Core.Infrastructure.Cache",           // 缓存
            "Core.Infrastructure.Storage",         // 存储
            "Core.Infrastructure.Email",           // 邮件
            "Core.Infrastructure.Sms",             // SMS
            "Core.Infrastructure.AI",              // AI
            "Core.Infrastructure.Realtime",        // 实时
        };

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void Helpers_ShouldNotReference_ForbiddenNamespaces()
        {
            if (!Directory.Exists(HelpersDir))
            {
                return;
            }

            var hits = new List<string>();
            foreach (var file in Directory.EnumerateFiles(HelpersDir, "*.cs", SearchOption.TopDirectoryOnly))
            {
                var content = File.ReadAllText(file);
                foreach (var ns in ForbiddenNamespaces)
                {
                    if (content.Contains($"using {ns}", System.StringComparison.OrdinalIgnoreCase)
                        || content.Contains($"namespace {ns}", System.StringComparison.OrdinalIgnoreCase))
                    {
                        hits.Add($"{Path.GetFileName(file)} 引用了 {ns}");
                    }
                }
            }

            hits.Should().BeEmpty(
                $"Core/Helpers 违反了准入规范（不得引用配置/HTTP/EF/缓存等）：\n{string.Join("\n", hits)}");
        }
    }
}