using Core.Constants;

namespace DataAccess.Seeders.System
{
    public partial class MenuSeeder
    {
        private static List<MenuNode> GetHomeMenus()
        {
            return new List<MenuNode>
            {
                new MenuNode(100, "首页", "home_root", "system:home:view", "/", "HomeFilled", "home/index.vue", "/", "Home", "show")
                {
                    SortOrder = 10, IsSystem = true
                }
            };
        }

        private static List<MenuNode> GetSystemMenus()
        {
            var root = new MenuNode(800, "系统管理", "sys_root", Permissions.System.Root, "", "Setting", "home/index.vue", "", "Setting", "show")
            {
                SortOrder = 80,
                IsSystem = true
            };

            var identity = new MenuNode(810, "身份管理", "sys_identity", Permissions.System.Identity.View, "", "User", "ParentView", "", "Identity", "show") { SortOrder = 10 };
            var managerList = new MenuNode(812, "账号管理", "sys_manager", Permissions.System.User.View, "/identity/user/list", "UserFilled", "identity/user/list.vue", "/identity/user/list", "Manager", "show,view,add,edit,delete") { SortOrder = 20 };
            managerList.AddChild(new MenuNode(8121, "账号编辑", "sys_manager_edit", Permissions.System.User.Edit, "/identity/user/edit/:id?", "UserFilled", "identity/user/edit.vue", "/identity/user/edit/:id?", "ManagerUser", "show") { IsHidden = true, SortOrder = 40 });
            identity.AddChild(managerList);

            var role = new MenuNode(813, "角色管理", "sys_role", Permissions.System.Role.View, "/identity/role/list", "Stamp", "identity/role/list.vue", "/identity/role/list", "ManagerRole", "show,view,add,edit,delete,auth") { SortOrder = 30 };
            role.AddChild(new MenuNode(815, "角色授权", "sys_role_auth", Permissions.System.Role.Auth, "/identity/role/authorize/:id", "Key", "identity/role/authorize.vue", "/identity/role/authorize/:id", "ManagerRole", "view,edit") { IsHidden = true, SortOrder = 10 });
            identity.AddChild(role);
            identity.AddChild(new MenuNode(811, "组织架构", "sys_org", Permissions.System.OrgManage.View, "/identity/org/list", "OfficeBuilding", "identity/org/index.vue", "/identity/org/list", "Org", "show,view,add,edit,delete") { SortOrder = 40 });
            identity.AddChild(new MenuNode(814, "后台菜单", "sys_menu_backend", Permissions.System.Menu.View, "/identity/menu/list", "Menu", "identity/menu/list.vue", "/identity/menu/list", "ManagerMenu", "show,view,add,edit,delete") { SortOrder = 50 });
            root.AddChild(identity);


            var features = new MenuNode(830, "接口集成", "feature_root", Permissions.System.Feature.View, "", "Connection", "ParentView", "", "Plugin", "show")
            {
                SortOrder = 30,
                IsSystem = true
            };
            var oauth = new MenuNode(832, "授权管理", "oauth", Permissions.System.OAuth.View, "/system/oauth/list", "Key", "system/oauth/list.vue", "/system/oauth/list", "OAuth", "show,view,add,edit,delete") { SortOrder = 40 };
            oauth.AddChild(new MenuNode(8321, "授权编辑", "oauth_edit", Permissions.System.OAuth.Edit, "/system/oauth/edit/:id?", "Key", "system/oauth/edit.vue", "/system/oauth/edit/:id?", "OAuth", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            features.AddChild(oauth);

            // Add OAuth Login Records
            features.AddChild(new MenuNode(834, "授权记录", "oauth_login", Permissions.System.OAuth.View, "/system/oauth/login", "Tickets", "system/oauth/login.vue", "/system/oauth/login", "OAuth", "show,view,delete") { SortOrder = 45 });

            root.AddChild(features);

            root.AddChild(new MenuNode(860, "任务中心", "jobs", Permissions.System.Jobs.View, "/system/jobs/list", "AlarmClock", "system/jobs/list.vue", "/system/jobs/list", "Job", "show,view,edit,add,delete") { SortOrder = 60 });
            root.AddChild(new MenuNode(861, "文件资产", "file_list", Permissions.System.FileAsset.View, "/system/file/list", "FolderOpened", "system/file/list.vue", "/system/file/list", "FileAsset", "show,view,delete") { SortOrder = 61 });
            root.AddChild(new MenuNode(862, "开放平台客户端", "openapi_client", Permissions.OpenApi.Client.View, "/system/openapi-client/list", "Grid", "system/openapi-client/list.vue", "/system/openapi-client/list", "OpenApiClient", "show,view,add,edit,delete") { SortOrder = 62 });
            var area = new MenuNode(863, "地区管理", "area", Permissions.System.Area.View, "/system/area/list", "Location", "system/area/list.vue", "/system/area/list", "Area", "show,view,add,edit,delete") { SortOrder = 63 };
            area.AddChild(new MenuNode(8631, "地区编辑", "area_edit", Permissions.System.Area.Edit, "/system/area/edit/:id?", "Location", "system/area/edit.vue", "/system/area/edit/:id?", "Area", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            root.AddChild(area);
            root.AddChild(new MenuNode(864, "请求日志", "sys_log", Permissions.System.Log.View, "/system/log/list", "Document", "system/log/list.vue", "/system/log/list", "ManagerLog", "show,view,delete") { SortOrder = 64 });
            root.AddChild(new MenuNode(865, "登录日志", "sys_login_log", Permissions.System.Log.View, "/system/login-log/list", "Tickets", "system/login-log/list.vue", "/system/login-log/list", "LoginLog", "show,view") { SortOrder = 65 });

            root.AddChild(new MenuNode(880, "系统设置", "sys_config", Permissions.System.Setting.View, "/system/config", "Tools", "system/config.vue", "/system/config", "Setting@SysConfig", "show,view,edit") { SortOrder = 70 });

            root.AddChild(new MenuNode(870, "开发者工具", "devtool", Permissions.System.DevTool.View, "", "Cpu", "ParentView", "", "DevTool", "show")
            {
                SortOrder = 80,
                IsSystem = true,
                Children = new List<MenuNode>
                {
                    new MenuNode(871, "组件库", "devtool_components", "system:devtool:components", "/devtool/components", "Collection", "devtool/components.vue", "/devtool/components", "DevTool", "show"),
                    new MenuNode(872, "接口文档", "devtool_swagger", "system:devtool:swagger", "/devtool/swagger", "Notebook", "devtool/swagger.vue", "/devtool/swagger", "DevTool", "show"),
                    new MenuNode(873, "任务调度", "devtool_hangfire", "system:devtool:hangfire", "/devtool/hangfire", "Timer", "devtool/hangfire.vue", "/devtool/hangfire", "DevTool", "show"),
                    new MenuNode(874, "代码生成", "devtool_codegen", Permissions.System.DevTool.CodeGen, "/devtool/codegen", "MagicStick", "devtool/codegen.vue", "/devtool/codegen", "DevTool", "show"),
                }
            });

            return new List<MenuNode> { root };
        }
    }
}

