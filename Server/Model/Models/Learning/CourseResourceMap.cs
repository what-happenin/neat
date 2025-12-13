using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Model.Abstractions.Entities;
using System.ComponentModel.DataAnnotations;

namespace Model.Models.Learning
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

    }
}