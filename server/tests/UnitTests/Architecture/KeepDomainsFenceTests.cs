using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace UnitTests.Architecture
{
    /// <summary>
    /// A. 白名单域断言：Domain/Entities 下的业务域必须与保留/删除清单一致，
    /// 防止新增业务域悄悄进入「可剪裁」范围却不被白名单管理。
    /// </summary>
    public class KeepDomainsFenceTests
    {
        private static string EntitiesDir =>
            Path.Combine(RepoRoot.Find(), "server", "src", "Domain", "Entities");

        private static string[] ScanEntityDomains() =>
            Directory.GetDirectories(EntitiesDir).Select(d => Path.GetFileName(d) ?? string.Empty).ToArray();

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void Entities_ShouldContain_AllKeepDomainsThatHaveEntities()
        {
            var actual = ScanEntityDomains();

            // OpenApi 是契约层、无实体，故保留域里只有其余 4 个在 Entities 下有目录
            foreach (var keep in TemplateFence.KeepDomains.Where(d => d != "OpenApi"))
            {
                actual.Should().Contain(keep, $"保留域 {keep} 应在 Domain/Entities 下有实体目录");
            }
        }

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void Entities_ShouldNotContain_UnknownDomain()
        {
            var actual = ScanEntityDomains();
            var known = TemplateFence.EntityDomains;

            var unknown = actual.Where(d => !known.Contains(d)).ToArray();
            unknown.Should().BeEmpty(
                $"Domain/Entities 下出现了未知域 [{string.Join(", ", unknown)}]，需先确定其保留/删除归属并同步围栏常量");
        }
    }
}
