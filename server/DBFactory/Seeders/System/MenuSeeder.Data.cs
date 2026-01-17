using System.Collections.Generic;

namespace DBFactory.Seeders.System
{
    public partial class MenuSeeder
    {
        /// <summary>
        /// 获取所有后台菜单数据 (使用 MenuNode 构建器模式)
        /// </summary>
        private static List<MenuNode> Menus
        {
            get
            {
                var list = new List<MenuNode>();
                list.AddRange(GetHomeMenus());
                list.AddRange(GetContentMenus());
                list.AddRange(GetAppMenus());
                list.AddRange(GetLearningMenus());
                list.AddRange(GetAssessmentMenus());
                list.AddRange(GetDataMenus());
                list.AddRange(GetMemberMenus());
                list.AddRange(GetSystemMenus());
                return list;
            }
        }

        private static List<MenuNode> GetHomeMenus()
        {
            return new List<MenuNode>
            {
                new MenuNode(100, "首页", "home_root", "system:home:view", "/", "iconfont icon-home", "home/index.vue", "/", "Home", "Show") 
                { 
                    SortId = 10, IsSystem = true 
                }
            };
        }

        private static List<MenuNode> GetContentMenus()
        {
            var root = new MenuNode(200, "内容管理", "content_root", "content:root:view", "", "iconfont icon-list-txt", "home/index.vue", "", "Article", "Show")
            {
                SortId = 20, IsSystem = true
            };

            // News
            var news = new MenuNode(210, "新闻资讯", "news_root", "content:news:view", "", "", "ParentView", "", "Article@1", "Show") { SortId = 10 };
            news.AddChild(new MenuNode(211, "内容列表", "news_list", "content:news:list", "/article/list/1", "", "article/list.vue", "/article/list/1", "Article@1", "Show,View,Add,Edit,Audit,Delete") { SortId = 10 });
            news.AddChild(new MenuNode(212, "栏目类别", "news_cat", "content:news:category", "/article/category/list/1", "", "article/category/list.vue", "/article/category/list/1", "ArticleCategory@1", "Show,View,Add,Edit,Delete") { SortId = 20 });
            news.AddChild(new MenuNode(213, "标签管理", "news_label", "content:news:label", "/article/label/list/1", "", "article/label/list.vue", "/article/label/list/1", "ArticleLabel@1", "Show,View,Add,Edit,Delete") { SortId = 30 });
            news.AddChild(new MenuNode(214, "评论管理", "news_comment", "content:news:comment", "/article/comment/list/1", "", "article/comment/list.vue", "/article/comment/list/1", "ArticleComment@1", "Show,View,Edit,Audit,Delete") { SortId = 40 });
            news.AddChild(new MenuNode(215, "投稿管理", "news_contribute", "content:news:contribute", "/article/contribute/list/1", "", "article/contribute/list.vue", "/article/contribute/list/1", "ArticleContribute@1", "Show,View,Add,Edit,Audit,Delete") { SortId = 50 });
            root.AddChild(news);

            // Photo
            var photo = new MenuNode(220, "图片分享", "photo_root", "content:photo:view", "", "", "ParentView", "", "Article@2", "Show") { SortId = 20 };
            photo.AddChild(new MenuNode(221, "内容列表", "photo_list", "content:photo:list", "/article/list/2", "", "article/list.vue", "/article/list/2", "Article@2", "Show,View,Add,Edit,Audit,Delete") { SortId = 10 });
            photo.AddChild(new MenuNode(222, "栏目类别", "photo_cat", "content:photo:category", "/article/category/list/2", "", "article/category/list.vue", "/article/category/list/2", "ArticleCategory@2", "Show,View,Add,Edit,Delete") { SortId = 20 });
            photo.AddChild(new MenuNode(223, "标签管理", "photo_label", "content:photo:label", "/article/label/list/2", "", "article/label/list.vue", "/article/label/list/2", "ArticleLabel@2", "Show,View,Add,Edit,Delete") { SortId = 30 });
            photo.AddChild(new MenuNode(224, "评论管理", "photo_comment", "content:photo:comment", "/article/comment/list/2", "", "article/comment/list.vue", "/article/comment/list/2", "ArticleComment@2", "Show,View,Edit,Audit,Delete") { SortId = 40 });
            photo.AddChild(new MenuNode(225, "投稿管理", "photo_contribute", "content:photo:contribute", "/article/contribute/list/2", "", "article/contribute/list.vue", "/article/contribute/list/2", "ArticleContribute@2", "Show,View,Add,Edit,Audit,Delete") { SortId = 50 });
            root.AddChild(photo);

            // Video
            var video = new MenuNode(230, "视频中心", "video_root", "content:video:view", "", "", "ParentView", "", "Article@3", "Show") { SortId = 30 };
            video.AddChild(new MenuNode(231, "内容列表", "video_list", "content:video:list", "/article/list/3", "", "article/list.vue", "/article/list/3", "Article@3", "Show,View,Add,Edit,Audit,Delete") { SortId = 10 });
            video.AddChild(new MenuNode(232, "栏目类别", "video_cat", "content:video:category", "/article/category/list/3", "", "article/category/list.vue", "/article/category/list/3", "ArticleCategory@3", "Show,View,Add,Edit,Delete") { SortId = 20 });
            video.AddChild(new MenuNode(233, "标签管理", "video_label", "content:video:label", "/article/label/list/3", "", "article/label/list.vue", "/article/label/list/3", "ArticleLabel@3", "Show,View,Add,Edit,Delete") { SortId = 30 });
            video.AddChild(new MenuNode(234, "评论管理", "video_comment", "content:video:comment", "/article/comment/list/3", "", "article/comment/list.vue", "/article/comment/list/3", "ArticleComment@3", "Show,View,Edit,Audit,Delete") { SortId = 40 });
            video.AddChild(new MenuNode(235, "投稿管理", "video_contribute", "content:video:contribute", "/article/contribute/list/3", "", "article/contribute/list.vue", "/article/contribute/list/3", "ArticleContribute@3", "Show,View,Add,Edit,Audit,Delete") { SortId = 50 });
            root.AddChild(video);

            // Download
            var down = new MenuNode(240, "资源下载", "down_root", "content:down:view", "", "", "ParentView", "", "Article@4", "Show") { SortId = 40 };
            down.AddChild(new MenuNode(241, "内容列表", "down_list", "content:down:list", "/article/list/4", "", "article/list.vue", "/article/list/4", "Article@4", "Show,View,Add,Edit,Audit,Delete") { SortId = 10 });
            down.AddChild(new MenuNode(242, "栏目类别", "down_cat", "content:down:category", "/article/category/list/4", "", "article/category/list.vue", "/article/category/list/4", "ArticleCategory@4", "Show,View,Add,Edit,Delete") { SortId = 20 });
            down.AddChild(new MenuNode(243, "标签管理", "down_label", "content:down:label", "/article/label/list/4", "", "article/label/list.vue", "/article/label/list/4", "ArticleLabel@4", "Show,View,Add,Edit,Delete") { SortId = 30 });
            down.AddChild(new MenuNode(244, "评论管理", "down_comment", "content:down:comment", "/article/comment/list/4", "", "article/comment/list.vue", "/article/comment/list/4", "ArticleComment@4", "Show,View,Edit,Audit,Delete") { SortId = 40 });
            down.AddChild(new MenuNode(245, "投稿管理", "down_contribute", "content:down:contribute", "/article/contribute/list/4", "", "article/contribute/list.vue", "/article/contribute/list/4", "ArticleContribute@4", "Show,View,Add,Edit,Audit,Delete") { SortId = 50 });
            root.AddChild(down);

            return new List<MenuNode> { root };
        }

