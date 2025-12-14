using System.ComponentModel;

namespace Model.Models.Testing.Enums
{
    /// <summary>
    /// 题目类型枚举
    /// </summary>
    public enum QuestionType
    {
        /// <summary>
        /// 判断题
        /// </summary>
        [Description("判断题")]
        TrueFalse = 1,

        /// <summary>
        /// 单选题
        /// </summary>
        [Description("单选题")]
        SingleChoice = 2,

        /// <summary>
        /// 多选题
        /// </summary>
        [Description("多选题")]
        MultipleChoice = 3,

        /// <summary>
        /// 填空题
        /// </summary>
        [Description("填空题")]
        FillInBlank = 4,

        /// <summary>
        /// 计算题
        /// </summary>
        [Description("计算题")]
        Calculation = 5,

        /// <summary>
        /// 问答题
        /// </summary>
        [Description("问答题")]
        Essay = 6,

        /// <summary>
        /// B型题
        /// </summary>
        [Description("B型题")]
        TypeB = 7,
        /// <summary>
        /// 实操题
        /// </summary>
        [Description("实操题")]
        Practical = 8
    }
}
