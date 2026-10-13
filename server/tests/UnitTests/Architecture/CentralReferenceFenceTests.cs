using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using FluentAssertions;
using Xunit;

namespace UnitTests.Architecture
{
    /// <summary>
    /// C. 中央引用断言：关键中央文件（Program.cs / GlobalUsings.cs）里对「域」的引用，
    /// 必须是已知的保留域 / 删除域 / 基础设施模块，不能出现无法被剪裁脚本定位的未知引用。
    /// </summary>
    public class CentralReferenceFenceTests
    {
        private static string Root => RepoRoot.Find();

        private static string ProgramPath => Path.Combine(Root, "server", "src", "Web", "Program.cs");
        private static string ServicesGlobalUsings => Path.Combine(Root, "server", "src", "Services", "GlobalUsings.cs");
        private static string WebGlobalUsings => Path.Combine(Root, "server", "src", "Web", "GlobalUsings.cs");

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void Program_AddModule_ShouldOnlyReference_KnownModules()
        {
            var text = File.ReadAllText(ProgramPath);
            var modules = Regex.Matches(text, @"Add(\w+)Module\s*\(")
                .Select(m => m.Groups[1].Value)
                .ToArray();

            var known = TemplateFence.InfraModules.Concat(TemplateFence.AllDroppedDomains).ToArray();
            var unknown = modules.Where(m => !known.Contains(m)).ToArray();

            unknown.Should().BeEmpty(
                $"Program.cs 出现未知模块注册 Add{{X}}Module：[{string.Join(", ", unknown)}]，需确认其是否属可剪裁域");
        }

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void Contracts_ShouldNotReference_DataAccess()
        {
            // C3 横切分层护栏：Contracts 是"业务/平台契约"层，只能依赖横切基础（Core/Domain），
            // 不得反向依赖数据访问层（DataAccess）乃至上层（Services/Web），否则分层方向被破坏。
            var contractsProj = Path.Combine(Root, "server", "src", "Contracts", "Contracts.csproj");
            var text = File.ReadAllText(contractsProj);

            var bannedReferences = new[]
            {
                "DataAccess.csproj",
                "Services.csproj",
                "Web.csproj",
            };

            var offenders = bannedReferences
                .Where(x => text.Contains(x, StringComparison.Ordinal))
                .ToArray();

            offenders.Should().BeEmpty(
                $"Contracts.csproj 不得反向引用上层（含 DataAccess/Services/Web），发现：[{string.Join(", ", offenders)}]");
        }

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void GlobalUsings_ModuleMarkers_ShouldOnlyReference_DroppedDomains()
        {
            var combined = File.ReadAllText(ServicesGlobalUsings) + "\n" + File.ReadAllText(WebGlobalUsings);
            var markers = Regex.Matches(combined, @"//\s*Module:\s*(\w+)")
                .Select(m => m.Groups[1].Value)
                .ToArray();

            var unknown = markers.Where(d => !TemplateFence.AllDroppedDomains.Contains(d)).ToArray();
            unknown.Should().BeEmpty(
                $"GlobalUsings 的 // Module: {{D}} 标记只能指向删除域，出现未知/保留域：[{string.Join(", ", unknown)}]");
        }
    }
}
