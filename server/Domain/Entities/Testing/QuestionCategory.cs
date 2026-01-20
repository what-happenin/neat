using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Testing
{
    [Comment("题目分类")]
    [Index(nameof(QuestionBankId))]
    [Index(nameof(CourseId))]
    [Index(nameof(ParentId))]
    public class QuestionCategory : CategoryEntity<long>
    {
        [Display(Name = "所属题库")]
        [Comment("所属题库ID")]
        [Required]
        public long QuestionBankId { get; set; }

        [Display(Name = "所属课程")]
        [Comment("所属课程ID")]
        public long? CourseId { get; set; }

        [Display(Name = "题目数量")]
        [Comment("题目数量")]
        public int QuestionCount { get; set; } = 0;

        /// <summary>
        /// 父分类
        /// </summary>
        [ForeignKey(nameof(ParentId))]
        public List<QuestionCategory> Children { get;set; } = [];
       
    }
}
