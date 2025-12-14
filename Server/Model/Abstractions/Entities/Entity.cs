using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Abstractions.Entities
{
    /// <summary>
    /// 基础实体抽象类
    /// </summary>
    [Comment("基础实体类")]
    public abstract class Entity : IEntity
    {
        /// <summary>
        /// 主键 - 统一使用long类型，支持雪花ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Comment("主键ID")]
        public virtual long Id { get; set; }

        /// <summary>
        /// 重写相等比较
        /// </summary>
        public override bool Equals(object? obj)
        {
            if (obj is not Entity other)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            if (GetType() != other.GetType())
                return false;

            if (Id == 0 || other.Id == 0)
                return false;

            return Id == other.Id;
        }

        /// <summary>
        /// 重写哈希码
        /// </summary>
        public override int GetHashCode()
        {
            return (GetType().ToString() + Id).GetHashCode();
        }

        /// <summary>
        /// 相等操作符
        /// </summary>
        public static bool operator ==(Entity? a, Entity? b)
        {
            if (a is null && b is null)
                return true;

            if (a is null || b is null)
                return false;

            return a.Equals(b);
        }

        /// <summary>
        /// 不等操作符
        /// </summary>
        public static bool operator !=(Entity? a, Entity? b)
        {
            return !(a == b);
        }
    }
}