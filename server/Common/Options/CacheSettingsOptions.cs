namespace Common.Options
{
    /// <summary>
    /// 缓存设置选项
    /// </summary>
    public class CacheSettingsOptions
    {
        public const string SectionName = "CacheSettings";

        /// <summary>
        /// 是否启用缓存
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// 缓存提供者 (InMemory | Redis)
        /// </summary>
        public string Provider { get; set; }

        /// <summary>
        /// 实例名称(用于Redis Key前缀等)
        /// </summary>
        public string InstanceName { get; set; }
    }
}
