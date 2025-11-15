using System.ComponentModel.DataAnnotations;

namespace Model.Models.Learning.Enums
{
    /// <summary>
    /// 课程类型
    /// </summary>
    public enum CourseType
    {
        [Display(Name = "公开课程")]
        Public = 1,
        [Display(Name = "私有课程")]
        Private = 2,
        [Display(Name = "混合课程")]
        Hybrid = 3
    }

    /// <summary>
    /// 课程状态
    /// </summary>
    public enum CourseStatus
    {
        [Display(Name = "草稿")]
        Draft = 0,
        [Display(Name = "已发布")]
        Published = 1,
        [Display(Name = "已归档")]
        Archived = 2,
        [Display(Name = "暂停")]
        Suspended = 3
    }

    /// <summary>
    /// 课程难度级别
    /// </summary>
    public enum CourseLevel
    {
        [Display(Name = "初级")]
        Beginner = 1,
        [Display(Name = "中级")]
        Intermediate = 2,
        [Display(Name = "高级")]
        Advanced = 3,
        [Display(Name = "专家级")]
        Expert = 4
    }


    /// <summary>
    /// 章节内容类型
    /// </summary>
    public enum ContentType
    {
        [Display(Name = "任务")]
        Task = 1,
        [Display(Name = "作业")]
        Assignment = 2,
        [Display(Name = "知识库")]
        Knowledge = 3,
        [Display(Name = "资源")]
        Resource = 4
    }

    /// <summary>
    /// 任务类型
    /// </summary>
    public enum TaskType
    {
        [Display(Name = "阅读")]
        Reading = 1,
        [Display(Name = "视频")]
        Video = 2,
        [Display(Name = "互动")]
        Interactive = 3,
        [Display(Name = "练习")]
        Practice = 4,
        [Display(Name = "测验")]
        Quiz = 5
    }

    /// <summary>
    /// 作业类型
    /// </summary>
    public enum AssignmentType
    {
        [Display(Name = "个人作业")]
        Individual = 1,
        [Display(Name = "小组作业")]
        Group = 2,
        [Display(Name = "项目作业")]
        Project = 3,
        [Display(Name = "演示作业")]
        Presentation = 4
    }

    /// <summary>
    /// 资源类型
    /// </summary>
    public enum ResourceType
    {
        [Display(Name = "文档")]
        Document = 1,
        [Display(Name = "视频")]
        Video = 2,
        [Display(Name = "音频")]
        Audio = 3,
        [Display(Name = "图片")]
        Image = 4,
        [Display(Name = "链接")]
        Link = 5
    }

    /// <summary>
    /// 学习进度状态
    /// </summary>
    public enum ProgressStatus
    {
        [Display(Name = "未开始")]
        NotStarted = 0,
        [Display(Name = "进行中")]
        InProgress = 1,
        [Display(Name = "已完成")]
        Completed = 2,
        [Display(Name = "暂停")]
        Paused = 3,
        [Display(Name = "跳过")]
        Skipped = 4
    }

    /// <summary>
    /// 完成状态
    /// </summary>
    public enum CompletionStatus
    {
        [Display(Name = "待完成")]
        Pending = 0,
        [Display(Name = "已提交")]
        Submitted = 1,
        [Display(Name = "已评分")]
        Graded = 2,
        [Display(Name = "通过")]
        Passed = 3,
        [Display(Name = "未通过")]
        Failed = 4
    }

    /// <summary>
    /// 难度级别
    /// </summary>
    public enum DifficultyLevel
    {
        [Display(Name = "很简单")]
        VeryEasy = 1,
        [Display(Name = "简单")]
        Easy = 2,
        [Display(Name = "中等")]
        Medium = 3,
        [Display(Name = "困难")]
        Hard = 4,
        [Display(Name = "很困难")]
        VeryHard = 5
    }
}