using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Entities;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.System
{
    /// <summary>
    /// 代码生成配置（每实体一条，保存用户在代码生成器中对某实体的生成设置）
    /// </summary>
    /// <remarks>
    /// 1. 以实体名为唯一键（EntityName 唯一索引），再次保存=覆盖更新（upsert）。
    /// 2. 字段自定义（FieldOverrides）以 JSON 存储，仅作为前端会话级自定义的持久化快照；
    ///    UniqueFields 为唯一字段名列表（JSON 数组字符串）。
    /// 3. 生成计数与最近生成时间在每次执行生成后由服务层刷新，列表可直接展示。
    /// 表名与唯一索引在 DataAccess/Configurations/SystemModuleConfiguration.cs 或独立配置类中注册。
    /// </remarks>
    [Comment("代码生成配置")]
    public class CodeGenConfig : AuditableEntity<int>
    {
        /// <summary>
        /// 实体名（唯一键，如 Announcement）
        /// </summary>
        [Display(Name = "实体名")]
        [Comment("实体名（唯一键）")]
        [Required]
        [MaxLength(120)]
        public string EntityName { get; set; } = string.Empty;

        /// <summary>
        /// 模块名（如 Notification / System，决定命名空间与生成目录）
        /// </summary>
        [Display(Name = "模块")]
        [Comment("模块名")]
        [MaxLength(128)]
        public string? ModuleName { get; set; }

        /// <summary>
        /// 功能名（如 Announcement，决定生成文件前缀与路由）
        /// </summary>
        [Display(Name = "功能")]
        [Comment("功能名")]
        [MaxLength(128)]
        public string? FeatureName { get; set; }

        /// <summary>
        /// 中文名称（写入实体显示名与页面标题）
        /// </summary>
        [Display(Name = "中文名称")]
        [Comment("中文名称")]
        [MaxLength(128)]
        public string? ChineseName { get; set; }

        /// <summary>
        /// 是否生成 Service（接口 + 实现）
        /// </summary>
        [Display(Name = "生成Service")]
        [Comment("是否生成Service")]
        public bool GenerateService { get; set; } = true;

        /// <summary>
        /// 是否生成 Controller
        /// </summary>
        [Display(Name = "生成Controller")]
        [Comment("是否生成Controller")]
        public bool GenerateController { get; set; } = true;

        /// <summary>
        /// 是否生成 Vue Api
        /// </summary>
        [Display(Name = "生成VueApi")]
        [Comment("是否生成VueApi")]
        public bool GenerateVueApi { get; set; } = true;

        /// <summary>
        /// 是否生成 Vue Pages（列表 + 编辑页）
        /// </summary>
        [Display(Name = "生成VuePages")]
        [Comment("是否生成VuePages")]
        public bool GenerateVuePages { get; set; } = true;

        /// <summary>
        /// 唯一字段（C# 属性名列表，JSON 数组字符串）
        /// </summary>
        [Display(Name = "唯一字段")]
        [Comment("唯一字段（JSON 数组）")]
        public string? UniqueFields { get; set; }

        /// <summary>
        /// 字段级自定义快照（JSON 字符串，仅存储与回显）
        /// </summary>
        [Display(Name = "字段自定义")]
        [Comment("字段级自定义（JSON）")]
        public string? FieldOverrides { get; set; }

        /// <summary>
        /// 累计生成次数
        /// </summary>
        [Display(Name = "生成次数")]
        [Comment("累计生成次数")]
        public int GenerateCount { get; set; } = 0;

        /// <summary>
        /// 最近生成时间
        /// </summary>
        [Display(Name = "最近生成时间")]
        [Comment("最近生成时间")]
        public DateTime? LastGeneratedAt { get; set; }
    }
}