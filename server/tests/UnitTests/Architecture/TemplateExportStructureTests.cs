using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace UnitTests.Architecture
{
    /// <summary>
    /// B. 模板出口目录断言：Services 的结构必须符合模板出口口径
    /// （Modules/Foundation 二分、业务模块不收口到 Services 根、BackgroundJobs 位于 Services 根与三者平级）。
    /// </summary>
    public class TemplateExportStructureTests
    {
        private static string ServicesDir =>
            Path.Combine(RepoRoot.Find(), "server", "src", "Services");

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void Services_ShouldHave_ModulesAndFoundation()
        {
            Directory.Exists(Path.Combine(ServicesDir, "Modules"))
                .Should().BeTrue("Services/Modules 必须存在");
            Directory.Exists(Path.Combine(ServicesDir, "Foundation"))
                .Should().BeTrue("Services/Foundation 必须存在");
        }

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void Services_ShouldNotHave_BusinessModulesAtRoot()
        {
            var rootDirs = Directory.GetDirectories(ServicesDir)
                .Select(d => Path.GetFileName(d) ?? string.Empty)
                .Where(d => d != "Modules" && d != "Foundation" && d != "Shared" && d != "BackgroundJobs" && d != "bin" && d != "obj")
                .ToArray();

            rootDirs.Should().BeEmpty(
                $"Services 根下不应直接放业务模块目录，只允许 Modules/Foundation/BackgroundJobs（Shared 为历史空目录，容忍；实际多出：{string.Join(", ", rootDirs)}）");
        }
    }
}
