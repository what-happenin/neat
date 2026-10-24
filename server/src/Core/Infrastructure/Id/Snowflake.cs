using IdGen;

namespace Core.Infrastructure.Id
{
    /// <summary>
    /// 全局唯一ID生成器 (Snowflake算法)
    /// </summary>
    public static class Snowflake
    {
        /// <summary>
        /// 机器号（0-1023）：优先取环境变量 SNOWFLAKE_MACHINE_ID，未设置则回退 0。
        /// 分布式多实例部署时须为每个实例设置不同机器号，避免生成重复 ID。
        /// </summary>
        private static readonly int MachineId =
            int.TryParse(Environment.GetEnvironmentVariable("SNOWFLAKE_MACHINE_ID"), out var id) && id is >= 0 and <= 1023
                ? id
                : 0;

        private static readonly IdGenerator _generator = new IdGenerator(MachineId, new IdGeneratorOptions
        {
            // 使用默认配置：41位时间戳 + 10位机器ID + 12位序列号
            // 适合单机或固定少量节点的集群
            IdStructure = new IdStructure(41, 10, 12),
            TimeSource = new DefaultTimeSource(new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc))
        });

        /// <summary>
        /// 生成下一个唯一ID
        /// </summary>
        /// <returns>long类型的唯一ID</returns>
        public static long Next()
        {
            return _generator.CreateId();
        }
    }
}
