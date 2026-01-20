using System;

namespace Domain.Abstractions.Entities
{
    /// <summary>
    /// 数据范围标记接口 - 用于行级权限控制
    /// </summary>
    /// <remarks>
    /// 实现此接口的实体将自动应用数据权限过滤：
    /// - V1 版本：仅使用 CreateId 进行"用户自有数据"过滤
    /// - 未来扩展：可通过 OrgId 实现组织级数据范围控制
    /// </remarks>
    public interface IDataScoped
    {
        /// <summary>
        /// 数据拥有者用户ID（必填）
        /// </summary>
        /// <remarks>
        /// V1 行级权限的唯一约束字段，用于标识数据归属
        /// </remarks>
        int CreateId { get; set; }

        /// <summary>
        /// 组织ID（预留字段）
        /// </summary>
        /// <remarks>
        /// 预留：未来组织维度数据权限控制
        /// 当前版本可为空，不影响现有逻辑
        /// </remarks>
        long? OrgId { get; set; }
    }
}
