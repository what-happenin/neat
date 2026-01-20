using System.ComponentModel;

namespace Domain.Enums.Testing
{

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

}
