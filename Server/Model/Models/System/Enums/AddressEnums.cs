using System.ComponentModel;

namespace Model.Models.System.Enums
{
    /// <summary>
    /// 平台地址类型枚举
    /// </summary>
    public enum AddressEnums
    {
        /// <summary>
        /// 根域名
        /// </summary>
        [Description("根域名")]
        RootDomain = 1,

        /// <summary>
        /// 实训平台跳转地址
        /// </summary>
        [Description("实训平台跳转地址")]
        PlatformRedirect = 2,

        /// <summary>
        /// 实训任务跳转地址
        /// </summary>
        [Description("实训任务跳转地址")]
        TaskRedirect = 3,

        /// <summary>
        /// 实训自动评分预设地址
        /// </summary>
        [Description("实训自动评分预设地址")]
        AutoGrading = 4,

        /// <summary>
        /// 实训人工评分预设地址
        /// </summary>
        [Description("实训人工评分预设地址")]
        ManualGrading = 5,

        /// <summary>
        /// 关联账号删除接口地址
        /// </summary>
        [Description("关联账号删除接口地址")]
        AccountDeletion = 6
    }
}