        private static List<MenuNode> GetAppMenus()
        {
            var root = new MenuNode(300, "应用管理", "app_root", "app:root:view", "", "iconfont icon-plugin-full", "home/index.vue", "", "Site", "Show")
            {
                SortId = 30, IsSystem = true
            };

            var link = new MenuNode(310, "友情链接", "link_root", "app:link:view", "", "", "ParentView", "", "Link", "Show") { SortId = 10 };
            link.AddChild(new MenuNode(311, "链接列表", "link_list", "app:link:list", "/apply/link/list", "", "apply/link/list.vue", "/apply/link/list", "Link", "Show,View,Add,Edit,Audit,Delete") { SortId = 10 });
            root.AddChild(link);

            var feedback = new MenuNode(320, "留言反馈", "feedback_root", "app:feedback:view", "", "", "ParentView", "", "Feedback", "Show") { SortId = 20 };
            feedback.AddChild(new MenuNode(321, "留言列表", "feedback_list", "app:feedback:list", "/apply/feedback/list", "", "apply/feedback/list.vue", "/apply/feedback/list", "Feedback", "Show,View,Add,Edit,Audit,Delete") { SortId = 10 });
            root.AddChild(feedback);

            var advert = new MenuNode(330, "广告管理", "advert_root", "app:advert:view", "", "", "ParentView", "", "Advert", "Show") { SortId = 30 };
            advert.AddChild(new MenuNode(331, "广告位管理", "advert_pos", "app:advert:list", "/apply/advert/list", "", "apply/advert/list.vue", "/apply/advert/list", "Advert", "Show,View,Add,Edit,Delete") { SortId = 10 });
            advert.AddChild(new MenuNode(332, "内容管理", "advert_content", "app:advert:content", "/apply/advert/banner/list", "", "apply/advert/banner/list.vue", "/apply/advert/banner/list", "AdvertBanner", "Show,View,Add,Edit,Delete") { SortId = 20 });
            root.AddChild(advert);

            return new List<MenuNode> { root };
        }

