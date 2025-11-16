using System.ComponentModel;

namespace Model.Models.Testing.Enums
{
    /// <summary>
    /// 测验类型
    /// </summary>
    public enum QuizType
    {
        /// <summary>
        /// 考试
        /// </summary>
        [Description("考试")]
        Exam = 1,

        /// <summary>
        /// 练习
        /// </summary>
        [Description("练习")]
        Practice = 2,

        /// <summary>
        /// 比赛
        /// </summary>
        [Description("比赛")]
        Competition = 3,

        /// <summary>
        /// 模拟考试
        /// </summary>
        [Description("模拟考试")]
        MockExam = 4
    }

    /// <summary>
    /// 测验状态
    /// </summary>
    public enum QuizStatus
    {
        /// <summary>
        /// 草稿
        /// </summary>
        [Description("草稿")]
        Draft = 1,

        /// <summary>
        /// 已发布
        /// </summary>
        [Description("已发布")]
        Published = 2,

        /// <summary>
        /// 进行中
        /// </summary>
        [Description("进行中")]
        InProgress = 3,

        /// <summary>
        /// 已结束
        /// </summary>
        [Description("已结束")]
        Finished = 4,

        /// <summary>
        /// 已暂停
        /// </summary>
        [Description("已暂停")]
        Paused = 5,

        /// <summary>
        /// 已取消
        /// </summary>
        [Description("已取消")]
        Cancelled = 6
    }
}
