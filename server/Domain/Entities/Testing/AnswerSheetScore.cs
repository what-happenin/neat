using System;
using System.Collections.Generic;
using System.Text;

namespace Tiger.Module.Exams
{
    public class AnswerSheetScore
    {
        /// <summary>
        /// 答卷表Id
        /// </summary>
        public Guid AnswerSheetId { get; set; }

        public Guid StudentId { get; set; }

        /// <summary>
        /// 考试表ID
        /// </summary>
        public Guid ExamId { get; set; }

        /// <summary>
        /// 评卷人Id
        /// </summary>
        public Guid JudgeUserId { get; set; }

        /// <summary>
        /// 实操人工阅卷分数
        /// </summary>
        public decimal? OperateManualScore { get; set; }
        /// <summary>
        /// 实操人工评分时间
        /// </summary>
        public DateTime? OperateManualScoreTime { get; set; }

    }
}
