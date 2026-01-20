using System.ComponentModel;

namespace Domain.Enums.Testing
{
    
    
    #region TestPaper Enums

    /// <summary>
    /// 试卷类型
    /// </summary>
    public enum TestPaperType
    {
        /// <summary>
        /// 固定题目（手动或自动选题）
        /// </summary>
        [Description("固定题目")]
        Fixed = 1,

        /// <summary>
        /// 随机题目（根据策略每个学员的题目都不同）
        /// </summary>
        [Description("随机题目")]
        Random = 2,

        /// <summary>
        /// 固定题目打乱显示
        /// </summary>
        [Description("固定题目打乱")]
        FixedShuffle = 3
    }

    /// <summary>
    /// 试卷难度级别
    /// </summary>
    public enum TestPaperDifficulty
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
        Hard = 3,

        /// <summary>
        /// 专家级
        /// </summary>
        [Description("专家级")]
        Expert = 4
    }

    /// <summary>
    /// 试卷适用范围
    /// </summary>
    public enum TestPaperScope
    {
        /// <summary>
        /// 公开试卷
        /// </summary>
        [Description("公开试卷")]
        Public = 1,

        /// <summary>
        /// 私有试卷
        /// </summary>
        [Description("私有试卷")]
        Private = 2,

        /// <summary>
        /// 班级试卷
        /// </summary>
        [Description("班级试卷")]
        Class = 3,

        /// <summary>
        /// 部门试卷
        /// </summary>
        [Description("部门试卷")]
        Department = 4
    }

    /// <summary>
    /// 试卷状态
    /// </summary>
    public enum TestPaperStatus
    {
        /// <summary>
        /// 草稿
        /// </summary>
        [Description("草稿")]
        Draft = 1,
        
        /// <summary>
        /// 已组卷
        /// </summary>
        [Description("已组卷")]
        Composed = 2,

        /// <summary>
        /// 已发布
        /// </summary>
        [Description("已发布")]
        Published = 3,

        /// <summary>
        /// 进行中
        /// </summary>
        [Description("进行中")]
        InProgress = 4,

        /// <summary>
        /// 已结束
        /// </summary>
        [Description("已结束")]
        Finished = 5,

        /// <summary>
        /// 已暂停
        /// </summary>
        [Description("已暂停")]
        Paused = 6,

        /// <summary>
        /// 已取消
        /// </summary>
        [Description("已取消")]
        Cancelled = 7
    }

    /// <summary>
    /// 试卷大题类型
    /// </summary>
    public enum TestPaperSectionType
    {
        /// <summary>
        /// 固定题目大题
        /// </summary>
        [Description("固定题目大题")]
        Fixed = 1,

        /// <summary>
        /// 随机题目大题
        /// </summary>
        [Description("随机题目大题")]
        Random = 2,

        /// <summary>
        /// 抽题大题
        /// </summary>
        [Description("抽题大题")]
        Draw = 3,

        /// <summary>
        /// 组合题大题
        /// </summary>
        [Description("组合题大题")]
        Composite = 4
    }

    /// <summary>
    /// 大题状态
    /// </summary>
    public enum TestPaperSectionStatus
    {
        /// <summary>
        /// 草稿
        /// </summary>
        [Description("草稿")]
        Draft = 1,

        /// <summary>
        /// 已配置
        /// </summary>
        [Description("已配置")]
        Configured = 2,

        /// <summary>
        /// 已启用
        /// </summary>
        [Description("已启用")]
        Active = 3,

        /// <summary>
        /// 已禁用
        /// </summary>
        [Description("已禁用")]
        Disabled = 4
    }

    /// <summary>
    /// 评分方式
    /// </summary>
    public enum ScoringMethod
    {
        /// <summary>
        /// 按题目评分
        /// </summary>
        [Description("按题目评分")]
        ByQuestion = 1,

        /// <summary>
        /// 按大题总分评分
        /// </summary>
        [Description("按大题总分评分")]
        BySection = 2,

        /// <summary>
        /// 自定义评分
        /// </summary>
        [Description("自定义评分")]
        Custom = 3
    }

    /// <summary>
    /// 试卷题目状态
    /// </summary>
    public enum TestPaperQuestionStatus
    {
        /// <summary>
        /// 正常
        /// </summary>
        [Description("正常")]
        Normal = 1,

        /// <summary>
        /// 已禁用
        /// </summary>
        [Description("已禁用")]
        Disabled = 2,

        /// <summary>
        /// 已删除
        /// </summary>
        [Description("已删除")]
        Deleted = 3
    }

    /// <summary>
    /// 组卷策略类型
    /// </summary>
    public enum StrategyType
    {
        /// <summary>
        /// 按题型组卷
        /// </summary>
        [Description("按题型组卷")]
        ByQuestionType = 1,

        /// <summary>
        /// 按难度组卷
        /// </summary>
        [Description("按难度组卷")]
        ByDifficulty = 2,

        /// <summary>
        /// 按分类组卷
        /// </summary>
        [Description("按分类组卷")]
        ByCategory = 3,

        /// <summary>
        /// 混合策略组卷
        /// </summary>
        [Description("混合策略组卷")]
        Mixed = 5
    }

    /// <summary>
    /// 抽题策略
    /// </summary>
    public enum DrawStrategy
    {
        /// <summary>
        /// 随机抽取
        /// </summary>
        [Description("随机抽取")]
        Random = 1,

        /// <summary>
        /// 按难度比例抽取
        /// </summary>
        [Description("按难度比例抽取")]
        ByDifficultyRatio = 2,

        /// <summary>
        /// 按分类比例抽取
        /// </summary>
        [Description("按分类比例抽取")]
        ByCategoryRatio = 3,

        /// <summary>
        /// 优先抽取高质量题目
        /// </summary>
        [Description("优先抽取高质量题目")]
        HighQuality = 4
    }

    #endregion

}
