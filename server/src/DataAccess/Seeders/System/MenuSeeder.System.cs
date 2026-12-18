using Core.Constants;

namespace DataAccess.Seeders.System
{
    public partial class MenuSeeder
    {
        private static List<MenuNode> GetHomeMenus()
        {
            return new List<MenuNode>
            {
                new MenuNode(100, "首页", "home_root", "system:home:view", "/", "HomeFilled", "home/dashboard.vue", "/", "Home", "show")
                {
                    SortOrder = 1000, IsSystem = true
                }
            };
        }

        /// <summary>
        /// AI 能力菜单（父级「AI 助手」+ 两个子菜单：AI 对话 / 生图工坊）
        /// 子菜单权限码留空 = 所有管理员可见（与父级同权，暂不细化按钮级权限）；
        /// 组件路径与 pages/ai/{chat,image}/*.vue 对应，由前端 import.meta.glob 懒加载。
        /// </summary>
        private static List<MenuNode> GetAiMenus()
        {
            // 图标用 CPU：AI 助手强调"算力/模型"语义，比准星（Aim）更贴切
            var root = new MenuNode(900, "AI 助手", "ai_root", "", "", "Cpu", "ParentView", "", "Ai", "show")
            {
                SortOrder = 2000,
                IsSystem = false
            };

            // AI 对话：会话侧栏 + 聊天区（本地会话历史 + 图片/视频附件 + 打字机回复）
            root.AddChild(new MenuNode(901, "AI 对话", "ai_chat", "", "/ai/chat", "ChatDotRound", "ai/chat/list.vue", "/ai/chat", "AiChat", "show") { SortOrder = 100 });

            // 生图工坊：提示词 + 尺寸 → 文生图 + 本地历史
            root.AddChild(new MenuNode(902, "生图工坊", "ai_image", "", "/ai/image", "Picture", "ai/image/list.vue", "/ai/image", "AiImage", "show") { SortOrder = 200 });

            return new List<MenuNode> { root };
        }

