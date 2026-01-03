using IdGen;

namespace Common.Infrastructure.Id
{
    /// <summary>
    /// 全局唯一ID生成器 (Snowflake算法)
    /// </summary>
    public static class Snowflake
    {
        // 默认机器ID为0，分布式部署时应从配置读取
        private static readonly IdGenerator _generator = new IdGenerator(0, new IdGeneratorOptions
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
