using System.ComponentModel;

namespace Model.Models.Manager.Enums
{
    /// <summary>
    /// 班级状态枚举
    /// </summary>
    public enum ClassStatus : byte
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
        /// 归档
        /// </summary>
        [Description("归档")]
        Archived = 3
    }

    /// <summary>
    /// 班级类型枚举
    /// </summary>
    public enum ClassType : byte
    {
        /// <summary>
        /// 普通班级
        /// </summary>
        [Description("普通班级")]
        Regular = 1,

        /// <summary>
        /// 实验班
        /// </summary>
        [Description("实验班")]
        Experimental = 2,

        /// <summary>
        /// 重点班
        /// </summary>
        [Description("重点班")]
        Key = 3,

        /// <summary>
        /// 培训班
        /// </summary>
        [Description("培训班")]
        Training = 4
    }
}
