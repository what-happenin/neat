using Microsoft.EntityFrameworkCore;

namespace Domain.Abstractions.Entities
{
    /// <summary>
    /// 业务雪花ID接口
    /// </summary>
    public interface IBusinessSnowflakeId
    {
        /// <summary>
        /// 业务唯一标识 (雪花ID)
        /// </summary>
        [Comment("业务唯一ID (Snowflake)")]
        long SnowId { get; set; }
    }
}
