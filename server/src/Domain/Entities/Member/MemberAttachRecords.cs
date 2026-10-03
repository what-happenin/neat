using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Domain.Entities.System;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Member
{
    /// <summary>
    /// 会员附件记录
    /// </summary>
    [Table("AttachRecord", Schema = "member")]
    [Comment("会员附件记录表")]
    [Index(nameof(UserId))]
    [Index(nameof(AttachId))]
    public class MemberAttachRecords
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
        /// 所属附件ID
        /// </summary>
        [Display(Name = "所属附件")]
        [Comment("所属附件ID")]
        public long AttachId { get; set; }

        /// <summary>
        /// 文件名称
        /// </summary>
        [Display(Name = "文件名称")]
        [StringLength(512)]
        [Comment("文件名称")]
        public string? FileName { get; set; }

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
