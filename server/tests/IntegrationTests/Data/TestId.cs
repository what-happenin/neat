namespace IntegrationTests.Data
{
    /// <summary>
    /// 测试数据唯一化工具：为造数生成唯一后缀，避免撞上唯一索引（如用户名、编码），
    /// 使同一测试可重复运行；数据清理依赖每测试事务回滚，无需手工删数。
    /// </summary>
    public static class TestId
    {
        /// <summary>
        /// 生成带下划线前缀的唯一后缀（例如 <c>_a1b2c3...</c>）。
        /// </summary>
        public static string UniqueSuffix()
        {
            return "_" + Guid.NewGuid().ToString("N");
        }

        /// <summary>
        /// 生成 32 位无横线 GUID 字符串。
        /// </summary>
        public static string NewId()
        {
            return Guid.NewGuid().ToString("N");
        }
    }
}


