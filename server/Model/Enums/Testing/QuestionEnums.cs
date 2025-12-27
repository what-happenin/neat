using System.ComponentModel;
using Common.Attributes;

namespace Model.Enums.Testing
{
    #region Question Enums

    /// <summary>
    /// 题目难度枚举
    /// </summary>
    public enum QuestionDifficulty
    {
        /// <summary>
        /// 简单
        /// </summary>
        [Description("简单")]
        [EnumMeta(TagType = "success")]
        Easy = 1,

        /// <summary>
        /// 中等
        /// </summary>
        [Description("中等")]
        [EnumMeta(TagType = "warning")]
        Medium = 2,

        /// <summary>
        /// 困难
        /// </summary>
        [Description("困难")]
        [EnumMeta(TagType = "danger")]
        Hard = 3
    }

    /// <summary>
    /// 题目类型枚举
    /// </summary>
    public enum QuestionType
    {
        /// <summary>
        /// 判断题
        /// </summary>
        [Description("判断题")]
        [EnumMeta(TagType = "info")]
        TrueFalse = 1,

        /// <summary>
        /// 单选题
        /// </summary>
        [Description("单选题")]
        [EnumMeta(TagType = "success")]
        SingleChoice = 2,

        /// <summary>
        /// 多选题
        /// </summary>
        [Description("多选题")]
        [EnumMeta(TagType = "warning")]
        MultipleChoice = 3,

        /// <summary>
        /// 填空题
        /// </summary>
        [Description("填空题")]
        [EnumMeta(TagType = "warning")]
        FillInBlank = 4,

        /// <summary>
        /// 计算题
        /// </summary>
        [Description("计算题")]
        [EnumMeta(TagType = "danger")]
        Calculation = 5,

        /// <summary>
        /// 问答题
        /// </summary>
        [Description("问答题")]
        [EnumMeta(TagType = "primary")]
        Essay = 6,

        /// <summary>
        /// B型题
        /// </summary>
        [Description("B型题")]
        [EnumMeta(TagType = "info")]
        TypeB = 7,

        /// <summary>
        /// 实操题
        /// </summary>
        [Description("实操题")]
        [EnumMeta(TagType = "danger")]
        Practical = 8
    }

    /// <summary>
    /// 题目来源类型
    /// </summary>
    public enum QuestionSourceType
    {
        /// <summary>
        /// 题库题目
        /// </summary>
        [Description("题库题目")]
        QuestionBank = 1,

        /// <summary>
        /// 手动添加
        /// </summary>
        [Description("手动添加")]
        Manual = 2,

        /// <summary>
        /// 随机抽取
        /// </summary>
        [Description("随机抽取")]
        Random = 3,

        /// <summary>
        /// 导入题目
        /// </summary>
        [Description("导入题目")]
        Import = 4
    }

    /// <summary>
    /// 题目显示方式
    /// </summary>
    public enum QuestionDisplayMode
    {
        /// <summary>
        /// 正常显示
        /// </summary>
        [Description("正常显示")]
        Normal = 1,

        /// <summary>
        /// 隐藏题目内容
        /// </summary>
        [Description("隐藏题目内容")]
        HideContent = 2,

        /// <summary>
        /// 隐藏选项
        /// </summary>
        [Description("隐藏选项")]
        HideOptions = 3,

        /// <summary>
        /// 隐藏答案
        /// </summary>
        [Description("隐藏答案")]
        HideAnswer = 4
    }

    #endregion

}
