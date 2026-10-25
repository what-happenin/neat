using System.Text.RegularExpressions;
using Core.Constants;

namespace DataAccess.Seeders.System
{
    public partial class MenuNode
    {
        public int Id { get; set; } // Explicit ID
        public string Title { get; set; }
        public string Code { get; set; }       // 对应 CategoryEntity.Code
        public string Permission { get; set; } // 对应 Permission
        public string LinkUrl { get; set; }
        public string Icon { get; set; }
        public string Component { get; set; }
        public string RouterPath { get; set; }
        public bool IsSystem { get; set; }
        public bool IsHidden { get; set; }
        public int SortOrder { get; set; }

        /// <summary>
        /// 菜单多语言 Key（可选）：按 i18n 解析显示名；为空时前端回退 Title（中文名）。
        /// 种子内约定：<c>menu.{code}</c>（如 menu.sys_root），词条放前端 locales/*/modules/menu.ts。
        /// </summary>
        public string? NameKey { get; set; }

        // M3：Controller 已随 Menus.Controller 删除而不再落库（保留构造签名仅为避免改动既有调用点，值被忽略）
        public string Controller { get; set; }
        public string Resource { get; set; }

        public List<MenuNode> Children { get; set; } = new();

        public MenuNode(int id, string title, string code, string permission, string linkUrl = "", string icon = "", string component = "", string routerPath = "", string controller = "", string resource = "")
        {
            Id = id;
            Title = title;
            Code = code;
            // 默认赋予菜单多语言 Key（menu.{code}），词条在 zh-CN/en-US locales/*/modules/menu.ts；
            // 开启多语言后按 key 翻译，词条缺失时 i18n fallback 自动回退中文，不出现裸 key。
            NameKey ??= MenuLocalizationConsts.NameKeyPrefix + code;

            // Validate Permission format (must not contain dots, only lowercase letters, numbers, colons, underscores)
            if (!string.IsNullOrEmpty(permission) && !MyRegex().IsMatch(permission))
            {
                // Fallback or throw? For debugging, we throw.
                // But wait, the user wants to FIX it. If I throw, the seeder crashes.
                // Better to throw so we know which one is bad.
                throw new Exception($"Invalid permission format: '{permission}'. Must be lowercase, numbers, colons or underscores.");
            }

            Permission = permission;
            LinkUrl = linkUrl;
            Icon = icon;
            Component = component;
            RouterPath = routerPath;
            Controller = controller;
            Resource = resource;
        }

        public MenuNode AddChild(MenuNode child)
        {
            Children.Add(child);
            return this;
        }

        /// <summary>
        /// 递归转换为实体列表
        /// </summary>
        public List<Menus> ToEntities(int? parentId = null, string parentPath = "/")
        {
            var result = new List<Menus>();

            // 当前节点实体
            var menu = new Menus
            {
                Id = Id,
                ParentId = parentId ?? 0,
                Code = Code,
                Name = Title,
                NameKey = NameKey,
                Permission = Permission,
                LinkUrl = LinkUrl,
                Icon = Icon,
                Component = Component,
                RouterPath = RouterPath,
                IsSystem = IsSystem,
                IsHidden = IsHidden,
                SortOrder = SortOrder,
                IsActive = true,
                Level = parentId == null ? 1 : parentPath.Split('/', StringSplitOptions.RemoveEmptyEntries).Length + 1,
                Path = $"{parentPath}{Id}/",
                // Resource 由下方逻辑统一处理（含 ChannelId 解析）
            };

            // Parse ChannelId from Resource (e.g., "Article@1")
            if (!string.IsNullOrEmpty(Resource))
            {
                if (Resource.Contains('@'))
                {
                    var parts = Resource.Split('@');
                    if (parts.Length > 1 && int.TryParse(parts[1], out int channelId))
                    {
                        menu.ChannelId = channelId;
                    }
                    // Resource containing '@' is for ChannelId binding.
                    // We extract the base resource name (e.g. "article") for permission generation.
                    menu.Resource = parts[0];
                }
                else
                {
                    // Valid permission resource list (e.g. "show,view,delete")
                    menu.Resource = Resource;
                }
            }

            // Set base.ParentId explicitly for CategoryEntity
            menu.ParentId = parentId;

            result.Add(menu);

            // 递归处理子节点
            foreach (var child in Children)
            {
                result.AddRange(child.ToEntities(Id, menu.Path));
            }

            return result;
        }

        [GeneratedRegex("^[a-z0-9_:]+$")]
        private static partial Regex MyRegex();
    }
}
