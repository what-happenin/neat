using System.Collections.Generic;
using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace UnitTests.Architecture
{
    /// <summary>
    /// D. 模板公开边界断言：clients/ 产物基线只允许 admin/docs（web 为排除项），
    /// 保留范围（server/src、clients/admin）不得残留 DTcms 等旧版权标识。
    /// </summary>
    public class TemplateBoundaryFenceTests
    {
        private static string Root => RepoRoot.Find();
        private static string ClientsDir => Path.Combine(Root, "clients");

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void Clients_ShouldOnlyContain_AllowedOrExcludedDirs()
        {
            var dirs = Directory.GetDirectories(ClientsDir)
                .Select(d => Path.GetFileName(d) ?? string.Empty)
                .Where(d => !d.StartsWith("."))
                .ToArray();

            var known = TemplateFence.AllowedClientDirs.Concat(TemplateFence.ExcludedClientDirs).ToArray();
            var unknown = dirs.Where(d => !known.Contains(d)).ToArray();

            unknown.Should().BeEmpty(
                $"clients/ 出现了产物基线之外的目录：[{string.Join(", ", unknown)}]");
        }

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void KeepScopes_ShouldNotContain_ForbiddenMarks()
        {
            var roots = new[]
            {
                Path.Combine(Root, "server", "src"),
                Path.Combine(Root, "clients", "admin", "src"),
            };

            var hits = new List<string>();
            foreach (var r in roots)
            {
                if (!Directory.Exists(r))
                {
                    continue;
                }

                foreach (var file in Directory.EnumerateFiles(r, "*.*", SearchOption.AllDirectories))
                {
                    if (IsIgnoredPath(file))
                    {
                        continue;
                    }

                    if (!IsTextFile(file))
                    {
                        continue;
                    }

                    var content = File.ReadAllText(file);
                    foreach (var mark in TemplateFence.ForbiddenMarks)
                    {
                        if (content.Contains(mark))
                        {
                            hits.Add($"{Path.GetRelativePath(Root, file)} (含 {mark})");
                            break;
                        }
                    }
                }
            }

            hits.Should().BeEmpty(
                $"保留范围出现禁止的旧标识：\n{string.Join("\n", hits)}");
        }

        private static bool IsIgnoredPath(string file)
        {
            var sep = Path.DirectorySeparatorChar;
            return file.Contains(sep + "bin" + sep)
                || file.Contains(sep + "obj" + sep)
                || file.Contains(sep + "node_modules" + sep)
                || file.Contains(sep + "dist" + sep);
        }

        private static bool IsTextFile(string path)
        {
            var ext = Path.GetExtension(path).ToLowerInvariant();
            return ext is ".cs" or ".vue" or ".js" or ".ts" or ".json" or ".cshtml" or ".md" or ".css" or ".scss";
        }
    }
}