        private static List<MenuNode> GetLearningMenus()
        {
            var root = new MenuNode(400, "在线学习", "learning_root", "learning:root:view", "", "iconfont icon-list-txt", "home/index.vue", "", "Learning", "Show")
            {
                SortId = 40, IsSystem = false
            };

            root.AddChild(new MenuNode(410, "课程管理", "course_manage", "learning:course:list", "/learning/course/list", "", "learning/course/list.vue", "/learning/course/list", "Course", "Show,View,Add,Edit,Audit,Delete") { SortId = 10 });
            root.AddChild(new MenuNode(420, "课程分类", "course_cat", "learning:category:list", "/learning/category/list", "", "learning/category/list.vue", "/learning/category/list", "CourseCategory", "Show,View,Add,Edit,Delete") { SortId = 20 });
            root.AddChild(new MenuNode(430, "资源管理", "course_resource", "learning:resource:list", "/learning/resource/list", "", "learning/resource/list.vue", "/learning/resource/list", "Resource", "Show,View,Add,Edit,Delete") { SortId = 30 });
            root.AddChild(new MenuNode(440, "内容管理", "course_content", "learning:content:list", "/learning/content/list", "", "learning/content/list.vue", "/learning/content/list", "Content", "Show,View,Add,Edit,Delete") { SortId = 40 });
            root.AddChild(new MenuNode(450, "章节管理", "course_chapter", "learning:chapter:list", "/learning/chapter/list", "", "learning/chapter/list.vue", "/learning/chapter/list", "Chapter", "Show,View,Add,Edit,Delete") { SortId = 50 });

            return new List<MenuNode> { root };
        }

