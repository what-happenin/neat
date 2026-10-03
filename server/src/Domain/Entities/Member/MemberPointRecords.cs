using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Domain.Entities.System;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Member
{
    /// <summary>
    /// 会员积分记录
    /// </summary>
    [Table("PointRecord", Schema = "member")]
    [Comment("会员积分记录表")]
    [Index(nameof(UserId))]
    [Index(nameof(AddTime))]
    public class MemberPointRecords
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
        /// 当前积分
        /// </summary>
        [Display(Name = "当前积分")]
        [Comment("当前积分")]
        public int CurrPoint { get; set; }

        /// <summary>
        /// 增减积分
        /// </summary>
        [Display(Name = "增减积分")]
        [Comment("增减积分")]
        public int Value { get; set; }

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
