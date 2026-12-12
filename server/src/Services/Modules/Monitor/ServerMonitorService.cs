using Contracts.Modules.Monitor;
using Domain.Dtos.Monitor;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Services.Modules.Monitor
{
    /// <summary>
    /// 服务器监控服务：采集当前进程/容器视角的 CPU / 内存 / 磁盘 / 节点信息。
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 全部用 .NET 原生 API / Linux 伪文件系统读取，不引第三方探针/agent
    /// 2. 单项采集失败返回默认值/null，不抛异常，前端显示 --
    /// 3. 状态判定阈值：正常 &lt;60 / 警告 60-80 / 危险 &gt;80，全站一处维护
    /// 4. Docker 容器视角：/proc 与 /proc/mounts 反映容器内状态，与宿主机有差异（可接受）
    /// </remarks>
    public class ServerMonitorService : IServerMonitorService
    {
        /// <summary>状态阈值常量（正常/警告分界）</summary>
        public const double NormalMax = 60;

        /// <summary>状态阈值常量（警告/危险分界）</summary>
        public const double WarningMax = 80;

        /// <inheritdoc />
        public async Task<ServerMonitorDto> GetServerMonitorAsync()
        {
            var cpu = await GetCpuInfoAsync();
            var memory = GetMemoryInfo();
            var disks = GetDiskInfo();
            var node = GetNodeInfo();

            var maxDisk = disks.Count > 0 ? disks.Max(d => d.Usage) : 0;

            return new ServerMonitorDto
            {
                Overview = new ServerOverviewDto
                {
                    CpuUsage = cpu.User + cpu.System,
                    CpuCores = cpu.Cores,
                    CpuSystem = cpu.System,
                    MemoryUsage = memory.Usage,
                    MemoryTotal = memory.Total,
                    MemoryUsed = memory.Used,
                    MemoryFree = memory.Free,
                    AppProcessMemory = memory.App,
                    AppProcessUsage = memory.Total > 0
                        ? Math.Round(memory.App * 100.0 / memory.Total, 1)
                        : 0,
                    DiskMaxUsage = Math.Round(maxDisk, 1),
                    DiskMountCount = disks.Count,
                },
                Cpu = cpu,
                Memory = memory,
                Disks = disks.OrderByDescending(d => d.Usage).ToList(),
                Node = node,
            };
        }

        /// <summary>
        /// CPU 明细：双次采样差值计算当前使用率（系统整体 + 当前进程两个视角），
        /// 用户/系统/空闲占比（Linux 读 /proc/stat 双次累计值差值，Windows 用 GetSystemTimes 双次差值）
        /// </summary>
        private async Task<ServerCpuDto> GetCpuInfoAsync()
        {
            var cores = Environment.ProcessorCount > 0 ? Environment.ProcessorCount : 1;

            // 第一次采样：系统整体累计时间 + 当前进程累计时间
            var procUtc1 = Process.GetCurrentProcess().TotalProcessorTime;
            var (kernel1, user1, idle1) = SnapshotCpuTimesUtc();

            await Task.Delay(500);

            // 第二次采样
            var procUtc2 = Process.GetCurrentProcess().TotalProcessorTime;
            var (kernel2, user2, idle2) = SnapshotCpuTimesUtc();

            var totalDelta = (kernel2 - kernel1) + (user2 - user1) + (idle2 - idle1);
            double user = 0, system = 0, idle = 0;
            if (totalDelta > 0)
            {
                user = (user2 - user1) * 100.0 / totalDelta;
                system = (kernel2 - kernel1) * 100.0 / totalDelta;
                idle = (idle2 - idle1) * 100.0 / totalDelta;
            }

            // 当前进程使用率（进程视角，供参考）
            var procDelta = (procUtc2 - procUtc1).TotalMilliseconds / 500 / cores * 100d;
            if (procDelta < 0) procDelta = 0;
            if (procDelta > 100) procDelta = 100;

            return new ServerCpuDto
            {
                Cores = cores,
                User = RoundSafe(user),
                System = RoundSafe(system),
                Idle = RoundSafe(idle),
            };
        }

        /// <summary>
        /// 快照系统整体 CPU 累计时间（100ns 单位）：内核态进程时间（含空闲）、用户态时间、空闲时间。
        /// Linux 读 /proc/stat line=cpu1；Windows 调 kernel32 GetSystemTimes。
        /// </summary>
        private static (ulong Kernel, ulong User, ulong Idle) SnapshotCpuTimesUtc()
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    var line = File.ReadLines("/proc/stat").FirstOrDefault(l => l.StartsWith("cpu ", StringComparison.Ordinal));
                    if (string.IsNullOrEmpty(line))
                    {
                        return (0, 0, 0);
                    }

                    // cpu  user nice system idle iowait irq softirq steal
                    var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length < 5)
                    {
                        return (0, 0, 0);
                    }

                    ulong user = ulong.Parse(parts[1]);
                    ulong nice = ulong.Parse(parts[2]);
                    ulong system = ulong.Parse(parts[3]);
                    ulong idle = ulong.Parse(parts[4]);
                    ulong iowait = parts.Length > 5 ? ulong.Parse(parts[5]) : 0;
                    ulong irq = parts.Length > 6 ? ulong.Parse(parts[6]) : 0;
                    ulong softirq = parts.Length > 7 ? ulong.Parse(parts[7]) : 0;

                    // 内核态时间 = system + irq + softirq（不含 idle；idle 单独计从空闲）
                    return (system + irq + softirq, user + nice, idle + iowait);
                }

                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    if (GetSystemTimes(out var idleFt, out var kernelFt, out var userFt))
                    {
                        // 注意：GetSystemTimes 的 kernel 时间已包含 idle，纯内核态时间须扣除 idle
                        var idleNs = ToUInt64(idleFt);
                        var kernelNs = ToUInt64(kernelFt);
                        var kernelOnly = kernelNs >= idleNs ? kernelNs - idleNs : 0;
                        return (kernelOnly, ToUInt64(userFt), idleNs);
                    }
                }
            }
            catch
            {
                // 快照失败返回 0（差值恒 0，界面显示 --）
            }

            return (0, 0, 0);
        }

        /// <summary>
        /// 内存明细：Linux 读 /proc/meminfo；Windows 用 GlobalMemoryStatusEx 读物理内存总量/可用量
        /// </summary>
        private ServerMemoryDto GetMemoryInfo()
        {
            long total = 0, available = 0;
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                (total, available) = ReadMemInfoLinux();
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                var status = new MEMORYSTATUSEX { DwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>() };
                if (GlobalMemoryStatusEx(ref status))
                {
                    total = (long)status.UllTotalPhys;
                    available = (long)status.UllAvailPhys;
                }
            }
            // 其它平台：保持 0 表示"未能获取"，界面显示 --

            var app = Process.GetCurrentProcess().WorkingSet64;
            long used = total > 0 ? Math.Max(0, total - available) : 0;
            var usage = total > 0 ? Math.Round(used * 100.0 / total, 1) : 0;

            return new ServerMemoryDto
            {
                Total = total,
                Used = used,
                Free = Math.Max(0, total - used),
                App = app,
                Usage = usage,
            };
        }

        /// <summary>
        /// 磁盘挂载点：Linux 读 /proc/mounts（过滤伪文件系统），Windows 用 DriveInfo.GetDrives()
        /// </summary>
        private List<ServerDiskDto> GetDiskInfo()
        {
            var result = new List<ServerDiskDto>();

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                result = ReadMountsLinux();
            }
            else
            {
                try
                {
                    foreach (var drive in DriveInfo.GetDrives())
                    {
                        try
                        {
                            if (!drive.IsReady)
                            {
                                continue;
                            }

                            var total = drive.TotalSize;
                            var free = drive.AvailableFreeSpace;
                            if (total <= 0)
                            {
                                continue;
                            }

                            var used = total - free;
                            var usage = used * 100.0 / total;
                            result.Add(new ServerDiskDto
                            {
                                Path = drive.Name,
                                FileSystem = drive.DriveFormat,
                                Total = total,
                                Used = Math.Max(0, used),
                                Free = Math.Max(0, free),
                                Usage = Math.Round(usage, 1),
                                Status = JudgeStatus(usage),
                            });
                        }
                        catch
                        {
                            // 单个盘读失败跳过
                        }
                    }
                }
                catch
                {
                    // 列举失败返回空列表（前端空态）
                }
            }

            return result;
        }

        /// <summary>
        /// 节点信息：服务器 + .NET 运行环境完整字段
        /// </summary>
        private ServerNodeDto GetNodeInfo()
        {
            var process = Process.GetCurrentProcess();
            var startedAt = DateTimeOffset.MinValue;
            try
            {
                // Windows 下 Process.StartTime 可能抛异常；用 Environment.TickCount64 兜底
                startedAt = process.StartTime.ToUniversalTime();
            }
            catch
            {
                startedAt = DateTimeOffset.UtcNow.AddMilliseconds(-Environment.TickCount64);
            }

            var uptimeTotalMinutes = Math.Max(0, (DateTimeOffset.UtcNow - startedAt).TotalMinutes);
            var days = (int)(uptimeTotalMinutes / 1440);
            var hours = (int)(uptimeTotalMinutes % 1440 / 60);
            var mins = (int)(uptimeTotalMinutes % 60);

            return new ServerNodeDto
            {
                ServerName = TryGetHostName(),
                OperatingSystem = RuntimeInformation.OSDescription,
                Ip = TryGetLocalIp(),
                Architecture = RuntimeInformation.OSArchitecture.ToString(),
                RuntimeName = ".NET",
                RuntimeVersion = RuntimeInformation.FrameworkDescription.Replace(".NET ", "", StringComparison.OrdinalIgnoreCase),
                StartedAt = startedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                Uptime = $"{days}天{hours}小时{mins}分钟",
                InstallPath = TryGetRuntimeDirectory(),
                ProjectPath = Environment.CurrentDirectory,
            };
        }

        /// <summary>Linux /proc/meminfo 解析：MemTotal / MemAvailable（字节）</summary>
        private static (long Total, long Available) ReadMemInfoLinux()
        {
            try
            {
                long total = 0, available = 0;
                foreach (var line in File.ReadLines("/proc/meminfo"))
                {
                    if (line.StartsWith("MemTotal:", StringComparison.Ordinal))
                    {
                        total = ParseMeminfoKb(line);
                    }
                    else if (line.StartsWith("MemAvailable:", StringComparison.Ordinal))
                    {
                        available = ParseMeminfoKb(line);
                    }
                }

                return (total, available);
            }
            catch
            {
                return (0, 0);
            }
        }

        /// <summary>解析 /proc/meminfo 行的 kB → 字节</summary>
        private static long ParseMeminfoKb(string line)
        {
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
            {
                return 0;
            }

            return long.TryParse(parts[1], out var kb) ? kb * 1024 : 0;
        }

        /// <summary>Linux /proc/mounts 解析：挂载点 + 文件系统 + 用量（过滤伪文件系统）</summary>
        private static List<ServerDiskDto> ReadMountsLinux()
        {
            var result = new List<ServerDiskDto>();
            var seen = new HashSet<string>(); // 同挂载点去重

            try
            {
                foreach (var line in File.ReadLines("/proc/mounts"))
                {
                    // device mount_point fs_type options ... 
                    var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length < 3)
                    {
                        continue;
                    }

                    var mount = parts[1];
                    var fsType = parts[2];

                    // 伪文件系统/特殊挂载过滤
                    if (IsPseudoFileSystem(fsType) || IsPseudoMount(mount) || !seen.Add(mount))
                    {
                        continue;
                    }

                    try
                    {
                        var info = new DriveInfo(mount);
                        if (!info.IsReady || info.TotalSize <= 0)
                        {
                            // 无容量信息（如 /proc 本身）跳过
                            continue;
                        }

                        var total = info.TotalSize;
                        var free = info.AvailableFreeSpace;
                        var used = Math.Max(0, total - free);
                        var usage = used * 100.0 / total;
                        result.Add(new ServerDiskDto
                        {
                            Path = mount,
                            FileSystem = fsType,
                            Total = total,
                            Used = used,
                            Free = Math.Max(0, free),
                            Usage = Math.Round(usage, 1),
                            Status = JudgeStatus(usage),
                        });
                    }
                    catch
                    {
                        // 单个挂载读取失败跳过
                    }
                }
            }
            catch
            {
                // 整体失败返回空列表
            }

            return result;
        }

        /// <summary>判断是否为伪文件系统（不展示容量）</summary>
        private static bool IsPseudoFileSystem(string fsType)
            => fsType is "proc" or "sysfs" or "tmpfs" or "devpts" or "devtmpfs" or "cgroup" or "cgroup2"
                or "overlay" or "shm" or "mqueue" or "securityfs" or "debugfs" or "tracefs"
                or "pstore" or "hugetlbfs" or "autofs" or "nfs" or "nfs4" or "fuse.sshfs";

        /// <summary>判断是否为伪挂载路径（/proc /sys /dev 下）</summary>
        private static bool IsPseudoMount(string mount)
            => mount == "/proc" || mount == "/sys" || mount == "/dev"
                || mount.StartsWith("/proc/", StringComparison.Ordinal)
                || mount.StartsWith("/sys/", StringComparison.Ordinal)
                || mount.StartsWith("/dev/", StringComparison.Ordinal)
                || mount.StartsWith("/var/lib/docker", StringComparison.Ordinal);

        /// <summary>状态判定：&lt;60 正常 / 60-80 警告 / &gt;80 危险；NaN/负值兜底为正常</summary>
        public static int JudgeStatus(double usage)
        {
            if (double.IsNaN(usage) || double.IsInfinity(usage) || usage < 0)
            {
                return 0;
            }

            return usage < NormalMax ? 0 : usage <= WarningMax ? 1 : 2;
        }

        /// <summary>主机名（容器 ID / 机器名）</summary>
        private static string TryGetHostName()
        {
            try
            {
                return Environment.MachineName;
            }
            catch
            {
                return "--";
            }
        }

        /// <summary>首个非环回 IPv4 地址</summary>
        private static string TryGetLocalIp()
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                var ip = host.AddressList.FirstOrDefault(a =>
                    a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a));
                return ip?.ToString() ?? "--";
            }
            catch
            {
                return "--";
            }
        }

        /// <summary>.NET 运行时安装路径</summary>
        private static string TryGetRuntimeDirectory()
        {
            try
            {
                return Path.GetDirectoryName(typeof(object).Assembly.Location) ?? "--";
            }
            catch
            {
                return "--";
            }
        }

        /// <summary>安全取整（NaN/Infinity 兜底 0）</summary>
        private static double RoundSafe(double value)
            => double.IsNaN(value) || double.IsInfinity(value) ? 0 : Math.Round(value, 1);

        // ---------- Windows P/Invoke（仅 Windows 平台编译/运行有定义，Linux 分支不会触达） ----------

        /// <summary>system 累计时间结算（FILETIME → ulong，100ns 单位）</summary>
        private static ulong ToUInt64(FILETIME ft)
            => (ulong)(uint)ft.DwHighDateTime << 32 | (uint)ft.DwLowDateTime;

        [StructLayout(LayoutKind.Sequential)]
        private struct FILETIME
        {
            public uint DwLowDateTime;
            public uint DwHighDateTime;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MEMORYSTATUSEX
        {
            public uint DwLength;
            public uint DwMemoryLoad;
            public ulong UllTotalPhys;
            public ulong UllAvailPhys;
            public ulong UllTotalPageFile;
            public ulong UllAvailPageFile;
            public ulong UllTotalVirtual;
            public ulong UllAvailVirtual;
            public ulong UllAvailExtendedVirtual;
        }

        [DllImport("kernel32.dll", SetLastError = false)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetSystemTimes(out FILETIME lpIdleTime, out FILETIME lpKernelTime, out FILETIME lpUserTime);

        [DllImport("kernel32.dll", SetLastError = false)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);
    }
}