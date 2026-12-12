namespace Domain.Dtos.Monitor
{
    /// <summary>
    /// 服务器监控聚合数据（GET api/admin/monitor/server）
    /// </summary>
    public class ServerMonitorDto
    {
        /// <summary>概览四卡</summary>
        public ServerOverviewDto Overview { get; set; } = new();

        /// <summary>CPU 明细</summary>
        public ServerCpuDto Cpu { get; set; } = new();

        /// <summary>内存明细</summary>
        public ServerMemoryDto Memory { get; set; } = new();

        /// <summary>磁盘挂载点列表（按使用率降序）</summary>
        public List<ServerDiskDto> Disks { get; set; } = new();

        /// <summary>节点信息</summary>
        public ServerNodeDto Node { get; set; } = new();
    }

    /// <summary>
    /// 概览四卡：CPU / 内存 / 磁盘最高 / 应用进程内存
    /// </summary>
    public class ServerOverviewDto
    {
        /// <summary>CPU 使用率（%）</summary>
        public double CpuUsage { get; set; }

        /// <summary>逻辑核心数</summary>
        public int CpuCores { get; set; }

        /// <summary>CPU 系统态占比（%）</summary>
        public double CpuSystem { get; set; }

        /// <summary>内存使用率（%）</summary>
        public double MemoryUsage { get; set; }

        /// <summary>内存总量（字节）</summary>
        public long MemoryTotal { get; set; }

        /// <summary>已用内存（字节）</summary>
        public long MemoryUsed { get; set; }

        /// <summary>空闲内存（字节）</summary>
        public long MemoryFree { get; set; }

        /// <summary>应用进程内存（字节）</summary>
        public long AppProcessMemory { get; set; }

        /// <summary>应用进程内存占总量百分比（%）</summary>
        public double AppProcessUsage { get; set; }

        /// <summary>磁盘最高使用率（%）</summary>
        public double DiskMaxUsage { get; set; }

        /// <summary>磁盘挂载点数量</summary>
        public int DiskMountCount { get; set; }
    }

    /// <summary>
    /// CPU 明细
    /// </summary>
    public class ServerCpuDto
    {
        /// <summary>逻辑核心数</summary>
        public int Cores { get; set; }

        /// <summary>用户态占比（%）</summary>
        public double User { get; set; }

        /// <summary>系统态占比（%）</summary>
        public double System { get; set; }

        /// <summary>空闲占比（%）</summary>
        public double Idle { get; set; }
    }

    /// <summary>
    /// 内存明细
    /// </summary>
    public class ServerMemoryDto
    {
        /// <summary>物理内存总量（字节）</summary>
        public long Total { get; set; }

        /// <summary>已用（字节）</summary>
        public long Used { get; set; }

        /// <summary>空闲（字节）</summary>
        public long Free { get; set; }

        /// <summary>应用进程内存（字节）</summary>
        public long App { get; set; }

        /// <summary>内存使用率（%）</summary>
        public double Usage { get; set; }
    }

    /// <summary>
    /// 磁盘挂载点
    /// </summary>
    public class ServerDiskDto
    {
        /// <summary>挂载点路径（如 /home/.cache / C:\）</summary>
        public string Path { get; set; } = string.Empty;

        /// <summary>文件系统类型（ext4 / NTFS）</summary>
        public string FileSystem { get; set; } = string.Empty;

        /// <summary>使用率（%）</summary>
        public double Usage { get; set; }

        /// <summary>已用（字节）</summary>
        public long Used { get; set; }

        /// <summary>总量（字节）</summary>
        public long Total { get; set; }

        /// <summary>可用（字节）</summary>
        public long Free { get; set; }

        /// <summary>状态：正常 / 警告 / 危险（0/1/2，判色用）</summary>
        public int Status { get; set; }
    }

    /// <summary>
    /// 节点信息（服务器 + .NET 运行环境）
    /// </summary>
    public class ServerNodeDto
    {
        /// <summary>服务器名称（主机名/容器 ID）</summary>
        public string ServerName { get; set; } = string.Empty;

        /// <summary>操作系统完整描述</summary>
        public string OperatingSystem { get; set; } = string.Empty;

        /// <summary>服务器 IP</summary>
        public string Ip { get; set; } = string.Empty;

        /// <summary>系统架构（x86_64 / arm64）</summary>
        public string Architecture { get; set; } = string.Empty;

        /// <summary>运行时名称（.NET）</summary>
        public string RuntimeName { get; set; } = ".NET";

        /// <summary>运行时版本（如 10.0.x）</summary>
        public string RuntimeVersion { get; set; } = string.Empty;

        /// <summary>进程启动时间（yyyy-MM-dd HH:mm:ss）</summary>
        public string StartedAt { get; set; } = string.Empty;

        /// <summary>运行时长（如 0天7小时7分钟）</summary>
        public string Uptime { get; set; } = string.Empty;

        /// <summary>运行时安装路径</summary>
        public string InstallPath { get; set; } = string.Empty;

        /// <summary>应用项目路径（当前目录）</summary>
        public string ProjectPath { get; set; } = string.Empty;
    }
}