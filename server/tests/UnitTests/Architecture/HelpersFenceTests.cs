using System.IO;
using FluentAssertions;
using Xunit;

namespace UnitTests.Architecture
{
    /// <summary>
    /// H. Core/Helpers 收敛围栏：Core/Helpers 帮助类目录应被彻底删除。
    /// "帮助类"概念已清零，若目录重新出现，说明有新的帮助类被写入，判定为违规。
    /// </summary>
    public class HelpersFenceTests
    {
        private static string HelpersDir =>
            Path.Combine(RepoRoot.Find(), "server", "src", "Core", "Helpers");

        [Fact]
        [Trait("Category", "TemplateFence")]
        public void Helpers_Dir_ShouldNotExist()
        {
            Directory.Exists(HelpersDir).Should().BeFalse(
                "Core/Helpers 帮助类目录应已彻底删除，若存在则说明有新的帮助类被写入");
        }
    }
}
