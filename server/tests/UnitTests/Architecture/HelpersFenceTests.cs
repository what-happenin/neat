using System.Collections.Generic;
using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace UnitTests.Architecture
{
    /// <summary>
    /// H. Core/Helpers 收敛围栏（《08-方案》批 E）：Core/Helpers 目录正处于"撤销中"，唯一允许存留的是暂待
    /// 批 6 的 JsonHelper（序列化工具，另立独立排期）。任何新增 .cs 都视为违规，守住"帮助类概念将被彻底取消"的边界。
    /// </summary>
    public class HelpersFenceTests
    {
        private static string HelpersDir =>
            Path.Combine(RepoRoot.Find(), "server", "src", "Core", "Helpers");

        /// <summary>尚允许暂存于 Core/Helpers 的白名单文件（仅批 6 待迁出的序列化工具）。</summary>
        private static readonly string[] AllowedFiles =
        {
            "JsonHelper.cs",
        };

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void Helpers_ShouldNotContain_NewCsFiles()
        {
            if (!Directory.Exists(HelpersDir))
            {
                // Core/Helpers 目录已彻底删除（批 6 迁出 JsonHelper 后达成），视为合规。
                return;
            }

            var unexpected = Directory.EnumerateFiles(HelpersDir, "*.cs", SearchOption.TopDirectoryOnly)
                .Select(Path.GetFileName)
                .Where(name => name != null && !AllowedFiles.Contains(name!))
                .ToArray();

            unexpected.Should().BeEmpty(
                $"Core/Helpers 只允许暂存 [JsonHelper.cs]（批 6 待迁出），出现额外文件：\n{string.Join("\n", unexpected)}");
        }
    }
}
