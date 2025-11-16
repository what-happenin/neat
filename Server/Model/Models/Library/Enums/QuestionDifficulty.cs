using System.ComponentModel;

namespace Model.Models.QuestionLibrary.Enums
{
    /// <summary>
    /// 题目难度枚举
    /// </summary>
    public enum QuestionDifficulty
    {
        /// <summary>
        /// 简单
        /// </summary>
        [Description("简单")]
        Easy = 1,

        /// <summary>
        /// 中等
        /// </summary>
        [Description("中等")]
        Medium = 2,

        /// <summary>
        /// 困难
        /// </summary>
        [Description("困难")]
        Hard = 3
    }
}
