using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace UnitTests.Architecture
{
    /// <summary>
    /// B. 平台层边界断言：Services/Platform 下的 L0 平台服务不得引用 Services.Modules（L1 业务）。
    /// 与 KeepDomainsFenceTests 同族，把类注释里的"君子协定"升级为测试期护栏。
    /// </summary>
    public class PlatformFenceTests
    {
        private static string PlatformDir =>
            Path.Combine(RepoRoot.Find(), "server", "src", "Services", "Platform");

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void Platform_ShouldNotReference_ModulesBusiness()
        {
            var files = Directory.GetFiles(PlatformDir, "*.cs", SearchOption.AllDirectories);
            files.Should().NotBeEmpty("Services/Platform 应存在平台层代码");

            var offenders = files
                .Where(f => File.ReadAllText(f).Contains("Services.Modules", StringComparison.Ordinal))
                .Select(f => Path.GetFileName(f))
                .Distinct()
                .ToArray();

            offenders.Should().BeEmpty(
                $"平台层（Services/Platform）不得引用业务模块（Services.Modules），违规文件：[{string.Join(", ", offenders)}]");
        }
    }
}
