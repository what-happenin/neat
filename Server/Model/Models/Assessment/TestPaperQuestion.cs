using System;
using System.Collections.Generic;
using System.Text;

namespace Tiger.Module.Exams
{
    /// <summary>
    /// 试卷小题
    /// </summary>
    public class TestPaperQuestion
    {
        public Guid? TenantId { get; set; }
        /// <summary>
        /// 试卷ID
        /// </summary>
        public Guid TestPaperId { get; set; }

        /// <summary>
        /// 试卷大题ID
        /// </summary>
        public Guid TestPaperSectionId { get; set; }

        /// <summary>
        /// 题目分类
        /// </summary>
        public Guid QuestionCategoryId { get; set; }

        /// <summary>
        /// 试题ID
        /// </summary>
        public Guid QuestionId { get; set; }
        

        /// <summary>
        /// 顺序
        /// </summary>
        public int Sorting { get; set; }
        
        /// <summary>
        /// 每题分数
        /// </summary>
        public decimal Score { get; set; }

        /// <summary>
        /// 题目分类
        /// </summary>
        //public virtual QuestionCategory QuestionCategory { get; set; }

        /// <summary>
        /// 试卷
        /// </summary>
        public virtual TestPaper TestPaper { get; set; }

        /// <summary>
        /// 试卷大题
        /// </summary>
        public virtual TestPaperSection TestPaperSection { get; set; }
        
    }
}
