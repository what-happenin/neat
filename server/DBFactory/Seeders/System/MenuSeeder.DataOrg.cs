using System.Collections.Generic;
using Common.Constants;

namespace DBFactory.Seeders.System
{
    public partial class MenuSeeder
    {
        private static List<MenuNode> GetDataMenus()
        {
            var root = new MenuNode(600, "数据整理", "dataorg_root", Permissions.DataOrg.Root, "", "iconfont icon-stats-full", "home/index.vue", "", "DataOrg", "show")
            {
                SortId = 60, IsSystem = false
            };

            root.AddChild(new MenuNode(610, "智能清洗", "smart_refine", Permissions.DataOrg.SmartRefine.View, "/data-org/refine/list", "", "data-org/refine/list.vue", "/data-org/refine/list", "SmartRefine", "show,view,add,edit,delete") { SortId = 10 });
            root.AddChild(new MenuNode(620, "模板管理", "template_manage", Permissions.DataOrg.Template.View, "/data-org/template/list", "", "data-org/template/list.vue", "/data-org/template/list", "Template", "show,view,add,edit,delete") { SortId = 20 });
            root.AddChild(new MenuNode(630, "模板分组", "template_group", Permissions.DataOrg.TemplateGroup.View, "/data-org/template/group/list", "", "data-org/template/group/list.vue", "/data-org/template/group/list", "TemplateGroup", "show,view,add,edit,delete") { SortId = 30 });

            return new List<MenuNode> { root };
        }
    }
}
