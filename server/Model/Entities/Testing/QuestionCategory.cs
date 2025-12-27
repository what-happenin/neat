using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;

namespace Model.Entities.Testing
{
    /// <summary>
    /// 题目分类
    /// </summary>
    public class QuestionCategory : CategoryEntity<long>
    {
        /// <summary>
        /// 所属题库ID
        /// </summary>
        [Display(Name = "所属题库")]
        [Required]
        public long QuestionBankId { get; set; }

        /// <summary>
        /// 课程Id
        /// </summary>
        [Display(Name = "所属课程")]
        public long? CourseId { get; set; }

        /// <summary>
        /// 题目数量（统计字段）
        /// </summary>
        [Display(Name = "题目数量")]
        public int QuestionCount { get; set; } = 0;

        /// <summary>
        /// 父分类
        /// </summary>
        [ForeignKey(nameof(ParentId))]

        public List<QuestionCategory> Children { get;set; } = [];
       
    }
}