        private static List<MenuNode> GetAssessmentMenus()
        {
            var root = new MenuNode(500, "测评中心", "testing_root", "testing:root:view", "", "iconfont icon-order-full", "home/index.vue", "", "Testing", "Show")
            {
                SortId = 50, IsSystem = false
            };

            root.AddChild(new MenuNode(510, "题库管理", "question_bank", "testing:question:list", "/testing/question/list", "", "testing/question/list.vue", "/testing/question/list", "Question", "Show,View,Add,Edit,Audit,Delete") { SortId = 10 });
            root.AddChild(new MenuNode(515, "题库分类", "question_cat", "testing:category:list", "/testing/question/category/list", "", "testing/category/list.vue", "/testing/question/category/list", "QuestionCategory", "Show,View,Add,Edit,Delete") { SortId = 15 });
            root.AddChild(new MenuNode(520, "试卷管理", "paper_manage", "testing:paper:list", "/testing/paper/list", "", "testing/paper/list.vue", "/testing/paper/list", "TestPaper", "Show,View,Add,Edit,Audit,Delete") { SortId = 20 });
            root.AddChild(new MenuNode(530, "测验管理", "quiz_manage", "testing:quiz:list", "/testing/quiz/list", "", "testing/quiz/list.vue", "/testing/quiz/list", "Quiz", "Show,View,Add,Edit,Delete") { SortId = 30 });
            root.AddChild(new MenuNode(540, "答卷记录", "answer_sheet", "testing:answer:list", "/testing/answersheet/list", "", "testing/answersheet/list.vue", "/testing/answersheet/list", "AnswerSheet", "Show,View,Delete") { SortId = 40 });

            return new List<MenuNode> { root };
        }

        private static List<MenuNode> GetDataMenus()
        {
            var root = new MenuNode(600, "数据整理", "dataorg_root", "dataorg:root:view", "", "iconfont icon-stats-full", "home/index.vue", "", "DataOrg", "Show")
            {
                SortId = 60, IsSystem = false
            };

            root.AddChild(new MenuNode(610, "智能清洗", "smart_refine", "dataorg:refine:list", "/data-org/refine/list", "", "data-org/refine/list.vue", "/data-org/refine/list", "SmartRefine", "Show,View,Add,Edit,Delete") { SortId = 10 });
            root.AddChild(new MenuNode(620, "模板管理", "template_manage", "dataorg:template:list", "/data-org/template/list", "", "data-org/template/list.vue", "/data-org/template/list", "Template", "Show,View,Add,Edit,Delete") { SortId = 20 });
            root.AddChild(new MenuNode(630, "模板分组", "template_group", "dataorg:group:list", "/data-org/template/group/list", "", "data-org/template/group/list.vue", "/data-org/template/group/list", "TemplateGroup", "Show,View,Add,Edit,Delete") { SortId = 30 });

            return new List<MenuNode> { root };
        }

