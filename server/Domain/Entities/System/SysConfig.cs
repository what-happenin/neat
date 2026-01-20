using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.System
{
    /// <summary>
    /// 系统配置
    /// </summary>
    [Comment("系统配置")]
    [Index(nameof(Type))]
    public class SysConfig
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        [Comment("自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// 配置类型
        /// </summary>
        [Display(Name = "配置类型")]
        [Comment("配置类型")]
        [StringLength(30)]
        public string? Type { get; set; }

        /// <summary>
        /// Json格式数据
        /// </summary>
        [Display(Name = "Json格式数据")]
        [Comment("Json格式数据")]
        public string? JsonData { get; set; }
    }
}
