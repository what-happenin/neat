using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Domain.Abstractions.Entities;

namespace Domain.Entities.Identity
{
    /// <summary>
    /// 导航菜单
    /// </summary>
    [Comment("导航菜单")]
    [Index(nameof(ChannelId))]
    [Index(nameof(Name))]
    [Index(nameof(Code))]
    [Index(nameof(IsActive))]
    public class Menus : CategoryEntity<int>
    {
        // Inherited: Id, ParentId, Name (Display), Code (Identifier), Path, Level, SortOrder, IsActive, Icon, Cover, Description

        /// <summary>
        /// 所属频道ID
        /// </summary>
        [Display(Name = "所属频道")]
        [Comment("所属频道ID")]
        public int ChannelId { get; set; } = 0;

        /// <summary>
        /// 副标题
        /// </summary>
        [Display(Name = "副标题")]
        [Comment("副标题")]
        [StringLength(128)]
        public string? SubTitle { get; set; }

        /// <summary>
        /// 链接地址
        /// </summary>
        [Display(Name = "链接地址")]
        [Comment("链接地址")]
        [StringLength(512)]
        public string? LinkUrl { get; set; }

        /// <summary>
        /// 系统默认
        /// </summary>
        [Display(Name = "系统默认")]
        [Comment("系统默认")]
        public bool IsSystem { get; set; } = false;

        /// <summary>
        /// 权限标识
        /// </summary>
        [Display(Name = "权限标识")]
        [Comment("权限标识")]
        [StringLength(100)]
        public string? Permission { get; set; }

        /// <summary>
        /// 菜单多语言 Key（可选）：前端开启多语言时用 i18n 解析显示名，无 Key 时回退 Name 中文名
        /// </summary>
        [Display(Name = "多语言Key")]
        [Comment("菜单多语言Key")]
        [StringLength(100)]
        public string? NameKey { get; set; }

        #region Dynamic Routing Fields
        /// <summary>
        /// 路由路径 (如 /system/user)
        /// </summary>
        [Display(Name = "路由路径")]
        [Comment("路由路径")]
        [StringLength(256)]
        public string? RouterPath { get; set; }

        /// <summary>
        /// 组件路径 (如 view/system/user/index.vue)
        /// </summary>
        [Display(Name = "组件路径")]
        [Comment("组件路径")]
        [StringLength(256)]
        public string? Component { get; set; }

        /// <summary>
        /// 重定向路径
        /// </summary>
        [Display(Name = "重定向")]
        [Comment("重定向路径")]
        [StringLength(256)]
        public string? Redirect { get; set; }

        /// <summary>
        /// 路由名称 (Vue Route Name)
        /// </summary>
        [NotMapped]
        public string? RouteName
        {
            get => Code; // Code stores the unique route name (e.g. SystemUser)
            set => Code = value;
        }

        /// <summary>
        /// 是否缓存
        /// </summary>
        [Display(Name = "是否缓存")]
        [Comment("是否缓存")]
        public bool IsKeepAlive { get; set; } = true;

        /// <summary>
        /// 是否固定(TagsView)
        /// </summary>
        [Display(Name = "是否固定")]
        [Comment("是否固定")]
        public bool IsAffix { get; set; } = false;

        /// <summary>
        /// 徽标 (如 New, Hot)
        /// </summary>
        [Display(Name = "徽标")]
        [Comment("徽标")]
        [StringLength(20)]
        public string? Badge { get; set; }

        /// <summary>
        /// 是否隐藏 (路由存在但菜单不显示)
        /// </summary>
        [Display(Name = "是否隐藏")]
        [Comment("是否隐藏")]
        public bool IsHidden { get; set; } = false;
        #endregion

        // 遗留权限资源模型字段：新授权统一走 Permission，Resource 承载"动作清单"（授权动作来源）
        [Display(Name = "资源")]
        [Comment("资源(权限操作列表)")]
        [StringLength(128)]
        public string? Resource { get; set; }

    }
}
