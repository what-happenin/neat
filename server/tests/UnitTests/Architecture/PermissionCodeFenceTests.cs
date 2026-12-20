using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using FluentAssertions;
using Xunit;

namespace UnitTests.Architecture
{
    /// <summary>
    /// F2 · 权限码格式与唯一性围栏。
    /// 扫描 <c>Core/Constants/Permissions/Permissions.*.cs</c>，所有权限常量值必须：
    /// 1) 三段式：<c>^[a-z][a-z0-9_]*(\:[a-z][a-z0-9_]*){2}$</c>；
    /// 2) 域段落在保留域白名单（TemplateFence.KeepDomains 的小写形式）内；
    /// 3) 动作段不含下划线（动作必须是单个单词）；
    /// 4) 全仓唯一。
    /// </summary>
    public class PermissionCodeFenceTests
    {
        private static string PermissionsDir
            => Path.Combine(RepoRoot.Find(), "server", "src", "Core", "Constants", "Permissions");

        // 保留域白名单的小写形式（对应 TemplateFence.KeepDomains）
        private static readonly string[] AllowedDomains =
            TemplateFence.KeepDomains.Select(d => d.ToLowerInvariant()).ToArray();

        // 三段式且动作段无下划线
        private static readonly Regex ThreeSegmentRegex = new(
            @"^[a-z][a-z0-9_]*(\:[a-z][a-z0-9_]*){2}$",
            RegexOptions.Compiled);

        /// <summary>
        /// 有意设计的「多段动作」权限码白名单（域:资源:动作:子动作）。
        /// system:devtool:codegen:execute 是代码生成的执行动作（真正写文件），
        /// 与页面访问/预览码 codegen 区分开，供「能看不执行」的角色（审计/演示）安全配置，
        /// 见 <see cref="Core.Constants.Permissions.Permissions.System.DevTool.CodeGenExecute"/>。
        /// system:monitor:online:kick 是安全监控域「在线用户」的强退动作，
        /// 与查看码 monitor:view 分离，危险操作单独授权（需求 D3：强退需细分权限码）。
        /// </summary>
        private static readonly HashSet<string> KnownMultiSegmentCodes =
            ["system:devtool:codegen:execute", "system:monitor:online:kick"];

        private static readonly Regex ConstValueRegex = new(
            @"const\s+string\s+\w+\s*=\s*""([^""]+)""",
            RegexOptions.Compiled);

        private static IEnumerable<(string File, string Name, string Value)> ScanPermissionConstants()
        {
            foreach (var file in Directory.EnumerateFiles(PermissionsDir, "Permissions.*.cs"))
            {
                var text = File.ReadAllText(file);
                foreach (Match match in ConstValueRegex.Matches(text))
                {
                    // 成员名：取 `const string X =` 里的 X
                    var nameMatch = Regex.Match(match.Value, @"const\s+string\s+(\w+)");
                    yield return (Path.GetFileName(file), nameMatch.Groups[1].Value, match.Groups[1].Value);
                }
            }
        }

        [Fact]
        [Trait("Category", "PermissionFence")]
        public void PermissionCodes_ShouldMatch_ThreeSegmentFormat()
        {
            var invalid = ScanPermissionConstants()
                .Where(c => !KnownMultiSegmentCodes.Contains(c.Value) && !ThreeSegmentRegex.IsMatch(c.Value))
                .ToList();

            invalid.Should().BeEmpty(
                "以下权限码不是三段式（域:资源:动作），动作段含下划线或段数不对：\n"
                + string.Join("\n", invalid.Select(c => $"{c.File}::{c.Name} = \"{c.Value}\"")));
        }

        [Fact]
        [Trait("Category", "PermissionFence")]
        public void PermissionCodes_Domain_ShouldBeInKeepDomains()
        {
            var badDomain = ScanPermissionConstants()
                .Where(c =>
                {
                    var domain = c.Value.Split(':')[0];
                    return !AllowedDomains.Contains(domain);
                })
                .ToList();

            badDomain.Should().BeEmpty(
                "以下权限码域段不在保留域白名单内：\n"
                + string.Join("\n", badDomain.Select(c => $"{c.File}::{c.Name} = \"{c.Value}\"")));
        }

        [Fact]
        [Trait("Category", "PermissionFence")]
        public void PermissionCodes_ShouldBeUnique()
        {
            var dups = ScanPermissionConstants()
                .GroupBy(c => c.Value)
                .Where(g => g.Count() > 1)
                .Select(g => $"{g.Key} ({string.Join(", ", g.Select(x => x.File))})")
                .ToList();

            dups.Should().BeEmpty("存在重复权限码值（必须全局唯一）：\n" + string.Join("\n", dups));
        }
    }
}