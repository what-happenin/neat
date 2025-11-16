using System.ComponentModel;

namespace Model.Models.Testing.Enums
{
    #region 试卷相关枚举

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

    #endregion

    #region 试卷大题相关枚举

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

    #endregion

    #region 试卷题目相关枚举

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

    #region 组卷策略相关枚举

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
        /// 按知识点组卷
        /// </summary>
        [Description("按知识点组卷")]
        ByKnowledgePoint = 4,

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

    #region 评委相关枚举

    /// <summary>
    /// 评委角色类型
    /// </summary>
    public enum JudgeRole
    {
        /// <summary>
        /// 主评委
        /// </summary>
        [Description("主评委")]
        Chief = 1,

        /// <summary>
        /// 副评委
        /// </summary>
        [Description("副评委")]
        Deputy = 2,

        /// <summary>
        /// 普通评委
        /// </summary>
        [Description("普通评委")]
        Normal = 3,

        /// <summary>
        /// 助理评委
        /// </summary>
        [Description("助理评委")]
        Assistant = 4
    }

    /// <summary>
    /// 评委状态
    /// </summary>
    public enum JudgeStatus
    {
        /// <summary>
        /// 待确认
        /// </summary>
        [Description("待确认")]
        Pending = 1,

        /// <summary>
        /// 已确认
        /// </summary>
        [Description("已确认")]
        Confirmed = 2,

        /// <summary>
        /// 评卷中
        /// </summary>
        [Description("评卷中")]
        Judging = 3,

        /// <summary>
        /// 已完成
        /// </summary>
        [Description("已完成")]
        Completed = 4,

        /// <summary>
        /// 已拒绝
        /// </summary>
        [Description("已拒绝")]
        Rejected = 5,

        /// <summary>
        /// 已取消
        /// </summary>
        [Description("已取消")]
        Cancelled = 6
    }

    /// <summary>
    /// 评委权限类型
    /// </summary>
    public enum JudgePermission
    {
        /// <summary>
        /// 只能查看
        /// </summary>
        [Description("只能查看")]
        ViewOnly = 1,

        /// <summary>
        /// 可以评分
        /// </summary>
        [Description("可以评分")]
        CanScore = 2,

        /// <summary>
        /// 可以评论
        /// </summary>
        [Description("可以评论")]
        CanComment = 3,

        /// <summary>
        /// 可以修改答案
        /// </summary>
        [Description("可以修改答案")]
        CanModifyAnswer = 4,

        /// <summary>
        /// 完全权限
        /// </summary>
        [Description("完全权限")]
        FullAccess = 5
    }

    #endregion

    #region 答卷相关枚举

    /// <summary>
    /// 答卷状态
    /// </summary>
    public enum ExamPaperStatus
    {
        /// <summary>
        /// 未开始
        /// </summary>
        [Description("未开始")]
        NotStarted = 1,

        /// <summary>
        /// 答题中
        /// </summary>
        [Description("答题中")]
        InProgress = 2,

        /// <summary>
        /// 已暂停
        /// </summary>
        [Description("已暂停")]
        Paused = 3,

        /// <summary>
        /// 已提交
        /// </summary>
        [Description("已提交")]
        Submitted = 4,

        /// <summary>
        /// 评分中
        /// </summary>
        [Description("评分中")]
        Scoring = 5,

        /// <summary>
        /// 已完成
        /// </summary>
        [Description("已完成")]
        Completed = 6,

        /// <summary>
        /// 已作废
        /// </summary>
        [Description("已作废")]
        Cancelled = 7
    }

    /// <summary>
    /// 设备类型
    /// </summary>
    public enum DeviceType
    {
        /// <summary>
        /// 电脑
        /// </summary>
        [Description("电脑")]
        Computer = 1,

        /// <summary>
        /// 手机
        /// </summary>
        [Description("手机")]
        Mobile = 2,

        /// <summary>
        /// 平板
        /// </summary>
        [Description("平板")]
        Tablet = 3,

        /// <summary>
        /// 其他
        /// </summary>
        [Description("其他")]
        Other = 4
    }

    /// <summary>
    /// 答案类型
    /// </summary>
    public enum AnswerType
    {
        /// <summary>
        /// 文本答案
        /// </summary>
        [Description("文本答案")]
        Text = 1,

        /// <summary>
        /// 选择答案
        /// </summary>
        [Description("选择答案")]
        Choice = 2,

        /// <summary>
        /// 文件答案
        /// </summary>
        [Description("文件答案")]
        File = 3,

        /// <summary>
        /// 图片答案
        /// </summary>
        [Description("图片答案")]
        Image = 4,

        /// <summary>
        /// 音频答案
        /// </summary>
        [Description("音频答案")]
        Audio = 5,

        /// <summary>
        /// 视频答案
        /// </summary>
        [Description("视频答案")]
        Video = 6,

        /// <summary>
        /// 实操答案
        /// </summary>
        [Description("实操答案")]
        Operation = 7
    }

    /// <summary>
    /// 评分状态
    /// </summary>
    public enum ScoreStatus
    {
        /// <summary>
        /// 待评分
        /// </summary>
        [Description("待评分")]
        Pending = 1,

        /// <summary>
        /// 评分中
        /// </summary>
        [Description("评分中")]
        InProgress = 2,

        /// <summary>
        /// 已完成
        /// </summary>
        [Description("已完成")]
        Completed = 3,

        /// <summary>
        /// 需复评
        /// </summary>
        [Description("需复评")]
        NeedReview = 4,

        /// <summary>
        /// 已跳过
        /// </summary>
        [Description("已跳过")]
        Skipped = 5
    }

    /// <summary>
    /// 评分等级
    /// </summary>
    public enum ScoreLevel
    {
        /// <summary>
        /// 优秀
        /// </summary>
        [Description("优秀")]
        Excellent = 1,

        /// <summary>
        /// 良好
        /// </summary>
        [Description("良好")]
        Good = 2,

        /// <summary>
        /// 中等
        /// </summary>
        [Description("中等")]
        Average = 3,

        /// <summary>
        /// 及格
        /// </summary>
        [Description("及格")]
        Pass = 4,

        /// <summary>
        /// 不及格
        /// </summary>
        [Description("不及格")]
        Fail = 5
    }

    /// <summary>
    /// 同步状态
    /// </summary>
    public enum SyncStatus
    {
        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success = 1,

        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Failed = 2,

        /// <summary>
        /// 同步中
        /// </summary>
        [Description("同步中")]
        Syncing = 3,

        /// <summary>
        /// 待同步
        /// </summary>
        [Description("待同步")]
        Pending = 4
    }

    #endregion
}