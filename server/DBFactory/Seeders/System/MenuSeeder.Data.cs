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
            var root = new MenuNode(200, "内容管理", "content_root", "content:root:view", "", "iconfont icon-list-txt", "home/index.vue", "", "", "Article")
            {
                SortId = 20, IsSystem = true
            };

            // News
            var news = new MenuNode(210, "新闻资讯", "news_root", "content:news:view", "", "", "ParentView", "", "", "Article@1") { SortId = 10 };
            
            var newsList = new MenuNode(211, "内容列表", "news_list", "content:news:list", "/article/list/:channelId", "", "article/list.vue", "/article/list/:channelId", "", "Article@1") { SortId = 10 };
            newsList.AddChild(new MenuNode(2111, "内容编辑", "news_edit", "content:news:edit", "/article/edit/:channelId/:id?", "", "article/edit.vue", "/article/edit/:channelId/:id?", "", "Article@1") { IsHidden = true, SortId = 10 });
            news.AddChild(newsList);

            var newsCat = new MenuNode(212, "栏目类别", "news_cat", "content:news:category", "/article/category/list/:channelId", "", "article/category/list.vue", "/article/category/list/:channelId", "", "ArticleCategory@1") { SortId = 20 };
            newsCat.AddChild(new MenuNode(2121, "类别编辑", "news_cat_edit", "content:news:category:edit", "/article/category/edit/:channelId/:id?", "", "article/category/edit.vue", "/article/category/edit/:channelId/:id?", "", "ArticleCategory@1") { IsHidden = true, SortId = 10 });
            news.AddChild(newsCat);

            var newsLabel = new MenuNode(213, "标签管理", "news_label", "content:news:label", "/article/label/list/:channelId", "", "article/label/list.vue", "/article/label/list/:channelId", "", "ArticleLabel@1") { SortId = 30 };
            newsLabel.AddChild(new MenuNode(2131, "标签编辑", "news_label_edit", "content:news:label:edit", "/article/label/edit/:channelId/:id?", "", "article/label/edit.vue", "/article/label/edit/:channelId/:id?", "", "ArticleLabel@1") { IsHidden = true, SortId = 10 });
            news.AddChild(newsLabel);

            news.AddChild(new MenuNode(214, "评论管理", "news_comment", "content:news:comment", "/article/comment/list/:channelId", "", "article/comment/list.vue", "/article/comment/list/:channelId", "", "ArticleComment@1") { SortId = 40 });

            var newsContribute = new MenuNode(215, "投稿管理", "news_contribute", "content:news:contribute", "/article/contribute/list/:channelId", "", "article/contribute/list.vue", "/article/contribute/list/:channelId", "", "ArticleContribute@1") { SortId = 50 };
            newsContribute.AddChild(new MenuNode(2151, "投稿编辑", "news_contribute_edit", "content:news:contribute:edit", "/article/contribute/edit/:channelId/:id?", "", "article/contribute/edit.vue", "/article/contribute/edit/:channelId/:id?", "", "ArticleContribute@1") { IsHidden = true, SortId = 10 });
            news.AddChild(newsContribute);
            
            root.AddChild(news);

            // Photo
            var photo = new MenuNode(220, "图片分享", "photo_root", "content:photo:view", "", "", "ParentView", "", "", "Article@2") { SortId = 20 };
            
            var photoList = new MenuNode(221, "内容列表", "photo_list", "content:photo:list", "/article/list/:channelId", "", "article/list.vue", "/article/list/:channelId", "", "Article@2") { SortId = 10 };
            photoList.AddChild(new MenuNode(2211, "内容编辑", "photo_edit", "content:photo:edit", "/article/edit/:channelId/:id?", "", "article/edit.vue", "/article/edit/:channelId/:id?", "", "Article@2") { IsHidden = true, SortId = 10 });
            photo.AddChild(photoList);

            var photoCat = new MenuNode(222, "栏目类别", "photo_cat", "content:photo:category", "/article/category/list/:channelId", "", "article/category/list.vue", "/article/category/list/:channelId", "", "ArticleCategory@2") { SortId = 20 };
            photoCat.AddChild(new MenuNode(2221, "类别编辑", "photo_cat_edit", "content:photo:category:edit", "/article/category/edit/:channelId/:id?", "", "article/category/edit.vue", "/article/category/edit/:channelId/:id?", "", "ArticleCategory@2") { IsHidden = true, SortId = 10 });
            photo.AddChild(photoCat);

            var photoLabel = new MenuNode(223, "标签管理", "photo_label", "content:photo:label", "/article/label/list/:channelId", "", "article/label/list.vue", "/article/label/list/:channelId", "", "ArticleLabel@2") { SortId = 30 };
            photoLabel.AddChild(new MenuNode(2231, "标签编辑", "photo_label_edit", "content:photo:label:edit", "/article/label/edit/:channelId/:id?", "", "article/label/edit.vue", "/article/label/edit/:channelId/:id?", "", "ArticleLabel@2") { IsHidden = true, SortId = 10 });
            photo.AddChild(photoLabel);

            photo.AddChild(new MenuNode(224, "评论管理", "photo_comment", "content:photo:comment", "/article/comment/list/:channelId", "", "article/comment/list.vue", "/article/comment/list/:channelId", "", "ArticleComment@2") { SortId = 40 });

            var photoContribute = new MenuNode(225, "投稿管理", "photo_contribute", "content:photo:contribute", "/article/contribute/list/:channelId", "", "article/contribute/list.vue", "/article/contribute/list/:channelId", "", "ArticleContribute@2") { SortId = 50 };
            photoContribute.AddChild(new MenuNode(2251, "投稿编辑", "photo_contribute_edit", "content:photo:contribute:edit", "/article/contribute/edit/:channelId/:id?", "", "article/contribute/edit.vue", "/article/contribute/edit/:channelId/:id?", "", "ArticleContribute@2") { IsHidden = true, SortId = 10 });
            photo.AddChild(photoContribute);

            root.AddChild(photo);

            // Video
            var video = new MenuNode(230, "视频中心", "video_root", "content:video:view", "", "", "ParentView", "", "", "Article@3") { SortId = 30 };
            
            var videoList = new MenuNode(231, "内容列表", "video_list", "content:video:list", "/article/list/:channelId", "", "article/list.vue", "/article/list/:channelId", "", "Article@3") { SortId = 10 };
            videoList.AddChild(new MenuNode(2311, "内容编辑", "video_edit", "content:video:edit", "/article/edit/:channelId/:id?", "", "article/edit.vue", "/article/edit/:channelId/:id?", "", "Article@3") { IsHidden = true, SortId = 10 });
            video.AddChild(videoList);

            var videoCat = new MenuNode(232, "栏目类别", "video_cat", "content:video:category", "/article/category/list/:channelId", "", "article/category/list.vue", "/article/category/list/:channelId", "", "ArticleCategory@3") { SortId = 20 };
            videoCat.AddChild(new MenuNode(2321, "类别编辑", "video_cat_edit", "content:video:category:edit", "/article/category/edit/:channelId/:id?", "", "article/category/edit.vue", "/article/category/edit/:channelId/:id?", "", "ArticleCategory@3") { IsHidden = true, SortId = 10 });
            video.AddChild(videoCat);

            var videoLabel = new MenuNode(233, "标签管理", "video_label", "content:video:label", "/article/label/list/:channelId", "", "article/label/list.vue", "/article/label/list/:channelId", "", "ArticleLabel@3") { SortId = 30 };
            videoLabel.AddChild(new MenuNode(2331, "标签编辑", "video_label_edit", "content:video:label:edit", "/article/label/edit/:channelId/:id?", "", "article/label/edit.vue", "/article/label/edit/:channelId/:id?", "", "ArticleLabel@3") { IsHidden = true, SortId = 10 });
            video.AddChild(videoLabel);

            video.AddChild(new MenuNode(234, "评论管理", "video_comment", "content:video:comment", "/article/comment/list/:channelId", "", "article/comment/list.vue", "/article/comment/list/:channelId", "", "ArticleComment@3") { SortId = 40 });

            var videoContribute = new MenuNode(235, "投稿管理", "video_contribute", "content:video:contribute", "/article/contribute/list/:channelId", "", "article/contribute/list.vue", "/article/contribute/list/:channelId", "", "ArticleContribute@3") { SortId = 50 };
            videoContribute.AddChild(new MenuNode(2351, "投稿编辑", "video_contribute_edit", "content:video:contribute:edit", "/article/contribute/edit/:channelId/:id?", "", "article/contribute/edit.vue", "/article/contribute/edit/:channelId/:id?", "", "ArticleContribute@3") { IsHidden = true, SortId = 10 });
            video.AddChild(videoContribute);

            root.AddChild(video);

            // Download
            var down = new MenuNode(240, "资源下载", "down_root", "content:down:view", "", "", "ParentView", "", "", "Article@4") { SortId = 40 };
            
            var downList = new MenuNode(241, "内容列表", "down_list", "content:down:list", "/article/list/:channelId", "", "article/list.vue", "/article/list/:channelId", "", "Article@4") { SortId = 10 };
            downList.AddChild(new MenuNode(2411, "内容编辑", "down_edit", "content:down:edit", "/article/edit/:channelId/:id?", "", "article/edit.vue", "/article/edit/:channelId/:id?", "", "Article@4") { IsHidden = true, SortId = 10 });
            down.AddChild(downList);

            var downCat = new MenuNode(242, "栏目类别", "down_cat", "content:down:category", "/article/category/list/:channelId", "", "article/category/list.vue", "/article/category/list/:channelId", "", "ArticleCategory@4") { SortId = 20 };
            downCat.AddChild(new MenuNode(2421, "类别编辑", "down_cat_edit", "content:down:category:edit", "/article/category/edit/:channelId/:id?", "", "article/category/edit.vue", "/article/category/edit/:channelId/:id?", "", "ArticleCategory@4") { IsHidden = true, SortId = 10 });
            down.AddChild(downCat);

            var downLabel = new MenuNode(243, "标签管理", "down_label", "content:down:label", "/article/label/list/:channelId", "", "article/label/list.vue", "/article/label/list/:channelId", "", "ArticleLabel@4") { SortId = 30 };
            downLabel.AddChild(new MenuNode(2431, "标签编辑", "down_label_edit", "content:down:category:edit", "/article/label/edit/:channelId/:id?", "", "article/label/edit.vue", "/article/label/edit/:channelId/:id?", "", "ArticleLabel@4") { IsHidden = true, SortId = 10 });
            down.AddChild(downLabel);

            down.AddChild(new MenuNode(244, "评论管理", "down_comment", "content:down:comment", "/article/comment/list/:channelId", "", "article/comment/list.vue", "/article/comment/list/:channelId", "", "ArticleComment@4") { SortId = 40 });

            var downContribute = new MenuNode(245, "投稿管理", "down_contribute", "content:down:contribute", "/article/contribute/list/:channelId", "", "article/contribute/list.vue", "/article/contribute/list/:channelId", "", "ArticleContribute@4") { SortId = 50 };
            downContribute.AddChild(new MenuNode(2451, "投稿编辑", "down_contribute_edit", "content:down:contribute:edit", "/article/contribute/edit/:channelId/:id?", "", "article/contribute/edit.vue", "/article/contribute/edit/:channelId/:id?", "", "ArticleContribute@4") { IsHidden = true, SortId = 10 });
            down.AddChild(downContribute);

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
            
            var linkList = new MenuNode(311, "链接列表", "link_list", "app:link:list", "/apply/link/list", "", "apply/link/list.vue", "/apply/link/list", "Link", "Show,View,Add,Edit,Audit,Delete") { SortId = 10 };
            linkList.AddChild(new MenuNode(3111, "链接编辑", "link_edit", "app:link:edit", "/apply/link/edit/:id?", "", "apply/link/edit.vue", "/apply/link/edit/:id?", "Link", "View,Edit,Add") { IsHidden = true, SortId = 10 });
            link.AddChild(linkList);
            
            root.AddChild(link);

            var feedback = new MenuNode(320, "留言反馈", "feedback_root", "app:feedback:view", "", "", "ParentView", "", "Feedback", "Show") { SortId = 20 };
            
            var feedbackList = new MenuNode(321, "留言列表", "feedback_list", "app:feedback:list", "/apply/feedback/list", "", "apply/feedback/list.vue", "/apply/feedback/list", "Feedback", "Show,View,Add,Edit,Audit,Delete") { SortId = 10 };
            feedbackList.AddChild(new MenuNode(3211, "留言编辑", "feedback_edit", "app:feedback:edit", "/apply/feedback/edit/:id?", "", "apply/feedback/edit.vue", "/apply/feedback/edit/:id?", "Feedback", "View,Edit,Audit") { IsHidden = true, SortId = 10 });
            feedback.AddChild(feedbackList);
            
            root.AddChild(feedback);

            var advert = new MenuNode(330, "广告管理", "advert_root", "app:advert:view", "", "", "ParentView", "", "Advert", "Show") { SortId = 30 };
            
            var advertPos = new MenuNode(331, "广告位管理", "advert_pos", "app:advert:list", "/apply/advert/list", "", "apply/advert/list.vue", "/apply/advert/list", "Advert", "Show,View,Add,Edit,Delete") { SortId = 10 };
            advertPos.AddChild(new MenuNode(3311, "广告位编辑", "advert_pos_edit", "app:advert:edit", "/apply/advert/edit/:id?", "", "apply/advert/edit.vue", "/apply/advert/edit/:id?", "Advert", "View,Edit,Add") { IsHidden = true, SortId = 10 });
            advert.AddChild(advertPos);

            var advertContent = new MenuNode(332, "内容管理", "advert_content", "app:advert:content", "/apply/advert/banner/list", "", "apply/advert/banner/list.vue", "/apply/advert/banner/list", "AdvertBanner", "Show,View,Add,Edit,Delete") { SortId = 20 };
            advertContent.AddChild(new MenuNode(3321, "内容编辑", "advert_content_edit", "app:advert:banner:edit", "/apply/advert/banner/edit/:id?", "", "apply/advert/banner/edit.vue", "/apply/advert/banner/edit/:id?", "AdvertBanner", "View,Edit,Add") { IsHidden = true, SortId = 10 });
            advert.AddChild(advertContent);
            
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
            
            var memberList = new MenuNode(711, "会员列表", "member_list", "member:list", "/member/list", "", "member/list.vue", "/member/list", "Member", "Show,View,Add,Edit,Audit,Delete") { SortId = 10 };
            memberList.AddChild(new MenuNode(7111, "会员编辑", "member_edit", "member:edit", "/member/edit/:id?", "", "member/edit.vue", "/member/edit/:id?", "Member", "View,Edit,Add") { IsHidden = true, SortId = 10 });
            member.AddChild(memberList);

            member.AddChild(new MenuNode(712, "会员审核", "member_audit", "member:audit", "/member/audit", "", "member/audit.vue", "/member/audit", "Member", "Show,View,Audit") { SortId = 20 });
            
            var memberGroup = new MenuNode(713, "会员组别", "member_group", "member:group:list", "/member/group/list", "", "member/group/list.vue", "/member/group/list", "MemberGroup", "Show,View,Add,Edit,Delete") { SortId = 30 };
            memberGroup.AddChild(new MenuNode(7131, "组别编辑", "member_group_edit", "member:group:edit", "/member/group/edit/:id?", "", "member/group/edit.vue", "/member/group/edit/:id?", "MemberGroup", "View,Edit,Add") { IsHidden = true, SortId = 10 });
            member.AddChild(memberGroup);
            
            root.AddChild(member);

            var log = new MenuNode(720, "会员日志", "member_log", "member:log:view", "", "", "ParentView", "", "Member", "Show") { SortId = 20 };
            
            var memberMsg = new MenuNode(721, "站内消息", "member_msg", "member:message:list", "/member/message/list", "", "member/message/list.vue", "/member/message/list", "MemberMessage", "Show,View,Add,Delete") { SortId = 10 };
            memberMsg.AddChild(new MenuNode(7211, "消息编辑", "member_msg_edit", "member:message:edit", "/member/message/edit/:id?", "", "member/message/edit.vue", "/member/message/edit/:id?", "MemberMessage", "View,Edit,Add") { IsHidden = true, SortId = 10 });
            log.AddChild(memberMsg);
            
            var memberRecharge = new MenuNode(722, "充值记录", "member_recharge", "member:recharge:list", "/member/recharge/list", "", "member/recharge/list.vue", "/member/recharge/list", "MemberRecharge", "Show,View,Add,Complete,Delete") { SortId = 20 };
            memberRecharge.AddChild(new MenuNode(7221, "充值编辑", "member_recharge_edit", "member:recharge:edit", "/member/recharge/edit/:id?", "", "member/recharge/edit.vue", "/member/recharge/edit/:id?", "MemberRecharge", "View,Edit,Add") { IsHidden = true, SortId = 10 });
            log.AddChild(memberRecharge);
            
            var memberBalance = new MenuNode(723, "消费记录", "member_balance", "member:balance:list", "/member/balance/list", "", "member/balance/list.vue", "/member/balance/list", "MemberBalance", "Show,View,Add,Delete") { SortId = 30 };
            memberBalance.AddChild(new MenuNode(7231, "消费编辑", "member_balance_edit", "member:balance:edit", "/member/balance/edit/:id?", "", "member/balance/edit.vue", "/member/balance/edit/:id?", "MemberBalance", "View,Edit,Add") { IsHidden = true, SortId = 10 });
            log.AddChild(memberBalance);
            
            root.AddChild(log);

            var settings = new MenuNode(730, "会员设置", "member_settings", "member:settings:view", "", "", "ParentView", "", "Member", "Show") { SortId = 30 };
            settings.AddChild(new MenuNode(731, "参数设置", "member_config", "member:config:view", "/member/config", "", "member/config.vue", "/member/config", "Setting@MemberConfig", "Show,View,Edit") { SortId = 10 });
            
            var memberTpl = new MenuNode(732, "消息模板", "member_tpl", "member:template:list", "/member/template/list", "", "member/template/list.vue", "/member/template/list", "NotifyTemplate", "Show,View,Add,Edit,Delete") { SortId = 20 };
            memberTpl.AddChild(new MenuNode(7321, "模板编辑", "member_tpl_edit", "member:template:edit", "/member/template/edit/:id?", "", "member/template/edit.vue", "/member/template/edit/:id?", "NotifyTemplate", "View,Edit,Add") { IsHidden = true, SortId = 10 });
            settings.AddChild(memberTpl);
            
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
            var managerList = new MenuNode(812, "管理员", "sys_manager", "system:manager:list", "/manager/list", "", "manager/list.vue", "/manager/list", "Manager", "Show,View,Add,Edit,Delete") { SortId = 20 };
            managerList.AddChild(new MenuNode(8121, "管理员编辑", "sys_manager_edit", "system:manager:edit", "/manager/edit/:id?", "", "manager/edit.vue", "/manager/edit/:id?", "ManagerUser", "Show") { IsHidden = true, SortId = 40 });
            identity.AddChild(managerList);

            var role = new MenuNode(813, "角色管理", "sys_role", "system:role:list", "/manager/role/list", "", "manager/role/list.vue", "/manager/role/list", "ManagerRole", "Show,View,Add,Edit,Delete") { SortId = 30 };
            role.AddChild(new MenuNode(815, "角色授权", "sys_role_auth", "system:role:authorize", "/manager/role/authorize/:id", "", "manager/role/authorize.vue", "/manager/role/authorize/:id", "ManagerRole", "View,Edit") { IsHidden = true, SortId = 10 });
            identity.AddChild(role);
            identity.AddChild(new MenuNode(811, "组织架构", "sys_org", "system:org:list", "/manager/org/list", "", "manager/org/index.vue", "/manager/org/list", "SysOrg", "Show,View,Add,Edit,Delete") { SortId = 40 });
            identity.AddChild(new MenuNode(814, "后台菜单", "sys_menu_backend", "system:menu:list", "/manager/menu/list", "", "manager/menu/list.vue", "/manager/menu/list", "ManagerMenu", "Show,View,Add,Edit,Delete") { SortId = 50 });
            root.AddChild(identity);

            var siteConfig = new MenuNode(820, "站点配置", "site_config", "system:site:config", "", "", "ParentView", "", "SiteConfig", "Show") { SortId = 20 };
            var siteList = new MenuNode(821, "站点列表", "site_list", "system:site:list", "/setting/site/list", "", "setting/site/list.vue", "/setting/site/list", "Site", "Show,View,Add,Edit,Delete") { SortId = 10 };
            siteList.AddChild(new MenuNode(8211, "站点编辑", "site_edit", "system:site:edit", "/setting/site/edit/:id?", "", "setting/site/edit.vue", "/setting/site/edit/:id?", "Site", "View,Edit,Add") { IsHidden = true, SortId = 10 });
            siteConfig.AddChild(siteList);

            var channelList = new MenuNode(822, "频道管理", "channel_list", "system:channel:list", "/setting/channel/list", "", "setting/channel/list.vue", "/setting/channel/list", "Channel", "Show,View,Add,Edit,Delete") { SortId = 20 };
            channelList.AddChild(new MenuNode(8221, "频道编辑", "channel_edit", "system:channel:edit", "/setting/channel/edit/:id?", "", "setting/channel/edit.vue", "/setting/channel/edit/:id?", "Channel", "View,Edit,Add") { IsHidden = true, SortId = 10 });
            siteConfig.AddChild(channelList);

            var frontMenu = new MenuNode(824, "前台菜单", "sys_menu_frontend", "system:frontmenu:list", "/setting/menu/list", "", "setting/menu/list.vue", "/setting/menu/list", "SiteMenu", "Show,View,Add,Edit,Delete") { SortId = 40 };
            frontMenu.AddChild(new MenuNode(8241, "菜单编辑", "sys_menu_frontend_edit", "system:frontmenu:edit", "/setting/menu/edit/:id?", "", "setting/menu/edit.vue", "/setting/menu/edit/:id?", "SiteMenu", "View,Edit,Add") { IsHidden = true, SortId = 10 });
            siteConfig.AddChild(frontMenu);
            
            root.AddChild(siteConfig);

            var features = new MenuNode(830, "接口集成", "feature_root", "system:feature:view", "", "", "ParentView", "", "Plugin", "Show")
            {
                SortId = 30, IsSystem = true
            };
            var payment = new MenuNode(831, "支付方式", "payment", "system:payment:list", "/setting/payment/list", "", "setting/payment/list.vue", "/setting/payment/list", "Payment", "Show,View,Add,Edit,Delete") { SortId = 20 };
            payment.AddChild(new MenuNode(8311, "支付编辑", "payment_edit", "system:payment:edit", "/setting/payment/edit/:id?", "", "setting/payment/edit.vue", "/setting/payment/edit/:id?", "Payment", "View,Edit,Add") { IsHidden = true, SortId = 10 });
            features.AddChild(payment);

            var oauth = new MenuNode(832, "授权管理", "oauth", "system:oauth:list", "/setting/oauth/list", "", "setting/oauth/list.vue", "/setting/oauth/list", "OAuth", "Show,View,Add,Edit,Delete") { SortId = 40 };
            oauth.AddChild(new MenuNode(8321, "授权编辑", "oauth_edit", "system:oauth:edit", "/setting/oauth/edit/:id?", "", "setting/oauth/edit.vue", "/setting/oauth/edit/:id?", "OAuth", "View,Edit,Add") { IsHidden = true, SortId = 10 });
            features.AddChild(oauth);
            
            root.AddChild(features);

            root.AddChild(new MenuNode(860, "任务中心", "jobs", "system:jobs:list", "/setting/jobs/list", "", "setting/jobs/list.vue", "/setting/jobs/list", "Job", "Show,View,Edit,Add,Delete") { SortId = 60 });
            root.AddChild(new MenuNode(861, "文件资产", "file_list", "system:file:list", "/setting/file/list", "", "setting/file/list.vue", "/setting/file/list", "FileAsset", "Show,View,Delete") { SortId = 61 });
            root.AddChild(new MenuNode(862, "OpenAPI", "sys_app", "system:app:list", "/setting/app/list", "", "setting/app/list.vue", "/setting/app/list", "SysApp", "Show,View,Add,Edit,Delete") { SortId = 62 });
            var area = new MenuNode(863, "地区管理", "area", "system:area:list", "/setting/area/list", "", "setting/area/list.vue", "/setting/area/list", "Area", "Show,View,Add,Edit,Delete") { SortId = 63 };
            area.AddChild(new MenuNode(8631, "地区编辑", "area_edit", "system:area:edit", "/setting/area/edit/:id?", "", "setting/area/edit.vue", "/setting/area/edit/:id?", "Area", "View,Edit,Add") { IsHidden = true, SortId = 10 });
            root.AddChild(area);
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
