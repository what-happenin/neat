using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Abstractions.Entities;
using System.ComponentModel.DataAnnotations;
using Domain.Entities;

namespace Domain.Entities.Learning
{
    /// <summary>
    /// 课程和课程资源的关联表
    /// </summary>
    /// <remarks>
    /// 关联表建议统一增加Map后缀
    /// </remarks>
    public class CourseResourceMap : AuditableEntity
    {
        [Display(Name = "课程ID")]
        public long CourseId { get; set; }
        [Display(Name = "资源ID")]
        public long ResourceId { get; set; }

        // 导航属性（数据库可不创建外键约束，EF 仍可用于 Include 联结）
        public Course? Course { get; set; }
        public Resource? Resource { get; set; }
    }
}