        private static List<MenuNode> GetSystemMenus()
        {
            var root = new MenuNode(800, "系统管理", "sys_root", "", "", "Setting", "ParentView", "", "Setting", "show")
            {
                SortOrder = 4000,
                IsSystem = true
            };

            var identity = new MenuNode(810, "身份管理", "sys_identity", "", "", "User", "ParentView", "", "Identity", "show") { SortOrder = 100 };
            var managerList = new MenuNode(812, "账号管理", "sys_manager", Permissions.Identity.User.View, "/identity/user/list", "UserFilled", "identity/user/list.vue", "/identity/user/list", "Manager", "show,view,add,edit,delete") { SortOrder = 200 };
            managerList.AddChild(new MenuNode(8121, "账号编辑", "sys_manager_edit", Permissions.Identity.User.Edit, "/identity/user/edit/:id?", "UserFilled", "identity/user/edit.vue", "/identity/user/edit/:id?", "ManagerUser", "show") { IsHidden = true, SortOrder = 100 });
            identity.AddChild(managerList);

            var role = new MenuNode(813, "角色管理", "sys_role", Permissions.Identity.Role.View, "/identity/role/list", "Stamp", "identity/role/list.vue", "/identity/role/list", "ManagerRole", "show,view,add,edit,delete,auth") { SortOrder = 300 };
            role.AddChild(new MenuNode(815, "角色授权", "sys_role_auth", Permissions.Identity.Role.Auth, "/identity/role/authorize/:id", "Key", "identity/role/authorize.vue", "/identity/role/authorize/:id", "ManagerRole", "view,edit") { IsHidden = true, SortOrder = 100 });
            identity.AddChild(role);
            identity.AddChild(new MenuNode(811, "组织架构", "sys_org", Permissions.Identity.Org.View, "/identity/org/list", "OfficeBuilding", "identity/org/index.vue", "/identity/org/list", "Org", "show,view,add,edit,delete") { SortOrder = 400 });
            identity.AddChild(new MenuNode(816, "岗位管理", "sys_position", Permissions.Identity.Position.View, "/identity/position/list", "User", "identity/position/list.vue", "/identity/position/list", "ManagerPosition", "show,view,add,edit,delete") { SortOrder = 500 });
            identity.AddChild(new MenuNode(814, "菜单管理", "sys_menu_backend", Permissions.Identity.Menu.View, "/identity/menu/list", "Menu", "identity/menu/list.vue", "/identity/menu/list", "ManagerMenu", "show,view,add,edit,delete") { SortOrder = 600 });
            root.AddChild(identity);


            var features = new MenuNode(830, "接口集成", "feature_root", "", "", "Connection", "ParentView", "", "Plugin", "show")
            {
                SortOrder = 200,
                IsSystem = true
            };
            // 菜单改名：授权管理 → 第三方登录（与第三方登录配置页适配同批，2026-10-29）
            var oauth = new MenuNode(832, "第三方登录", "oauth", Permissions.OAuth.Provider.View, "/system/oauth/list", "Key", "system/oauth/list.vue", "/system/oauth/list", "OAuth", "show,view,add,edit,delete") { SortOrder = 200 };
            oauth.AddChild(new MenuNode(8321, "第三方登录编辑", "oauth_edit", Permissions.OAuth.Provider.Edit, "/system/oauth/edit/:id?", "Key", "system/oauth/edit.vue", "/system/oauth/edit/:id?", "OAuth", "view,edit,add") { IsHidden = true, SortOrder = 100 });
            features.AddChild(oauth);

            // 菜单改名：授权记录 → 账号绑定（OAuthLoginRecord 记录的是“用户与第三方账号的绑定关系”）
            features.AddChild(new MenuNode(834, "账号绑定", "oauth_login", Permissions.OAuth.Record.View, "/system/oauth/login", "Tickets", "system/oauth/login.vue", "/system/oauth/login", "OAuth", "show,view,delete") { SortOrder = 300 });

            root.AddChild(features);

            // 系统通知：公告 / 用户消息 / 通知模板。权限码挂载为父级菜单，前端页面留空（暂无实现）。
            var notification = new MenuNode(840, "系统通知", "notification_root", "", "", "BellFilled", "ParentView", "", "Notification", "show")
            {
                SortOrder = 300,
                IsSystem = true
            };
            notification.AddChild(new MenuNode(841, "公告管理", "notification_announcement", Permissions.Notification.Announcement.View, "/system/notification/announcement", "BellFilled", "system/notification/announcement/list.vue", "/system/notification/announcement", "Notification", "show,view,add,edit,delete") { SortOrder = 100 });
            notification.AddChild(new MenuNode(842, "用户消息", "notification_user_message", Permissions.Notification.UserMessage.View, "/system/notification/user-message", "ChatDotRound", "system/notification/user-message/list.vue", "/system/notification/user-message", "Notification", "show,view,add,edit,delete,send") { SortOrder = 200 });
            notification.AddChild(new MenuNode(843, "通知模板", "notification_notify_template", Permissions.Notification.NotifyTemplate.View, "/system/notification/template", "DocumentCopy", "system/notification/template/list.vue", "/system/notification/template", "Notification", "show,view,add,edit,delete") { SortOrder = 300 });
            // 隐藏菜单「我的消息」：仅注册路由不显示菜单（铃铛"查看全部"跳转用，避免 404），对应 pages/system/notification/inbox.vue
            notification.AddChild(new MenuNode(844, "我的消息", "notification_inbox", "", "/system/notification/inbox", "BellFilled", "system/notification/inbox.vue", "/system/notification/inbox", "Notification", "show") { IsHidden = true, SortOrder = 400 });
            root.AddChild(notification);

            var jobs = new MenuNode(860, "异步作业", "jobs", Permissions.System.Job.View, "/system/jobs/list", "AlarmClock", "system/jobs/list.vue", "/system/jobs/list", "Job", "show,view,edit,add,delete") { SortOrder = 400 };
            // 隐藏菜单「异步作业详情」：仅注册路由不显示（列表"详情"跳转 /system/jobs/item/:id 用，避免 404），对应 pages/system/jobs/item.vue
            jobs.AddChild(new MenuNode(8601, "异步作业详情", "jobs_item", Permissions.System.Job.View, "/system/jobs/item/:id", "AlarmClock", "system/jobs/item.vue", "/system/jobs/item/:id", "Job", "show") { IsHidden = true, SortOrder = 100 });
            root.AddChild(jobs);
            // 定时任务：自研任务管理页面（周期任务配置 + 每任务执行日志/统计）。
            // 权限复用 system:devtool:hangfire（SuperAdmin 直通；Auditor 自动种仅收集 :view 结尾码，不会拿到此菜单）；
            // 列表页 list.vue（搜索/编辑/删除/启停/执行日志/执行统计弹框），组件路径对应 pages/system/tasks/。
            root.AddChild(new MenuNode(867, "定时任务", "sys_timer_task", "system:devtool:hangfire", "/system/tasks/list", "Timer", "system/tasks/list.vue", "/system/tasks/list", "TimerTask", "show") { SortOrder = 960 });
            root.AddChild(new MenuNode(861, "文件资产", "file_list", Permissions.System.FileAsset.View, "/system/file/list", "FolderOpened", "system/file/list.vue", "/system/file/list", "FileAsset", "show,view,delete") { SortOrder = 500 });
            root.AddChild(new MenuNode(862, "开放应用", "openapi_client", Permissions.OpenApi.Client.View, "/system/openapi-client/list", "Grid", "system/openapi-client/list.vue", "/system/openapi-client/list", "OpenApiClient", "show,view,add,edit,delete") { SortOrder = 600 });
            var area = new MenuNode(863, "地区管理", "area", Permissions.System.Area.View, "/system/area/list", "Location", "system/area/list.vue", "/system/area/list", "Area", "show,view,add,edit,delete") { SortOrder = 700 };
            root.AddChild(area);
            root.AddChild(new MenuNode(864, "请求日志", "sys_log", Permissions.System.Log.View, "/system/log/list", "Document", "system/log/list.vue", "/system/log/list", "ManagerLog", "show,view,delete") { SortOrder = 800 });
            root.AddChild(new MenuNode(865, "登录日志", "sys_login_log", Permissions.System.Log.View, "/system/login-log/list", "Tickets", "system/login-log/list.vue", "/system/login-log/list", "LoginLog", "show,view") { SortOrder = 900 });

            // 字典管理：数据库维护「字典类型 + 字典数据」，业务页可直接按类型码引用下拉/标签
            root.AddChild(new MenuNode(866, "字典管理", "sys_dict", Permissions.System.Dict.View, "/system/dict/list", "CollectionTag", "system/dict/list.vue", "/system/dict/list", "Dict", "show,view,add,edit,delete") { SortOrder = 950 });

            root.AddChild(new MenuNode(880, "系统设置", "sys_config", Permissions.System.Setting.View, "/system/config", "Tools", "system/config.vue", "/system/config", "Setting@SysConfig", "show,view,edit") { SortOrder = 1000 });

            root.AddChild(new MenuNode(870, "开发者工具", "devtool", Permissions.System.DevTool.View, "", "Cpu", "ParentView", "", "DevTool", "show")
            {
                SortOrder = 1100,
                IsSystem = true,
                Children = new List<MenuNode>
                {
                    // 组件库 / 代码生成：Permission 本身即「页面访问」，授权页额外提供「执行」动作（写文件），
                    // 让只读角色（审计/演示）可以勾“能看”，而不勾“能执行”。
                    new MenuNode(871, "组件库", "devtool_components", Permissions.System.DevTool.Components, "/devtool/components", "Collection", "devtool/components.vue", "/devtool/components", "DevTool", "show"),
                    new MenuNode(872, "接口文档", "devtool_swagger", "system:devtool:swagger", "/devtool/swagger", "Notebook", "devtool/swagger.vue", "/devtool/swagger", "DevTool", "show"),
                    new MenuNode(873, "任务调度", "devtool_hangfire", "system:devtool:hangfire", "/devtool/hangfire", "Timer", "devtool/hangfire.vue", "/devtool/hangfire", "DevTool", "show"),
                    new MenuNode(874, "代码生成", "devtool_codegen", Permissions.System.DevTool.CodeGen, "/devtool/codegen", "MagicStick", "devtool/codegen.vue", "/devtool/codegen", "DevTool", "show,execute"),
                }
            });

            return new List<MenuNode> { root };
        }

