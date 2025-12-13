using System;
using System.ComponentModel.DataAnnotations;

namespace Model.ViewModels
{
    /// <summary>
    /// 题库查询参数
    /// 说明：对象化查询参数，支持与分页参数组合使用。
    /// </summary>
    public class QuestionBankParameter : BaseParameter
    {
        /// <summary>
        /// 课程ID（筛选）
        /// </summary>
        public long? CourseId { get; set; }

        /// <summary>
        /// 是否启用（筛选）
        /// </summary>
        public bool? IsActive { get; set; }
        
    }
}

