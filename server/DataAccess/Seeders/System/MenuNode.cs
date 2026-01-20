using System.Collections.Generic;
using System.Text.RegularExpressions;
using Domain.Entities.Manager;

namespace DataAccess.Seeders.System
{
    public class MenuNode
    {
        public int Id { get; set; } // Explicit ID
        public string Title { get; set; }
        public string Code { get; set; }       // 对应 CategoryEntity.Code
        public string Permission { get; set; } // 对应 Permission
        public string LinkUrl { get; set; }
        public string Icon { get; set; }
        public string Component { get; set; }
        public string RouterPath { get; set; }
        public bool IsSystem { get; set; } = false;
        public bool IsHidden { get; set; } = false;
        public int SortId { get; set; } = 0;
        
        // Legacy support
        public string Controller { get; set; }
        public string Resource { get; set; }
        
        public List<MenuNode> Children { get; set; } = new();

        public MenuNode(int id, string title, string code, string permission, string linkUrl = "", string icon = "", string component = "", string routerPath = "", string controller = "", string resource = "")
        {
            Id = id;
            Title = title;
            Code = code;
            
            // Validate Permission format (must not contain dots, only lowercase letters, numbers, colons, underscores)
            if (!string.IsNullOrEmpty(permission) && !Regex.IsMatch(permission, "^[a-z0-9_:]+$"))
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
        public List<ManagerMenus> ToEntities(int? parentId = null, string parentPath = "/")
        {
            var result = new List<ManagerMenus>();
            
            // 当前节点实体
            var menu = new ManagerMenus
            {
                Id = Id,
                ParentId = parentId ?? 0, // Legacy int ParentId
                Code = Code,
                Name = Title, // Title maps to base.Name
                Permission = Permission,
                LinkUrl = LinkUrl,
                Icon = Icon,
                Component = Component,
                RouterPath = RouterPath,
                IsSystem = IsSystem,
                IsHidden = IsHidden,
                SortOrder = SortId,
                IsActive = true,
                Level = parentId == null ? 1 : parentPath.Split('/', StringSplitOptions.RemoveEmptyEntries).Length + 1,
                Path = $"{parentPath}{Id}/",
                
                // Legacy
                Controller = Controller,
                // Resource = Resource // Moved logic below to handle cleanup
            };

            // Parse ChannelId from Resource (e.g., "Article@1")
            if (!string.IsNullOrEmpty(Resource))
            {
                if (Resource.Contains("@"))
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
            ((Domain.Abstractions.Entities.CategoryEntity<int>)menu).ParentId = parentId;

            result.Add(menu);

            // 递归处理子节点
            foreach (var child in Children)
            {
                result.AddRange(child.ToEntities(Id, menu.Path));
            }
            
            return result;
        }
    }
}