        /// <summary>
        /// 监控管理菜单（父级「监控管理」+ 子级「主机监控 / 缓存监控 / 在线用户」）
        /// 与「系统管理」平级，但排在「系统管理」之前（SortOrder 3000 < 4000）；
        /// 子菜单统一挂在本组下，顺序固定为「主机监控 → 缓存监控 → 在线用户」。
        /// 子菜单组件路径对应 pages/monitor/server.vue，由前端 import.meta.glob 懒加载。
        /// 命名说明：用「主机」而非「服务」——服务易与 redis/文件服务等业务服务混淆，
        /// 本页监控对象是服务器主机本身（CPU/内存/磁盘/节点）。英文 Host Monitor。
        /// </summary>
        private static List<MenuNode> GetMonitorMenus()
        {
            var root = new MenuNode(950, "监控管理", "monitor_root", "", "", "Monitor", "ParentView", "", "Monitor", "show")
            {
                SortOrder = 3000,
                IsSystem = false
            };

            root.AddChild(new MenuNode(951, "主机监控", "monitor_server", Permissions.System.Monitor.View, "/monitor/server", "Odometer", "monitor/server.vue", "/monitor/server", "Monitor", "show,view") { SortOrder = 100 });
            root.AddChild(new MenuNode(953, "缓存监控", "monitor_cache", Permissions.System.Monitor.View, "/monitor/cache", "Coin", "monitor/cache.vue", "/monitor/cache", "Monitor", "show,view,cache") { SortOrder = 150 });
            root.AddChild(new MenuNode(952, "在线用户", "monitor_online", Permissions.System.Monitor.View, "/monitor/online", "User", "monitor/online.vue", "/monitor/online", "Monitor", "show,view,kick") { SortOrder = 200 });

            return new List<MenuNode> { root };
        }
    }
}
