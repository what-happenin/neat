using System.ComponentModel;

namespace Domain.Entities.Member.Enums
{
    /// <summary>
    /// 学校类型枚举
    /// </summary>
    public enum SchoolType : byte
    {
        
        /// <summary>
        /// 大学本科
        /// </summary>
        [Description("大学本科")]
        University = 4,

        /// <summary>
        /// 职业学校
        /// </summary>
        [Description("职业学校")]
        VocationalSchool = 5,

        /// <summary>
        /// 培训机构
        /// </summary>
        [Description("培训机构")]
        TrainingInstitution = 6
    }

    /// <summary>
    /// 学校状态枚举
    /// </summary>
    public enum SchoolStatus : byte
    {
        /// <summary>
        /// 正常
        /// </summary>
        [Description("正常")]
        Active = 0,

        /// <summary>
        /// 停用
        /// </summary>
        [Description("停用")]
        Inactive = 1,

        /// <summary>
        /// 已过期
        /// </summary>
        [Description("已过期")]
        Expired = 2,

        /// <summary>
        /// 审核中
        /// </summary>
        [Description("审核中")]
        Pending = 3
    }

    /// <summary>
    /// 学校版本枚举
    /// </summary>
    public enum SchoolEdition : byte
    {
        /// <summary>
        /// 免费版
        /// </summary>
        [Description("免费版")]
        Free = 1,

        /// <summary>
        /// 收费版
        /// </summary>
        [Description("收费版")]
        Paid = 2,

        /// <summary>
        /// 特殊版（带直播）
        /// </summary>
        [Description("特殊付费版")]
        Special = 3,

        /// <summary>
        /// 全功能版
        /// </summary>
        [Description("全功能版")]
        Enterprise = 4
    }

    /// <summary>
    /// 学校语言版本枚举
    /// </summary>
    public enum SchoolLanguage : byte
    {
        /// <summary>
        /// 中文版
        /// </summary>
        [Description("中文版")]
        Chinese = 1,

        /// <summary>
        /// 中英文版
        /// </summary>
        [Description("中英文版")]
        ChineseEnglish = 2
    }

    /// <summary>
    /// 课程导航模板枚举
    /// </summary>
    public enum CourseNavTemplate : byte
    {
        /// <summary>
        /// 未配置
        /// </summary>
        [Description("未配置")]
        NotConfigured = 0,

        /// <summary>
        /// 仅展示有权限课程
        /// </summary>
        [Description("仅展示有权限课程")]
        AuthorizedOnly = 1,

        /// <summary>
        /// 展示所有课程（未分配提示您无权访问）
        /// </summary>
        [Description("展示所有课程")]
        ShowAll = 2
    }
}
