using Core.Constants;

namespace DataAccess.Seeders.System
{
    public partial class MenuSeeder
    {
        private static List<MenuNode> GetHomeMenus()
        {
            return new List<MenuNode>
            {
                new MenuNode(100, "首页", "home_root", "system:home:view", "/", "iconfont icon-home", "home/index.vue", "/", "Home", "show")
                {
                    SortOrder = 10, IsSystem = true
                }
            };
        }

        private static List<MenuNode> GetSystemMenus()
        {
            var root = new MenuNode(800, "系统管理", "sys_root", Permissions.System.Root, "", "iconfont icon-setting-full", "home/index.vue", "", "Setting", "show")
            {
                SortOrder = 80,
                IsSystem = true
            };

            var identity = new MenuNode(810, "身份管理", "sys_identity", Permissions.System.Identity.View, "", "", "ParentView", "", "Identity", "show") { SortOrder = 10 };
            var managerList = new MenuNode(812, "管理员", "sys_manager", Permissions.System.User.View, "/manager/list", "", "manager/list.vue", "/manager/list", "Manager", "show,view,add,edit,delete") { SortOrder = 20 };
            managerList.AddChild(new MenuNode(8121, "管理员编辑", "sys_manager_edit", Permissions.System.User.Edit, "/manager/edit/:id?", "", "manager/edit.vue", "/manager/edit/:id?", "ManagerUser", "show") { IsHidden = true, SortOrder = 40 });
            identity.AddChild(managerList);

            var role = new MenuNode(813, "角色管理", "sys_role", Permissions.System.Role.View, "/manager/role/list", "", "manager/role/list.vue", "/manager/role/list", "ManagerRole", "show,view,add,edit,delete,auth") { SortOrder = 30 };
            role.AddChild(new MenuNode(815, "角色授权", "sys_role_auth", Permissions.System.Role.Auth, "/manager/role/authorize/:id", "", "manager/role/authorize.vue", "/manager/role/authorize/:id", "ManagerRole", "view,edit") { IsHidden = true, SortOrder = 10 });
            identity.AddChild(role);
            identity.AddChild(new MenuNode(811, "组织架构", "sys_org", Permissions.System.Org.View, "/manager/org/list", "", "manager/org/index.vue", "/manager/org/list", "SysOrg", "show,view,add,edit,delete") { SortOrder = 40 });
            identity.AddChild(new MenuNode(814, "后台菜单", "sys_menu_backend", Permissions.System.Menu.View, "/manager/menu/list", "", "manager/menu/list.vue", "/manager/menu/list", "ManagerMenu", "show,view,add,edit,delete") { SortOrder = 50 });
            root.AddChild(identity);

            #region (Site) 站点配置：站点内容退出公开模板时整块移除（主项目保留）
            var siteConfig = new MenuNode(820, "站点配置", "site_config", Permissions.System.Site.Config, "", "", "ParentView", "", "SiteConfig", "show") { SortOrder = 20 };
            var siteList = new MenuNode(821, "站点列表", "site_list", Permissions.System.Site.View, "/setting/site/list", "", "setting/site/list.vue", "/setting/site/list", "Site", "show,view,add,edit,delete") { SortOrder = 10 };
            siteList.AddChild(new MenuNode(8211, "站点编辑", "site_edit", Permissions.System.Site.Edit, "/setting/site/edit/:id?", "", "setting/site/edit.vue", "/setting/site/edit/:id?", "Site", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            siteConfig.AddChild(siteList);

            var channelList = new MenuNode(822, "频道管理", "channel_list", Permissions.System.Channel.View, "/setting/channel/list", "", "setting/channel/list.vue", "/setting/channel/list", "Channel", "show,view,add,edit,delete") { SortOrder = 20 };
            channelList.AddChild(new MenuNode(8221, "频道编辑", "channel_edit", Permissions.System.Channel.Edit, "/setting/channel/edit/:id?", "", "setting/channel/edit.vue", "/setting/channel/edit/:id?", "Channel", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            siteConfig.AddChild(channelList);

            var frontMenu = new MenuNode(824, "前台菜单", "sys_menu_frontend", Permissions.System.SiteMenu.View, "/setting/menu/list", "", "setting/menu/list.vue", "/setting/menu/list", "SiteMenu", "show,view,add,edit,delete") { SortOrder = 40 };
            frontMenu.AddChild(new MenuNode(8241, "菜单编辑", "sys_menu_frontend_edit", Permissions.System.SiteMenu.Edit, "/setting/menu/edit/:id?", "", "setting/menu/edit.vue", "/setting/menu/edit/:id?", "SiteMenu", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            siteConfig.AddChild(frontMenu);

            root.AddChild(siteConfig);
            #endregion (Site)

            var features = new MenuNode(830, "接口集成", "feature_root", Permissions.System.Feature.View, "", "", "ParentView", "", "Plugin", "show")
            {
                SortOrder = 30,
                IsSystem = true
            };
            var payment = new MenuNode(831, "支付方式", "payment", Permissions.System.Payment.View, "/setting/payment/list", "", "setting/payment/list.vue", "/setting/payment/list", "Payment", "show,view,add,edit,delete") { SortOrder = 20 };
            payment.AddChild(new MenuNode(8311, "支付编辑", "payment_edit", Permissions.System.Payment.Edit, "/setting/payment/edit/:id?", "", "setting/payment/edit.vue", "/setting/payment/edit/:id?", "Payment", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            // Add Payee (SitePayment) - 接入商配置
            payment.AddChild(new MenuNode(8312, "接入配置", "payment_site", Permissions.System.Payment.View, "/setting/payee/list", "", "setting/payee/list.vue", "/setting/payee/list", "Payment", "show,view,add,edit,delete") { IsHidden = true, SortOrder = 20 });
            payment.AddChild(new MenuNode(8313, "接入编辑", "payment_site_edit", Permissions.System.Payment.Edit, "/setting/payee/edit/:id?", "", "setting/payee/edit.vue", "/setting/payee/edit/:id?", "Payment", "view,edit,add") { IsHidden = true, SortOrder = 21 });
            features.AddChild(payment);

            var oauth = new MenuNode(832, "授权管理", "oauth", Permissions.System.OAuth.View, "/setting/oauth/list", "", "setting/oauth/list.vue", "/setting/oauth/list", "OAuth", "show,view,add,edit,delete") { SortOrder = 40 };
            oauth.AddChild(new MenuNode(8321, "授权编辑", "oauth_edit", Permissions.System.OAuth.Edit, "/setting/oauth/edit/:id?", "", "setting/oauth/edit.vue", "/setting/oauth/edit/:id?", "OAuth", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            features.AddChild(oauth);

            // Add OAuth Login Records
            features.AddChild(new MenuNode(834, "授权记录", "oauth_login", Permissions.System.OAuth.View, "/setting/oauth/login", "", "setting/oauth/login.vue", "/setting/oauth/login", "OAuth", "show,view,delete") { SortOrder = 45 });

            root.AddChild(features);

            root.AddChild(new MenuNode(860, "任务中心", "jobs", Permissions.System.Jobs.View, "/setting/jobs/list", "", "setting/jobs/list.vue", "/setting/jobs/list", "Job", "show,view,edit,add,delete") { SortOrder = 60 });
            root.AddChild(new MenuNode(861, "文件资产", "file_list", Permissions.System.FileAsset.View, "/setting/file/list", "", "setting/file/list.vue", "/setting/file/list", "FileAsset", "show,view,delete") { SortOrder = 61 });
            root.AddChild(new MenuNode(862, "三方应用", "sys_app", Permissions.System.SysApp.View, "/setting/app/list", "", "setting/app/list.vue", "/setting/app/list", "SysApp", "show,view,add,edit,delete") { SortOrder = 62 });
            var area = new MenuNode(863, "地区管理", "area", Permissions.System.Area.View, "/setting/area/list", "", "setting/area/list.vue", "/setting/area/list", "Area", "show,view,add,edit,delete") { SortOrder = 63 };
            area.AddChild(new MenuNode(8631, "地区编辑", "area_edit", Permissions.System.Area.Edit, "/setting/area/edit/:id?", "", "setting/area/edit.vue", "/setting/area/edit/:id?", "Area", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            root.AddChild(area);
            root.AddChild(new MenuNode(864, "审计日志", "sys_log", Permissions.System.Log.View, "/manager/log/list", "", "manager/log/list.vue", "/manager/log/list", "ManagerLog", "show,view,delete") { SortOrder = 64 });

            root.AddChild(new MenuNode(880, "系统设置", "sys_config", Permissions.System.Setting.View, "/setting/config", "", "setting/config.vue", "/setting/config", "Setting@SysConfig", "show,view,edit") { SortOrder = 70 });

            root.AddChild(new MenuNode(870, "开发者工具", "devtool", Permissions.System.DevTool.View, "", "", "ParentView", "", "DevTool", "show")
            {
                SortOrder = 80,
                IsSystem = true,
                Children = new List<MenuNode>
                {
                    new MenuNode(871, "组件库", "devtool_components", "system:devtool:components", "/devtool/components", "", "devtool/components.vue", "/devtool/components", "DevTool", "show"),
                    new MenuNode(872, "接口文档", "devtool_swagger", "system:devtool:swagger", "/devtool/swagger", "", "devtool/swagger.vue", "/devtool/swagger", "DevTool", "show"),
                    new MenuNode(873, "任务调度", "devtool_hangfire", "system:devtool:hangfire", "/devtool/hangfire", "", "devtool/hangfire.vue", "/devtool/hangfire", "DevTool", "show"),
                    new MenuNode(874, "代码生成", "devtool_codegen", Permissions.System.DevTool.CodeGen, "/devtool/codegen", "", "devtool/codegen.vue", "/devtool/codegen", "DevTool", "show"),
                }
            });

            return new List<MenuNode> { root };
        }
    }
}
