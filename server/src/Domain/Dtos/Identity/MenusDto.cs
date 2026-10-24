using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Identity
{
    /// <summary>
    /// 管理菜单(显示)
    /// </summary>
    public class MenusDto : MenusEditDto
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        public int Id { get; set; }

        /// <summary>
        /// 子菜单列表
        /// </summary>
        public List<MenusDto> Children { get; set; } = new List<MenusDto>();
    }

    /// <summary>
    /// 导航菜单(编辑)
    /// </summary>
    public class MenusEditDto
    {
        /// <summary>
        /// 父导航ID
        /// </summary>
        [Display(Name = "父导航")]
        public int? ParentId { get; set; } = 0;

        /// <summary>
        /// 所属频道ID
        /// </summary>
        [Display(Name = "所属频道")]
        public int? ChannelId { get; set; } = 0;

        /// <summary>
        /// 导航标识 (代码)
        /// </summary>
        [Display(Name = "导航标识")]
        [StringLength(50, ErrorMessage = "{0}不可超出{1}字符")]
        public string? Code { get; set; }

        /// <summary>
        /// 标题 (名称)
        /// </summary>
        [Display(Name = "标题")]
        [Required(ErrorMessage = "{0}不可为空")]
        [StringLength(100, ErrorMessage = "{0}不可超出{1}字符")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 多语言 Key（可选）：前端开启多语言时用 i18n 解析显示名，无 Key 回退 Name 中文名
        /// </summary>
        [Display(Name = "多语言Key")]
        [StringLength(100, ErrorMessage = "{0}不可超出{1}字符")]
        public string? NameKey { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        [Display(Name = "副标题")]
        [StringLength(128, ErrorMessage = "{0}不可超出{1}字符")]
        public string? SubTitle { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        [Display(Name = "图标")]
        [StringLength(100, ErrorMessage = "{0}不可超出{1}字符")]
        public string? Icon { get; set; }

        /// <summary>
        /// 权限标识
        /// </summary>
        [Display(Name = "权限标识")]
        [StringLength(100, ErrorMessage = "{0}不可超出{1}字符")]
        [RegularExpression(@"^[a-z0-9_:]+$", ErrorMessage = "权限标识只能包含小写字母、数字、下划线和冒号")]
        public string? Permission { get; set; }

        /// <summary>
        /// 可选动作清单（逗号分隔的动作标识，如 "view,add,edit,delete"）。
        /// 每个动作标识须为小写字母开头的单词；缺省时由后端回退默认集（CRUD + auth）。
        /// </summary>
        [Display(Name = "可选动作")]
        [StringLength(200, ErrorMessage = "{0}不可超出{1}字符")]
        [RegularExpression(@"^([a-z][a-z0-9_]*)(,[a-z][a-z0-9_]*)*$", ErrorMessage = "动作清单必须是逗号分隔的小写动作标识")]
        public string? Resource { get; set; }

        /// <summary>
        /// 路由路径
        /// </summary>
        [Display(Name = "路由路径")]
        [StringLength(256)]
        public string? RouterPath { get; set; }

        /// <summary>
        /// 组件路径
        /// </summary>
        [Display(Name = "组件路径")]
        [StringLength(256)]
        public string? Component { get; set; }

        /// <summary>
        /// 重定向
        /// </summary>
        [Display(Name = "重定向")]
        [StringLength(256)]
        public string? Redirect { get; set; }

        /// <summary>
        /// 是否缓存
        /// </summary>
        [Display(Name = "是否缓存")]
        public bool IsKeepAlive { get; set; } = true;

        /// <summary>
        /// 是否固定
        /// </summary>
        [Display(Name = "是否固定")]
        public bool IsAffix { get; set; } = false;

        /// <summary>
        /// 徽标
        /// </summary>
        [Display(Name = "徽标")]
        [StringLength(20)]
        public string? Badge { get; set; }

        /// <summary>
        /// 是否隐藏
        /// </summary>
        [Display(Name = "是否隐藏")]
        public bool IsHidden { get; set; } = false;

        /// <summary>
        /// 链接地址
        /// </summary>
        [Display(Name = "链接地址")]
        [StringLength(512, ErrorMessage = "{0}不可超出{1}字符")]
        public string? LinkUrl { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 系统默认
        /// </summary>
        [Display(Name = "系统默认")]
        public bool IsSystem { get; set; } = false;

        /// <summary>
        /// 描述
        /// </summary>
        [Display(Name = "描述")]
        [StringLength(500, ErrorMessage = "{0}不可超出{1}字符")]
        public string? Description { get; set; }
    }

    /// <summary>
    /// 导航菜单(前台)
    /// </summary>
    public class MenusClientDto
    {
        public int Id { get; set; }
        public int ParentId { get; set; }
        public int ChannelId { get; set; }

        /// <summary>
        /// 标识 (代码)
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// 名称 (显示名称)
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 多语言 Key（可选）：前端按 key 翻译，无 key 回退 Name 中文名
        /// </summary>
        public string? NameKey { get; set; }

        public string? Component { get; set; }
        public string? Icon { get; set; }
        public string? RouterPath { get; set; }
        public string? Redirect { get; set; }

        /// <summary>
        /// 权限标识（与 Menus.Permission 同源，用于前端 route.meta.permission）
        /// </summary>
        public string? Permission { get; set; }

        /// <summary>
        /// 链接地址 (LinkUrl mapped to Href)
        /// </summary>
        public string? Href { get; set; }

        public bool IsKeepAlive { get; set; }
        public bool IsAffix { get; set; }
        public bool IsHidden { get; set; }

        public List<MenusClientDto> Children { get; set; } = new List<MenusClientDto>();
    }

    /// <summary>
    /// 导航菜单(角色)
    /// </summary>
    public class MenuRolesDto
    {
        public int Id { get; set; }
        public int ParentId { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        /// <summary>
        /// 权限标识
        /// </summary>
        public string? Permission { get; set; }
        public List<MenuResourcesDto> Resource { get; set; } = new List<MenuResourcesDto>();
        public List<MenuRolesDto> Children { get; set; } = new List<MenuRolesDto>();
    }

    /// <summary>
    /// 菜单权限资源
    /// </summary>
    public class MenuResourcesDto
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string? Title { get; set; }

        /// <summary>
        /// 权限标识 (完整权限字符串)
        /// </summary>
        public string? Permission { get; set; }

        /// <summary>
        /// 是否选中
        /// </summary>
        public bool IsSelected { get; set; }
    }
}
