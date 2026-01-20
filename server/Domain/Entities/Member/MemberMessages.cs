using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Entities.Learning;
using Domain.Entities.System;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Member
{
    /// <summary>
    /// 站内消息
    /// </summary>
    [Table("Message", Schema = "member")]
    [Comment("站内消息表")]
    [Index(nameof(UserId))]
    [Index(nameof(IsRead))]
    [Index(nameof(AddTime))]
    public class MemberMessages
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
        [Display(Name = "接收用户")]
        [Comment("接收用户ID")]
        public int? UserId { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        [Display(Name = "标题")]
        [StringLength(128)]
        [Comment("标题")]
        public string? Title { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        [Display(Name = "内容")]
        [Column(TypeName = "text")]
        [Comment("内容")]
        public string? Content { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        [Comment("创建时间")]
        public DateTime AddTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 是否已读
        /// </summary>
        [Display(Name = "是否已读")]
        [Comment("是否已读")]
        public byte IsRead { get; set; } = 0;

        /// <summary>
        /// 读取时间
        /// </summary>
        [Display(Name = "读取时间")]
        [Comment("读取时间")]
        public DateTime? ReadTime { get; set; }


        /// <summary>
        /// 用户信息
        /// </summary>
        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }
    }
}
