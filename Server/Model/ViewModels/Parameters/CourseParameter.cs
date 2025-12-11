using System;
using Model.Models.Learning.Enums;

namespace Model.ViewModels
{
    /// <summary>
    /// 课程查询参数（对象化）
    /// </summary>
    public class CourseParameter : BaseParameter
    {
        /// <summary>
        /// 限制数量
        /// </summary>
        public int Limit { get; set; } = 20;

        /// <summary>
        /// 分类ID（可空）
        /// </summary>
        public long? CategoryId { get; set; }

        /// <summary>
        /// 是否启用（可空）
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// 课程状态（可空）
        /// </summary>
        public new CourseStatus? Status { get; set; }
        
    }
}

