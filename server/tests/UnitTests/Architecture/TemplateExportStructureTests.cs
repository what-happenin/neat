using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace UnitTests.Architecture
{
    /// <summary>
    /// B. 模板出口目录断言：Services 的结构必须符合模板出口口径
    /// （Modules/Shared 二分、业务模块不收口到 Services 根、BackgroundJobs 只落 Shared）。
    /// </summary>
    public class TemplateExportStructureTests
    {
        private static string ServicesDir =>
            Path.Combine(RepoRoot.Find(), "server", "src", "Services");

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void Services_ShouldHave_ModulesAndPlatform()
        {
            Directory.Exists(Path.Combine(ServicesDir, "Modules"))
                .Should().BeTrue("Services/Modules 必须存在");
            Directory.Exists(Path.Combine(ServicesDir, "Platform"))
                .Should().BeTrue("Services/Platform 必须存在");
        }

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void Services_ShouldNotHave_BusinessModulesAtRoot()
        {
            var rootDirs = Directory.GetDirectories(ServicesDir)
                .Select(d => Path.GetFileName(d) ?? string.Empty)
                .Where(d => d != "Modules" && d != "Platform" && d != "Shared" && d != "bin" && d != "obj")
                .ToArray();

            rootDirs.Should().BeEmpty(
                $"Services 根下不应直接放业务模块目录，只允许 Modules/Platform（Shared 为历史空目录，容忍；实际多出：{string.Join(", ", rootDirs)}）");
        }

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void BackgroundJobs_ShouldOnlyLive_UnderPlatform()
        {
            Directory.Exists(Path.Combine(ServicesDir, "Platform", "BackgroundJobs"))
                .Should().BeTrue("BackgroundJobs 应位于 Services/Platform/BackgroundJobs");

            Directory.Exists(Path.Combine(ServicesDir, "BackgroundJobs"))
                .Should().BeFalse("BackgroundJobs 不应回到 Services 根下");
        }
    }
}
