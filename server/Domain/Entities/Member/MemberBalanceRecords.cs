using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Domain.Entities.System;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Member
{
    /// <summary>
    /// 会员余额记录
    /// </summary>
    [Table("BalanceRecord", Schema = "member")]
    [Comment("会员余额记录表")]
    [Index(nameof(UserId))]
    [Index(nameof(AddTime))]
    public class MemberBalanceRecords
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Comment("自增ID")]
        public int Id { get; set; }

        /// <summary>
        /// 所属用户ID
        /// </summary>
        [Display(Name = "所属用户")]
        [Comment("所属用户ID")]
        public int? UserId { get; set; }

        /// <summary>
        /// 所属用户名
        /// </summary>
        [Display(Name = "用户名")]
        [StringLength(128)]
        [Comment("用户名")]
        public string? UserName { get; set; }

        /// <summary>
        /// 当前金额
        /// </summary>
        [Display(Name = "当前金额")]
        [Column(TypeName = "decimal(18, 2)")]
        [Comment("当前金额")]
        public decimal CurrAmount { get; set; }

        /// <summary>
        /// 增减金额
        /// </summary>
        [Display(Name = "增减金额")]
        [Column(TypeName = "decimal(18, 2)")]
        [Comment("增减金额")]
        public decimal Value { get; set; }

        /// <summary>
        /// 备注说明
        /// </summary>
        [Display(Name = "备注说明")]
        [StringLength(512)]
        [Comment("备注说明")]
        public string? Description { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        [Comment("创建时间")]
        public DateTime AddTime { get; set; } = DateTime.Now;


        /// <summary>
        /// 用户信息
        /// </summary>
        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }
    }
}
