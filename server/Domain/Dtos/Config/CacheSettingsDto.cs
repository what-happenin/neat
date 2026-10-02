using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Config
{
    public class CacheSettingsDto
    {
        /// <summary>
        /// 是否启用缓存
        /// </summary>
        [Display(Name = "是否启用缓存")]
        public bool Enabled { get; set; }

        /// <summary>
        /// 缓存服务器
        /// 可选项:"Redis"或"InMemory"
        /// </summary>
        [Display(Name = "缓存服务器")]
        public string? Provider { get; set; }

        /// <summary>
        /// Redis连接地址
        /// </summary>
        [Display(Name = "Redis连接地址")]
        public string? RedisServer { get; set; }

        /// <summary>
        /// 缓存实例名称
        /// 用于 Redis Key 前缀，防止共享实例中发生 Key 冲突（未配置时默认 Neat:）
        /// </summary>
        [Display(Name = "缓存实例名称")]
        public string? InstanceName { get; set; }

        /// <summary>
        /// Redis 连接失败时是否回退到内存缓存
        /// true：记录错误日志并降级为单机内存缓存（多实例部署下缓存不再共享）
        /// false：启动即快速失败
        /// </summary>
        [Display(Name = "Redis 失败时回退内存缓存")]
        public bool FallbackToInMemory { get; set; }

        /// <summary>
        /// 默认缓存过期时间（分钟）
        /// 未显式指定过期时间的缓存项使用该值；为空或小于等于 0 表示永不过期
        /// </summary>
        [Display(Name = "默认过期时间(分钟)")]
        public int? DefaultExpirationMinutes { get; set; }
    }
}
