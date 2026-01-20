using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Entities.System;
using Domain.Entities.Order;
using Domain.WeChat;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Member
{
    /// <summary>
    /// 会员充值
    /// </summary>
    [Table("Recharge", Schema = "member")]
    [Comment("会员充值表")]
    [Index(nameof(UserId))]
    [Index(nameof(Status))]
    [Index(nameof(AddTime))]
    public class MemberRecharges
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
        /// 用户名
        /// </summary>
        [Display(Name = "用户名")]
        [StringLength(128)]
        [Comment("用户名")]
        public string? UserName { get; set; }

        /// <summary>
        /// 充值金额
        /// </summary>
        [Display(Name = "充值金额")]
        [Column(TypeName = "decimal(18, 2)")]
        [Comment("充值金额")]
        public decimal Amount { get; set; } = 0;

        /// <summary>
        /// 充值状态(0待办1完成2取消)
        /// </summary>
        [Display(Name = "状态")]
        [Comment("充值状态(0待办1完成2取消)")]
        public byte Status { get; set; } = 0;

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        [Comment("创建时间")]
        public DateTime AddTime { get; set; } = DateTime.Now;


        /// <summary>
        /// 订单支付列表
        /// </summary>
        public ICollection<OrderPayments>? OrderPayments { get; set; }

        /// <summary>
        /// 用户信息
        /// </summary>
        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }
    }
}
