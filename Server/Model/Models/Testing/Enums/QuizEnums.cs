using System.ComponentModel;

namespace Model.Models.Testing.Enums
{
    /// <summary>
    /// 测验类型（用途/形态）
    /// </summary>
    public enum QuizType
    {
        /// <summary>
        /// 考试
        /// </summary>
        [Description("考试")]
        Exam = 1,

        /// <summary>
        /// 练习（一般练习类，细分见 PracticeType）
        /// </summary>
        [Description("练习")]
        Practice = 2,

        /// <summary>
        /// 比赛/竞赛
        /// </summary>
        [Description("比赛")]
        Competition = 3,
    }

    /// <summary>
    /// 练习类型（仅当 QuizType=Practice 时有效）
    /// </summary>
    public enum PracticeType
    {
        /// <summary>
        /// 通用练习
        /// </summary>
        [Description("通用练习")]
        General = 1,

        /// <summary>
        /// 任务考试（按任务目标组织的练习/考试形式）
        /// </summary>
        [Description("任务考试")]
        TaskExam = 2,

        /// <summary>
        /// 强化训练（针对性巩固训练）
        /// </summary>
        [Description("强化训练")]
        Reinforcement = 3,

        /// <summary>
        /// 模拟考试练习（按考试规则进行的仿真练习）
        /// </summary>
        [Description("模拟考试练习")]
        MockExam = 4
    }

    /// <summary>
    /// 测验内容类型（题目构成）
    /// </summary>
    public enum QuizContentType
    {
        /// <summary>
        /// 理论测验（客观题：单选/多选/判断等）
        /// </summary>
        [Description("理论测验")]
        Theoretical = 1,

        /// <summary>
        /// 实操测验（仅含实操题）
        /// </summary>
        [Description("实操测验")]
        Practical = 2,

        /// <summary>
        /// 混合测验（实操+理论）
        /// </summary>
        [Description("混合测验")]
        Mixed = 3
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