        private static List<MenuNode> GetMemberMenus()
        {
            var root = new MenuNode(700, "会员管理", "member_root", "member:root:view", "", "iconfont icon-user-full", "home/index.vue", "", "Member", "Show")
            {
                SortId = 70, IsSystem = true
            };

            var member = new MenuNode(710, "会员管理", "member_manage", "member:manage:view", "", "", "ParentView", "", "Member", "Show") { SortId = 10 };
            member.AddChild(new MenuNode(711, "会员列表", "member_list", "member:list", "/member/list", "", "member/list.vue", "/member/list", "Member", "Show,View,Add,Edit,Audit,Delete") { SortId = 10 });
            member.AddChild(new MenuNode(712, "会员审核", "member_audit", "member:audit", "/member/audit", "", "member/audit.vue", "/member/audit", "Member", "Show,View,Audit") { SortId = 20 });
            member.AddChild(new MenuNode(713, "会员组别", "member_group", "member:group:list", "/member/group/list", "", "member/group/list.vue", "/member/group/list", "MemberGroup", "Show,View,Add,Edit,Delete") { SortId = 30 });
            root.AddChild(member);

            var log = new MenuNode(720, "会员日志", "member_log", "member:log:view", "", "", "ParentView", "", "Member", "Show") { SortId = 20 };
            log.AddChild(new MenuNode(721, "站内消息", "member_msg", "member:message:list", "/member/message/list", "", "member/message/list.vue", "/member/message/list", "MemberMessage", "Show,View,Add,Delete") { SortId = 10 });
            log.AddChild(new MenuNode(722, "充值记录", "member_recharge", "member:recharge:list", "/member/recharge/list", "", "member/recharge/list.vue", "/member/recharge/list", "MemberRecharge", "Show,View,Add,Complete,Delete") { SortId = 20 });
            log.AddChild(new MenuNode(723, "消费记录", "member_balance", "member:balance:list", "/member/balance/list", "", "member/balance/list.vue", "/member/balance/list", "MemberBalance", "Show,View,Add,Delete") { SortId = 30 });
            root.AddChild(log);

            var settings = new MenuNode(730, "会员设置", "member_settings", "member:settings:view", "", "", "ParentView", "", "Member", "Show") { SortId = 30 };
            settings.AddChild(new MenuNode(731, "参数设置", "member_config", "member:config:view", "/member/config", "", "member/config.vue", "/member/config", "Setting@MemberConfig", "Show,View,Edit") { SortId = 10 });
            settings.AddChild(new MenuNode(732, "消息模板", "member_tpl", "member:template:list", "/member/template/list", "", "member/template/list.vue", "/member/template/list", "NotifyTemplate", "Show,View,Add,Edit,Delete") { SortId = 20 });
            root.AddChild(settings);

            var team = new MenuNode(740, "团队管理", "team_root", "team:root:view", "", "", "ParentView", "", "Team", "Show") { SortId = 40 };
            team.AddChild(new MenuNode(741, "团队列表", "team_list", "team:list", "/team/list", "", "team/list.vue", "/team/list", "Team", "Show,View,Add,Edit,Delete") { SortId = 10 });
            team.AddChild(new MenuNode(742, "成员管理", "team_member", "team:member:list", "/team/member/list", "", "team/member/list.vue", "/team/member/list", "TeamMember", "Show,View,Add,Edit,Delete") { SortId = 20 });
            root.AddChild(team);

            return new List<MenuNode> { root };
        }

