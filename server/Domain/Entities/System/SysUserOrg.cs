using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.System
{
    /// <summary>
    /// 用户与组织关联表 (多对多)
    /// </summary>
    [Table("SysUserOrg")]
    [Comment("用户与组织关联表")]
    [PrimaryKey(nameof(UserId), nameof(OrgId))]
    public class SysUserOrg
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        [Comment("用户ID")]
        public int UserId { get; set; }

        /// <summary>
        /// 组织ID
        /// </summary>
        [Comment("组织ID")]
        public long OrgId { get; set; }
    }
}
