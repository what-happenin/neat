using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Domain.Abstractions.Entities
{
    /// <summary>
    /// 基础实体抽象类 (泛型)
    /// </summary>
    /// <typeparam name="TKey">主键类型</typeparam>
    [Comment("基础实体类")]
    public abstract class Entity<TKey> : IEntity<TKey>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Comment("主键ID")]
        public virtual TKey Id { get; set; } = default!;

        /// <summary>
        /// 重写相等比较
        /// </summary>
        public override bool Equals(object? obj)
        {
            if (obj is not Entity<TKey> other)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            if (GetType() != other.GetType())
            {
                return false;
            }

            if (Id == null || other.Id == null || Id.Equals(default(TKey)) || other.Id.Equals(default(TKey)))
            {
                return false;
            }

            return Id.Equals(other.Id);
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
        public static bool operator ==(Entity<TKey>? a, Entity<TKey>? b)
        {
            if (a is null && b is null)
            {
                return true;
            }

            if (a is null || b is null)
            {
                return false;
            }

            return a.Equals(b);
        }

        /// <summary>
        /// 不等操作符
        /// </summary>
        public static bool operator !=(Entity<TKey>? a, Entity<TKey>? b)
        {
            return !(a == b);
        }
    }

    /// <summary>
    /// 基础实体抽象类 (默认 long)
    /// </summary>
    public abstract class Entity : Entity<long>, IEntity
    {
    }
}
