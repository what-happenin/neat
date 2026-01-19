using System.Collections.Generic;
using Common.Constants;

namespace DBFactory.Seeders.System
{
    public partial class MenuSeeder
    {
        private static List<MenuNode> GetAppMenus()
        {
            var root = new MenuNode(300, "应用管理", "app_root", Permissions.Apply.Root, "", "iconfont icon-plugin-full", "home/index.vue", "", "Site", "show")
            {
                SortId = 30, IsSystem = true
            };

            var link = new MenuNode(310, "友情链接", "link_root", Permissions.Apply.Link.View, "", "", "ParentView", "", "Link", "show") { SortId = 10 };
            
            var linkList = new MenuNode(311, "链接列表", "link_list", Permissions.Apply.Link.View, "/apply/link/list", "", "apply/link/list.vue", "/apply/link/list", "Link", "show,view,add,edit,audit,delete") { SortId = 10 };
            linkList.AddChild(new MenuNode(3111, "链接编辑", "link_edit", Permissions.Apply.Link.Edit, "/apply/link/edit/:id?", "", "apply/link/edit.vue", "/apply/link/edit/:id?", "Link", "view,edit,add") { IsHidden = true, SortId = 10 });
            link.AddChild(linkList);
            
            root.AddChild(link);

            var feedback = new MenuNode(320, "留言反馈", "feedback_root", Permissions.Apply.Feedback.View, "", "", "ParentView", "", "Feedback", "show") { SortId = 20 };
            
            var feedbackList = new MenuNode(321, "留言列表", "feedback_list", Permissions.Apply.Feedback.View, "/apply/feedback/list", "", "apply/feedback/list.vue", "/apply/feedback/list", "Feedback", "show,view,add,edit,audit,delete") { SortId = 10 };
            feedbackList.AddChild(new MenuNode(3211, "留言编辑", "feedback_edit", Permissions.Apply.Feedback.Edit, "/apply/feedback/edit/:id?", "", "apply/feedback/edit.vue", "/apply/feedback/edit/:id?", "Feedback", "view,edit,audit") { IsHidden = true, SortId = 10 });
            feedback.AddChild(feedbackList);
            
            root.AddChild(feedback);

            var advert = new MenuNode(330, "广告管理", "advert_root", Permissions.Apply.Advert.View, "", "", "ParentView", "", "Advert", "show") { SortId = 30 };
            
            var advertPos = new MenuNode(331, "广告位管理", "advert_pos", Permissions.Apply.Advert.View, "/apply/advert/list", "", "apply/advert/list.vue", "/apply/advert/list", "Advert", "show,view,add,edit,delete") { SortId = 10 };
            advertPos.AddChild(new MenuNode(3311, "广告位编辑", "advert_pos_edit", Permissions.Apply.Advert.Edit, "/apply/advert/edit/:id?", "", "apply/advert/edit.vue", "/apply/advert/edit/:id?", "Advert", "view,edit,add") { IsHidden = true, SortId = 10 });
            advert.AddChild(advertPos);

            var advertContent = new MenuNode(332, "内容管理", "advert_content", Permissions.Apply.AdvertBanner.View, "/apply/advert/banner/list", "", "apply/advert/banner/list.vue", "/apply/advert/banner/list", "AdvertBanner", "show,view,add,edit,delete") { SortId = 20 };
            advertContent.AddChild(new MenuNode(3321, "内容编辑", "advert_content_edit", Permissions.Apply.AdvertBanner.Edit, "/apply/advert/banner/edit/:id?", "", "apply/advert/banner/edit.vue", "/apply/advert/banner/edit/:id?", "AdvertBanner", "view,edit,add") { IsHidden = true, SortId = 10 });
            advert.AddChild(advertContent);
            
            root.AddChild(advert);

            return new List<MenuNode> { root };
        }
    }
}