        private static List<MenuNode> GetSystemMenus()
        {
            var root = new MenuNode(800, "系统管理", "sys_root", "system:root:view", "", "iconfont icon-setting-full", "home/index.vue", "", "Setting", "Show")
            {
                SortId = 80, IsSystem = true
            };

            var identity = new MenuNode(810, "身份管理", "sys_identity", "system:identity:view", "", "", "ParentView", "", "Identity", "Show") { SortId = 10 };
            identity.AddChild(new MenuNode(812, "管理员", "sys_manager", "system:manager:list", "/manager/list", "", "manager/list.vue", "/manager/list", "Manager", "Show,View,Add,Edit,Delete") { SortId = 20 });
            var role = new MenuNode(813, "角色管理", "sys_role", "system:role:list", "/manager/role/list", "", "manager/role/list.vue", "/manager/role/list", "ManagerRole", "Show,View,Add,Edit,Delete") { SortId = 30 };
            role.AddChild(new MenuNode(815, "角色授权", "sys_role_auth", "system:role:authorize", "/manager/role/authorize/:id", "", "manager/role/authorize.vue", "/manager/role/authorize/:id", "ManagerRole", "View,Edit") { IsHidden = true, SortId = 10 });
            identity.AddChild(role);
            identity.AddChild(new MenuNode(811, "组织架构", "sys_org", "system:org:list", "/manager/org/list", "", "manager/org/index.vue", "/manager/org/list", "SysOrg", "Show,View,Add,Edit,Delete") { SortId = 40 });
            identity.AddChild(new MenuNode(814, "后台菜单", "sys_menu_backend", "system:menu:list", "/manager/menu/list", "", "manager/menu/list.vue", "/manager/menu/list", "ManagerMenu", "Show,View,Add,Edit,Delete") { SortId = 50 });
            root.AddChild(identity);

            var siteConfig = new MenuNode(820, "站点配置", "site_config", "system:site:config", "", "", "ParentView", "", "SiteConfig", "Show") { SortId = 20 };
            siteConfig.AddChild(new MenuNode(821, "站点列表", "site_list", "system:site:list", "/setting/site/list", "", "setting/site/list.vue", "/setting/site/list", "Site", "Show,View,Add,Edit,Delete") { SortId = 10 });
            siteConfig.AddChild(new MenuNode(822, "频道管理", "channel_list", "system:channel:list", "/setting/channel/list", "", "setting/channel/list.vue", "/setting/channel/list", "Channel", "Show,View,Add,Edit,Delete") { SortId = 20 });
            siteConfig.AddChild(new MenuNode(824, "前台菜单", "sys_menu_frontend", "system:frontmenu:list", "/setting/menu/list", "", "setting/menu/list.vue", "/setting/menu/list", "SiteMenu", "Show,View,Add,Edit,Delete") { SortId = 40 });
            root.AddChild(siteConfig);

            var features = new MenuNode(830, "接口集成", "feature_root", "system:feature:view", "", "", "ParentView", "", "Plugin", "Show")
            {
                SortId = 30, IsSystem = true
            };
            features.AddChild(new MenuNode(831, "支付方式", "payment", "system:payment:list", "/setting/payment/list", "", "setting/payment/list.vue", "/setting/payment/list", "Payment", "Show,View,Add,Edit,Delete") { SortId = 20 });
            features.AddChild(new MenuNode(832, "授权管理", "oauth", "system:oauth:list", "/setting/oauth/list", "", "setting/oauth/list.vue", "/setting/oauth/list", "OAuth", "Show,View,Add,Edit,Delete") { SortId = 40 });
            root.AddChild(features);

            root.AddChild(new MenuNode(860, "任务中心", "jobs", "system:jobs:list", "/setting/jobs/list", "", "setting/jobs/list.vue", "/setting/jobs/list", "Job", "Show,View,Edit,Add,Delete") { SortId = 60 });
            root.AddChild(new MenuNode(861, "文件资产", "file_list", "system:file:list", "/setting/file/list", "", "setting/file/list.vue", "/setting/file/list", "FileAsset", "Show,View,Delete") { SortId = 61 });
            root.AddChild(new MenuNode(862, "OpenAPI", "sys_app", "system:app:list", "/setting/app/list", "", "setting/app/list.vue", "/setting/app/list", "SysApp", "Show,View,Add,Edit,Delete") { SortId = 62 });
            root.AddChild(new MenuNode(863, "地区管理", "area", "system:area:list", "/setting/area/list", "", "setting/area/list.vue", "/setting/area/list", "Area", "Show,View,Add,Edit,Delete") { SortId = 63 });
            root.AddChild(new MenuNode(864, "审计日志", "sys_log", "system:log:list", "/manager/log/list", "", "manager/log/list.vue", "/manager/log/list", "ManagerLog", "Show,View,Delete") { SortId = 64 });
            
            root.AddChild(new MenuNode(880, "系统设置", "sys_config", "system:config:view", "/setting/config", "", "setting/config.vue", "/setting/config", "Setting@SysConfig", "Show,View,Edit") { SortId = 80 });

            root.AddChild(new MenuNode(870, "开发者工具", "devtool", "system:devtool:list", "", "", "ParentView", "", "DevTool", "Show")
            {
                SortId = 70, IsSystem = true,
                Children = new List<MenuNode>
                {
                    new MenuNode(871, "组件库", "devtool_components", "system:devtool:components", "/devtool/components", "", "devtool/components.vue", "/devtool/components", "DevTool", "Show"),
                    new MenuNode(872, "接口文档", "devtool_swagger", "system:devtool:swagger", "/devtool/swagger", "", "devtool/swagger.vue", "/devtool/swagger", "DevTool", "Show"),
                    new MenuNode(873, "任务调度", "devtool_hangfire", "system:devtool:hangfire", "/devtool/hangfire", "", "devtool/hangfire.vue", "/devtool/hangfire", "DevTool", "Show"),
                }
            });

            return new List<MenuNode> { root };
        }
    }
}
