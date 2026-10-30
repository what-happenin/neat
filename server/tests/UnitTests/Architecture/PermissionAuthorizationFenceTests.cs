using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using FluentAssertions;
using Xunit;

namespace UnitTests.Architecture
{
    /// <summary>
    /// F1 · Action 授权特性齐全围栏。
    /// 扫描 <c>server/src/Web/Areas/**/*Controller.cs</c>，所有声明了 HTTP 路由特性的公开 Action，
    /// 必须在其方法级（或继承的类级）上存在授权特性之一：<c>[Authorize]</c> / <c>[AllowAnonymous]</c> / <c>[PermissionAuthorize]</c>。
    /// 防止"不写任何特性 = 匿名可访问"的裸奔端点重新出现。
    /// </summary>
    public class PermissionAuthorizationFenceTests
    {
        private static string ControllersDir
            => Path.Combine(RepoRoot.Find(), "server", "src", "Web", "Areas");

        // 授权特性：方法/类级都算（类级可继承）
        private static readonly string[] AuthAttributeMarkers =
        {
            "Authorize", "AllowAnonymous", "PermissionAuthorize",
        };

        // HTTP 动词路由特性：命中才视为"公开 Action 候选"
        private static readonly Regex HttpVerbRegex = new(
            @"\[Http(?:Get|Post|Put|Patch|Delete)\b",
            RegexOptions.Compiled);

        // 方法级特性块：从一行特性开始，收集连续的特性行（允许行尾注释，形如 [Authorize] // 说明）
        private static readonly Regex AttributeLineRegex = new(
            @"^[\t ]*\[([^\]]+)\]",                                   // 特性声明（[] 后可接注释）
            RegexOptions.Compiled | RegexOptions.Multiline);

        [Fact]
        [Trait("Category", "PermissionFence")]
        public void EveryHttpAction_ShouldCarryAuthAttribute()
        {
            var offenders = new List<string>();

            foreach (var file in Directory.EnumerateFiles(ControllersDir, "*Controller.cs", SearchOption.AllDirectories))
            {
                // 跳过抽象基类等非具体控制器
                var text = File.ReadAllText(file);
                var lines = text.Replace("\r\n", "\n").Split('\n');

                // 提取类级特性（第一处 "public class|public partial class" 之前的连续特性）
                var classAuth = ExtractAuthTokens(lines.Take(ClassDeclarationLine(lines)).ToArray());

                // 扫描 HTTP Action
                for (var i = 0; i < lines.Length; i++)
                {
                    if (!HttpVerbRegex.IsMatch(lines[i]))
                    {
                        continue;
                    }

                    // 收集紧邻上方（含本行之前）的特性块
                    var block = CollectAttributeBlock(lines, i);
                    var methodAuth = ExtractAuthTokens(block.Select(b => lines[b]).ToArray());

                    var hasAuth = AuthAttributeMarkers.Any(marker => classAuth.Contains(marker) || methodAuth.Contains(marker));
                    if (hasAuth)
                    {
                        continue;
                    }

                    var methodName = ExtractMethodName(lines, i);
                    offenders.Add($"{Path.GetFileName(file)}::{methodName} [{lines[i].Trim()}]");
                }
            }

            offenders.Should().BeEmpty(
                "以下 HTTP Action 缺少授权特性（[Authorize]/[AllowAnonymous]/[PermissionAuthorize]），"
                + "会落入'不写特性 = 匿名可访问'的裸奔状态：\n" + string.Join("\n", offenders));
        }

        /// <summary>
        /// 找 "public class" 所在行（取其前方连续特性作为类级特性）。
        /// </summary>
        private static int ClassDeclarationLine(string[] lines)
        {
            for (var i = 0; i < lines.Length; i++)
            {
                if (Regex.IsMatch(lines[i], @"public\s+(?:abstract\s+)?(?:partial\s+)?class\s+"))
                {
                    return i;
                }
            }
            return 0;
        }

        /// <summary>
        /// 从 HTTP 特性行向上下两侧收集相邻的连续特性行（授权特性可能写在 HTTP 特性上方或下方）。
        /// </summary>
        private static int[] CollectAttributeBlock(string[] lines, int httpLine)
        {
            var block = new List<int>();
            // 向上收集（含 [AllowAnonymous] 写在 [HttpGet] 上方的情况）
            for (var i = httpLine - 1; i >= 0 && (lines[i].Trim().StartsWith('[') || string.IsNullOrWhiteSpace(lines[i])); i--)
            {
                if (lines[i].Trim().StartsWith('['))
                {
                    block.Add(i);
                }
            }
            // 向下收集到方法签名前（[PermissionAuthorize(...)] 写在 [HttpPost] 下方的情况）
            for (var i = httpLine + 1; i < lines.Length && (lines[i].Trim().StartsWith('[')); i++)
            {
                block.Add(i);
            }
            return block.ToArray();
        }

        /// <summary>
        /// 从特性行文本里提取授权特性名（去掉命名空间限定，取最后一段标识符）。
        /// </summary>
        private static List<string> ExtractAuthTokens(string[] attrLines)
        {
            var tokens = new List<string>();
            foreach (var line in attrLines)
            {
                foreach (Match match in AttributeLineRegex.Matches(line))
                {
                    var body = match.Groups[1].Value.Trim();
                    // 形如 Authorize / AllowAnonymous / PermissionAuthorize(...)
                    var name = body.Split('(')[0].Split('.').Last().Trim();
                    tokens.Add(name);
                }
            }
            return tokens;
        }

        /// <summary>
        /// 取 Action 方法名（HTTP 特性后第一个 "public ... Method(" 中的方法名）。
        /// </summary>
        private static string ExtractMethodName(string[] lines, int from)
        {
            for (var i = from; i < lines.Length; i++)
            {
                var m = Regex.Match(lines[i], @"public\s+(?:async\s+)?[\w<>\[\],\?\s]+\s+(\w+)\s*\(");
                if (m.Success)
                {
                    return m.Groups[1].Value;
                }
            }
            return "?";
        }
    }
}
