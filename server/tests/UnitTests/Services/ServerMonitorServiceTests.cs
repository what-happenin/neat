using FluentAssertions;
using Services.Modules.Monitor;
using Xunit;

namespace UnitTests.Services
{
    /// <summary>
    /// 服务器监控冒烟单测：状态判定边界 + 采集兜底行为（不依赖真实系统状态）。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class ServerMonitorServiceTests
    {
        [Theory]
        [InlineData(0, 0)]       // 0% → 正常
        [InlineData(59.9, 0)]    // 低于 60 → 正常
        [InlineData(60, 1)]      // 恰好 60 → 警告
        [InlineData(79.9, 1)]    // 60-80 区间 → 警告
        [InlineData(80, 1)]      // 恰好 80 → 警告（警告区间上界含 80）
        [InlineData(80.1, 2)]    // 超过 80 → 危险
        [InlineData(99.9, 2)]    // 高占用 → 危险
        public void JudgeStatus_ShouldClassify_ByThreshold(double usage, int expected)
        {
            ServerMonitorService.JudgeStatus(usage).Should().Be(expected);
        }

        [Fact]
        public void JudgeStatus_NegativeUsage_ShouldBeNormal()
        {
            // 负值边界：采集异常兜底为 0，判正常
            ServerMonitorService.JudgeStatus(-5).Should().Be(0);
        }

        [Fact]
        public void JudgeStatus_Nan_ShouldBeNormal()
        {
            // NaN 边界：parse 失败兜底为 0，判正常（不应落入危险）
            ServerMonitorService.JudgeStatus(double.NaN).Should().Be(0);
        }

        [Theory]
        [InlineData("proc", true)]
        [InlineData("sysfs", true)]
        [InlineData("tmpfs", true)]
        [InlineData("ext4", false)]
        [InlineData("xfs", false)]
        [InlineData("fuse.sshfs", true)]  // 网络/特殊 fs 不展示容量
        public void IsPseudoFileSystem_ShouldFilter_PseudoAndSpecial(string fsType, bool expected)
        {
            // 通过反射验证私有过滤逻辑与 `disks` 采集的过滤口径一致
            typeof(ServerMonitorService)
                .GetMethod("IsPseudoFileSystem", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                .Invoke(null, new object[] { fsType })
                .Should().Be(expected);
        }

        [Theory]
        [InlineData("/proc", true)]
        [InlineData("/sys/block", true)]
        [InlineData("/dev/shm", true)]
        [InlineData("/home", false)]
        [InlineData("/etc/hosts", false)]
        public void IsPseudoMount_ShouldFilter_SystemPaths(string mount, bool expected)
        {
            typeof(ServerMonitorService)
                .GetMethod("IsPseudoMount", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                .Invoke(null, new object[] { mount })
                .Should().Be(expected);
        }
    }
}