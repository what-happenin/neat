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
        public void Services_ShouldHave_ModulesAndShared()
        {
            Directory.Exists(Path.Combine(ServicesDir, "Modules"))
                .Should().BeTrue("Services/Modules 必须存在");
            Directory.Exists(Path.Combine(ServicesDir, "Shared"))
                .Should().BeTrue("Services/Shared 必须存在");
        }

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void Services_ShouldNotHave_BusinessModulesAtRoot()
        {
            var rootDirs = Directory.GetDirectories(ServicesDir)
                .Select(d => Path.GetFileName(d) ?? string.Empty)
                .Where(d => d != "Modules" && d != "Shared" && d != "bin" && d != "obj")
                .ToArray();

            rootDirs.Should().BeEmpty(
                $"Services 根下不应直接放业务模块目录，只允许 Modules/Shared（实际多出：{string.Join(", ", rootDirs)}）");
        }

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void BackgroundJobs_ShouldOnlyLive_UnderShared()
        {
            Directory.Exists(Path.Combine(ServicesDir, "Shared", "BackgroundJobs"))
                .Should().BeTrue("BackgroundJobs 应位于 Services/Shared/BackgroundJobs");

            Directory.Exists(Path.Combine(ServicesDir, "BackgroundJobs"))
                .Should().BeFalse("BackgroundJobs 不应回到 Services 根下");
        }
    }
}
