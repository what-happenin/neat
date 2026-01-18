using System.Collections.Generic;
using Common.Constants;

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
                new MenuNode(100, "首页", "home_root", "system:home:view", "/", "iconfont icon-home", "home/index.vue", "/", "Home", "show") 
                { 
                    SortId = 10, IsSystem = true 
                }
            };
        }

        private static List<MenuNode> GetContentMenus()
        {
            var root = new MenuNode(200, "内容管理", "content_root", Permissions.Content.Root, "", "iconfont icon-list-txt", "home/index.vue", "", "Article", "show")
            {
                SortId = 20, IsSystem = true
            };

            // News (Channel 1)
            var news = new MenuNode(210, "新闻资讯", "news_root", Permissions.Article.News.View, "", "", "ParentView", "", "News", "show") { SortId = 10 };
            
            var newsList = new MenuNode(211, "内容列表", "news_list", Permissions.Article.News.View, "/article/list/1", "", "article/list.vue", "/article/list/:channelId", "News", "show,view,add,edit,delete,audit") { SortId = 10 };
            newsList.AddChild(new MenuNode(2111, "内容编辑", "news_edit", Permissions.Article.News.Edit, "/article/edit/1/:id?", "", "article/edit.vue", "/article/edit/:channelId/:id?", "News", "view,edit,add") { IsHidden = true, SortId = 10 });
            news.AddChild(newsList);

            var newsCat = new MenuNode(212, "栏目类别", "news_cat", Permissions.Article.News.Category.View, "/article/category/list/1", "", "article/category/list.vue", "/article/category/list/:channelId", "NewsCategory", "show,view,add,edit,delete") { SortId = 20 };
            newsCat.AddChild(new MenuNode(2121, "类别编辑", "news_cat_edit", Permissions.Article.News.Category.Edit, "/article/category/edit/1/:id?", "", "article/category/edit.vue", "/article/category/edit/:channelId/:id?", "NewsCategory", "view,edit,add") { IsHidden = true, SortId = 10 });
            news.AddChild(newsCat);

            var newsLabel = new MenuNode(213, "标签管理", "news_label", Permissions.Article.News.Label.View, "/article/label/list/1", "", "article/label/list.vue", "/article/label/list/:channelId", "NewsLabel", "show,view,add,edit,delete") { SortId = 30 };
            newsLabel.AddChild(new MenuNode(2131, "标签编辑", "news_label_edit", Permissions.Article.News.Label.Edit, "/article/label/edit/1/:id?", "", "article/label/edit.vue", "/article/label/edit/:channelId/:id?", "NewsLabel", "view,edit,add") { IsHidden = true, SortId = 10 });
            news.AddChild(newsLabel);

            news.AddChild(new MenuNode(214, "评论管理", "news_comment", Permissions.Article.News.Comment.View, "/article/comment/list/1", "", "article/comment/list.vue", "/article/comment/list/:channelId", "NewsComment", "show,view,delete,audit") { SortId = 40 });

            var newsContribute = new MenuNode(215, "投稿管理", "news_contribute", Permissions.Article.News.Contribute.View, "/article/contribute/list/1", "", "article/contribute/list.vue", "/article/contribute/list/:channelId", "NewsContribute", "show,view,edit,delete,audit") { SortId = 50 };
            newsContribute.AddChild(new MenuNode(2151, "投稿编辑", "news_contribute_edit", Permissions.Article.News.Contribute.Edit, "/article/contribute/edit/1/:id?", "", "article/contribute/edit.vue", "/article/contribute/edit/:channelId/:id?", "NewsContribute", "view,edit") { IsHidden = true, SortId = 10 });
            news.AddChild(newsContribute);
            
            root.AddChild(news);

            // Photo (Channel 2)
            var photo = new MenuNode(220, "图片分享", "photo_root", Permissions.Article.Photo.View, "", "", "ParentView", "", "Photo", "show") { SortId = 20 };
            
            var photoList = new MenuNode(221, "内容列表", "photo_list", Permissions.Article.Photo.View, "/article/list/2", "", "article/list.vue", "/article/list/:channelId", "Photo", "show,view,add,edit,delete,audit") { SortId = 10 };
            photoList.AddChild(new MenuNode(2211, "内容编辑", "photo_edit", Permissions.Article.Photo.Edit, "/article/edit/2/:id?", "", "article/edit.vue", "/article/edit/:channelId/:id?", "Photo", "view,edit,add") { IsHidden = true, SortId = 10 });
            photo.AddChild(photoList);

            var photoCat = new MenuNode(222, "栏目类别", "photo_cat", Permissions.Article.Photo.Category.View, "/article/category/list/2", "", "article/category/list.vue", "/article/category/list/:channelId", "PhotoCategory", "show,view,add,edit,delete") { SortId = 20 };
            photoCat.AddChild(new MenuNode(2221, "类别编辑", "photo_cat_edit", Permissions.Article.Photo.Category.Edit, "/article/category/edit/2/:id?", "", "article/category/edit.vue", "/article/category/edit/:channelId/:id?", "PhotoCategory", "view,edit,add") { IsHidden = true, SortId = 10 });
            photo.AddChild(photoCat);

            var photoLabel = new MenuNode(223, "标签管理", "photo_label", Permissions.Article.Photo.Label.View, "/article/label/list/2", "", "article/label/list.vue", "/article/label/list/:channelId", "PhotoLabel", "show,view,add,edit,delete") { SortId = 30 };
            photoLabel.AddChild(new MenuNode(2231, "标签编辑", "photo_label_edit", Permissions.Article.Photo.Label.Edit, "/article/label/edit/2/:id?", "", "article/label/edit.vue", "/article/label/edit/:channelId/:id?", "PhotoLabel", "view,edit,add") { IsHidden = true, SortId = 10 });
            photo.AddChild(photoLabel);

            photo.AddChild(new MenuNode(224, "评论管理", "photo_comment", Permissions.Article.Photo.Comment.View, "/article/comment/list/2", "", "article/comment/list.vue", "/article/comment/list/:channelId", "PhotoComment", "show,view,delete,audit") { SortId = 40 });

            var photoContribute = new MenuNode(225, "投稿管理", "photo_contribute", Permissions.Article.Photo.Contribute.View, "/article/contribute/list/2", "", "article/contribute/list.vue", "/article/contribute/list/:channelId", "PhotoContribute", "show,view,edit,delete,audit") { SortId = 50 };
            photoContribute.AddChild(new MenuNode(2251, "投稿编辑", "photo_contribute_edit", Permissions.Article.Photo.Contribute.Edit, "/article/contribute/edit/2/:id?", "", "article/contribute/edit.vue", "/article/contribute/edit/:channelId/:id?", "PhotoContribute", "view,edit") { IsHidden = true, SortId = 10 });
            photo.AddChild(photoContribute);
            
            root.AddChild(photo);

            // Video (Channel 3)
            var video = new MenuNode(230, "视频中心", "video_root", Permissions.Article.Video.View, "", "", "ParentView", "", "Video", "show") { SortId = 30 };
            
            var videoList = new MenuNode(231, "内容列表", "video_list", Permissions.Article.Video.View, "/article/list/3", "", "article/list.vue", "/article/list/:channelId", "Video", "show,view,add,edit,delete,audit") { SortId = 10 };
            videoList.AddChild(new MenuNode(2311, "内容编辑", "video_edit", Permissions.Article.Video.Edit, "/article/edit/3/:id?", "", "article/edit.vue", "/article/edit/:channelId/:id?", "Video", "view,edit,add") { IsHidden = true, SortId = 10 });
            video.AddChild(videoList);

            var videoCat = new MenuNode(232, "栏目类别", "video_cat", Permissions.Article.Video.Category.View, "/article/category/list/3", "", "article/category/list.vue", "/article/category/list/:channelId", "VideoCategory", "show,view,add,edit,delete") { SortId = 20 };
            videoCat.AddChild(new MenuNode(2321, "类别编辑", "video_cat_edit", Permissions.Article.Video.Category.Edit, "/article/category/edit/3/:id?", "", "article/category/edit.vue", "/article/category/edit/:channelId/:id?", "VideoCategory", "view,edit,add") { IsHidden = true, SortId = 10 });
            video.AddChild(videoCat);

            var videoLabel = new MenuNode(233, "标签管理", "video_label", Permissions.Article.Video.Label.View, "/article/label/list/3", "", "article/label/list.vue", "/article/label/list/:channelId", "VideoLabel", "show,view,add,edit,delete") { SortId = 30 };
            videoLabel.AddChild(new MenuNode(2331, "标签编辑", "video_label_edit", Permissions.Article.Video.Label.Edit, "/article/label/edit/3/:id?", "", "article/label/edit.vue", "/article/label/edit/:channelId/:id?", "VideoLabel", "view,edit,add") { IsHidden = true, SortId = 10 });
            video.AddChild(videoLabel);

            video.AddChild(new MenuNode(234, "评论管理", "video_comment", Permissions.Article.Video.Comment.View, "/article/comment/list/3", "", "article/comment/list.vue", "/article/comment/list/:channelId", "VideoComment", "show,view,delete,audit") { SortId = 40 });

            var videoContribute = new MenuNode(235, "投稿管理", "video_contribute", Permissions.Article.Video.Contribute.View, "/article/contribute/list/3", "", "article/contribute/list.vue", "/article/contribute/list/:channelId", "VideoContribute", "show,view,edit,delete,audit") { SortId = 50 };
            videoContribute.AddChild(new MenuNode(2351, "投稿编辑", "video_contribute_edit", Permissions.Article.Video.Contribute.Edit, "/article/contribute/edit/3/:id?", "", "article/contribute/edit.vue", "/article/contribute/edit/:channelId/:id?", "VideoContribute", "view,edit") { IsHidden = true, SortId = 10 });
            video.AddChild(videoContribute);
            
            root.AddChild(video);

            // Download (Channel 4)
            var down = new MenuNode(240, "资源下载", "down_root", Permissions.Article.Down.View, "", "", "ParentView", "", "Down", "show") { SortId = 40 };
            
            var downList = new MenuNode(241, "内容列表", "down_list", Permissions.Article.Down.View, "/article/list/4", "", "article/list.vue", "/article/list/:channelId", "Down", "show,view,add,edit,delete,audit") { SortId = 10 };
            downList.AddChild(new MenuNode(2411, "内容编辑", "down_edit", Permissions.Article.Down.Edit, "/article/edit/4/:id?", "", "article/edit.vue", "/article/edit/:channelId/:id?", "Down", "view,edit,add") { IsHidden = true, SortId = 10 });
            down.AddChild(downList);

            var downCat = new MenuNode(242, "栏目类别", "down_cat", Permissions.Article.Down.Category.View, "/article/category/list/4", "", "article/category/list.vue", "/article/category/list/:channelId", "DownCategory", "show,view,add,edit,delete") { SortId = 20 };
            downCat.AddChild(new MenuNode(2421, "类别编辑", "down_cat_edit", Permissions.Article.Down.Category.Edit, "/article/category/edit/4/:id?", "", "article/category/edit.vue", "/article/category/edit/:channelId/:id?", "DownCategory", "view,edit,add") { IsHidden = true, SortId = 10 });
            down.AddChild(downCat);

            var downLabel = new MenuNode(243, "标签管理", "down_label", Permissions.Article.Down.Label.View, "/article/label/list/4", "", "article/label/list.vue", "/article/label/list/:channelId", "DownLabel", "show,view,add,edit,delete") { SortId = 30 };
            downLabel.AddChild(new MenuNode(2431, "标签编辑", "down_label_edit", Permissions.Article.Down.Label.Edit, "/article/label/edit/4/:id?", "", "article/label/edit.vue", "/article/label/edit/:channelId/:id?", "DownLabel", "view,edit,add") { IsHidden = true, SortId = 10 });
            down.AddChild(downLabel);

            down.AddChild(new MenuNode(244, "评论管理", "down_comment", Permissions.Article.Down.Comment.View, "/article/comment/list/4", "", "article/comment/list.vue", "/article/comment/list/:channelId", "DownComment", "show,view,delete,audit") { SortId = 40 });

            var downContribute = new MenuNode(245, "投稿管理", "down_contribute", Permissions.Article.Down.Contribute.View, "/article/contribute/list/4", "", "article/contribute/list.vue", "/article/contribute/list/:channelId", "DownContribute", "show,view,edit,delete,audit") { SortId = 50 };
            downContribute.AddChild(new MenuNode(2451, "投稿编辑", "down_contribute_edit", Permissions.Article.Down.Contribute.Edit, "/article/contribute/edit/4/:id?", "", "article/contribute/edit.vue", "/article/contribute/edit/:channelId/:id?", "DownContribute", "view,edit") { IsHidden = true, SortId = 10 });
            down.AddChild(downContribute);
            
            root.AddChild(down);

            return new List<MenuNode> { root };
        }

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

        private static List<MenuNode> GetLearningMenus()
        {
            var root = new MenuNode(400, "在线学习", "learning_root", Permissions.Learning.Root, "", "iconfont icon-list-txt", "home/index.vue", "", "Learning", "show")
            {
                SortId = 40, IsSystem = false
            };

            root.AddChild(new MenuNode(410, "课程管理", "course_manage", Permissions.Learning.Course.View, "/learning/course/list", "", "learning/course/list.vue", "/learning/course/list", "Course", "show,view,add,edit,audit,delete") { SortId = 10 });
            root.AddChild(new MenuNode(420, "课程分类", "course_cat", Permissions.Learning.Category.View, "/learning/category/list", "", "learning/category/list.vue", "/learning/category/list", "CourseCategory", "show,view,add,edit,delete") { SortId = 20 });
            root.AddChild(new MenuNode(430, "资源管理", "course_resource", Permissions.Learning.Resource.View, "/learning/resource/list", "", "learning/resource/list.vue", "/learning/resource/list", "Resource", "show,view,add,edit,delete") { SortId = 30 });
            root.AddChild(new MenuNode(440, "内容管理", "course_content", Permissions.Learning.Content.View, "/learning/content/list", "", "learning/content/list.vue", "/learning/content/list", "Content", "show,view,add,edit,delete") { SortId = 40 });
            root.AddChild(new MenuNode(450, "章节管理", "course_chapter", Permissions.Learning.Chapter.View, "/learning/chapter/list", "", "learning/chapter/list.vue", "/learning/chapter/list", "Chapter", "show,view,add,edit,delete") { SortId = 50 });

            return new List<MenuNode> { root };
        }

        private static List<MenuNode> GetAssessmentMenus()
        {
            var root = new MenuNode(500, "测评中心", "testing_root", Permissions.Testing.Root, "", "iconfont icon-order-full", "home/index.vue", "", "Testing", "show")
            {
                SortId = 50, IsSystem = false
            };

            root.AddChild(new MenuNode(510, "题库管理", "question_bank", Permissions.Testing.Question.View, "/testing/question/list", "", "testing/question/list.vue", "/testing/question/list", "Question", "show,view,add,edit,audit,delete") { SortId = 10 });
            root.AddChild(new MenuNode(515, "题库分类", "question_cat", Permissions.Testing.Category.View, "/testing/question/category/list", "", "testing/category/list.vue", "/testing/question/category/list", "QuestionCategory", "show,view,add,edit,delete") { SortId = 15 });
            root.AddChild(new MenuNode(520, "试卷管理", "paper_manage", Permissions.Testing.Paper.View, "/testing/paper/list", "", "testing/paper/list.vue", "/testing/paper/list", "TestPaper", "show,view,add,edit,audit,delete") { SortId = 20 });
            root.AddChild(new MenuNode(530, "测验管理", "quiz_manage", Permissions.Testing.Quiz.View, "/testing/quiz/list", "", "testing/quiz/list.vue", "/testing/quiz/list", "Quiz", "show,view,add,edit,delete") { SortId = 30 });
            root.AddChild(new MenuNode(540, "答卷记录", "answer_sheet", Permissions.Testing.AnswerSheet.View, "/testing/answersheet/list", "", "testing/answersheet/list.vue", "/testing/answersheet/list", "AnswerSheet", "show,view,delete") { SortId = 40 });

            return new List<MenuNode> { root };
        }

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

        private static List<MenuNode> GetMemberMenus()
        {
            var root = new MenuNode(700, "会员管理", "member_root", Permissions.Member.Root, "", "iconfont icon-user-full", "home/index.vue", "", "Member", "show")
            {
                SortId = 70, IsSystem = true
            };

            var member = new MenuNode(710, "会员管理", "member_manage", Permissions.Member.Manage.View, "", "", "ParentView", "", "Member", "show") { SortId = 10 };
            
            var memberList = new MenuNode(711, "会员列表", "member_list", Permissions.Member.MemberInfo.View, "/member/list", "", "member/list.vue", "/member/list", "Member", "show,view,add,edit,audit,delete") { SortId = 10 };
            memberList.AddChild(new MenuNode(7111, "会员编辑", "member_edit", Permissions.Member.MemberInfo.Edit, "/member/edit/:id?", "", "member/edit.vue", "/member/edit/:id?", "Member", "view,edit,add") { IsHidden = true, SortId = 10 });
            member.AddChild(memberList);

            member.AddChild(new MenuNode(712, "会员审核", "member_audit", Permissions.Member.MemberInfo.Audit, "/member/audit", "", "member/audit.vue", "/member/audit", "Member", "show,view,audit") { SortId = 20 });
            
            var memberGroup = new MenuNode(713, "会员组别", "member_group", Permissions.Member.Group.View, "/member/group/list", "", "member/group/list.vue", "/member/group/list", "MemberGroup", "show,view,add,edit,delete") { SortId = 30 };
            memberGroup.AddChild(new MenuNode(7131, "组别编辑", "member_group_edit", Permissions.Member.Group.Edit, "/member/group/edit/:id?", "", "member/group/edit.vue", "/member/group/edit/:id?", "MemberGroup", "view,edit,add") { IsHidden = true, SortId = 10 });
            member.AddChild(memberGroup);
            
            root.AddChild(member);

            var log = new MenuNode(720, "会员日志", "member_log", Permissions.Member.Log.View, "", "", "ParentView", "", "Member", "show") { SortId = 20 };
            
            var memberMsg = new MenuNode(721, "站内消息", "member_msg", Permissions.Member.Message.View, "/member/message/list", "", "member/message/list.vue", "/member/message/list", "MemberMessage", "show,view,add,delete") { SortId = 10 };
            // Separate Add/Edit routes for permission control
            memberMsg.AddChild(new MenuNode(7212, "消息新增", "member_msg_add", Permissions.Member.Message.Add, "/member/message/edit", "", "member/message/edit.vue", "/member/message/edit", "MemberMessage", "add") { IsHidden = true, SortId = 5 });
            memberMsg.AddChild(new MenuNode(7211, "消息编辑", "member_msg_edit", Permissions.Member.Message.Edit, "/member/message/edit/:id", "", "member/message/edit.vue", "/member/message/edit/:id", "MemberMessage", "view,edit") { IsHidden = true, SortId = 10 });
            log.AddChild(memberMsg);
            
            var memberRecharge = new MenuNode(722, "充值记录", "member_recharge", Permissions.Member.Recharge.View, "/member/recharge/list", "", "member/recharge/list.vue", "/member/recharge/list", "MemberRecharge", "show,view,add,complete,delete") { SortId = 20 };
            memberRecharge.AddChild(new MenuNode(7221, "充值编辑", "member_recharge_edit", Permissions.Member.Recharge.Add, "/member/recharge/edit/:id?", "", "member/recharge/edit.vue", "/member/recharge/edit/:id?", "MemberRecharge", "view,edit,add") { IsHidden = true, SortId = 10 });
            log.AddChild(memberRecharge);
            
            var memberBalance = new MenuNode(723, "消费记录", "member_balance", Permissions.Member.Balance.View, "/member/balance/list", "", "member/balance/list.vue", "/member/balance/list", "MemberBalance", "show,view,add,delete") { SortId = 30 };
            memberBalance.AddChild(new MenuNode(7231, "消费编辑", "member_balance_edit", Permissions.Member.Balance.Add, "/member/balance/edit/:id?", "", "member/balance/edit.vue", "/member/balance/edit/:id?", "MemberBalance", "view,edit,add") { IsHidden = true, SortId = 10 });
            log.AddChild(memberBalance);
            
            root.AddChild(log);

            var settings = new MenuNode(730, "会员设置", "member_settings", Permissions.Member.Settings.View, "", "", "ParentView", "", "Member", "show") { SortId = 30 };
            settings.AddChild(new MenuNode(731, "参数设置", "member_config", Permissions.Member.Setting.View, "/member/config", "", "member/config.vue", "/member/config", "Setting@MemberConfig", "show,view,edit") { SortId = 10 });
            
            var memberTpl = new MenuNode(732, "消息模板", "member_tpl", Permissions.Member.NotifyTemplate.View, "/member/template/list", "", "member/template/list.vue", "/member/template/list", "NotifyTemplate", "show,view,add,edit,delete") { SortId = 20 };
            memberTpl.AddChild(new MenuNode(7321, "模板编辑", "member_tpl_edit", Permissions.Member.NotifyTemplate.Edit, "/member/template/edit/:id?", "", "member/template/edit.vue", "/member/template/edit/:id?", "NotifyTemplate", "view,edit,add") { IsHidden = true, SortId = 10 });
            settings.AddChild(memberTpl);
            
            root.AddChild(settings);

            var team = new MenuNode(740, "团队管理", "team_root", Permissions.Team.Root, "", "", "ParentView", "", "Team", "show") { SortId = 40 };
            team.AddChild(new MenuNode(741, "团队列表", "team_list", Permissions.Team.TeamInfo.View, "/team/list", "", "team/list.vue", "/team/list", "Team", "show,view,add,edit,delete") { SortId = 10 });
            team.AddChild(new MenuNode(742, "成员管理", "team_member", Permissions.Team.Member.View, "/team/member/list", "", "team/member/list.vue", "/team/member/list", "TeamMember", "show,view,add,edit,delete") { SortId = 20 });
            root.AddChild(team);

            return new List<MenuNode> { root };
        }

        private static List<MenuNode> GetSystemMenus()
        {
            var root = new MenuNode(800, "系统管理", "sys_root", Permissions.System.Root, "", "iconfont icon-setting-full", "home/index.vue", "", "Setting", "show")
            {
                SortId = 80, IsSystem = true
            };

            var identity = new MenuNode(810, "身份管理", "sys_identity", Permissions.System.Identity.View, "", "", "ParentView", "", "Identity", "show") { SortId = 10 };
            var managerList = new MenuNode(812, "管理员", "sys_manager", Permissions.System.User.View, "/manager/list", "", "manager/list.vue", "/manager/list", "Manager", "show,view,add,edit,delete") { SortId = 20 };
            managerList.AddChild(new MenuNode(8121, "管理员编辑", "sys_manager_edit", Permissions.System.User.Edit, "/manager/edit/:id?", "", "manager/edit.vue", "/manager/edit/:id?", "ManagerUser", "show") { IsHidden = true, SortId = 40 });
            identity.AddChild(managerList);

            var role = new MenuNode(813, "角色管理", "sys_role", Permissions.System.Role.View, "/manager/role/list", "", "manager/role/list.vue", "/manager/role/list", "ManagerRole", "show,view,add,edit,delete,auth") { SortId = 30 };
            role.AddChild(new MenuNode(815, "角色授权", "sys_role_auth", Permissions.System.Role.Auth, "/manager/role/authorize/:id", "", "manager/role/authorize.vue", "/manager/role/authorize/:id", "ManagerRole", "view,edit") { IsHidden = true, SortId = 10 });
            identity.AddChild(role);
            identity.AddChild(new MenuNode(811, "组织架构", "sys_org", Permissions.System.Org.View, "/manager/org/list", "", "manager/org/index.vue", "/manager/org/list", "SysOrg", "show,view,add,edit,delete") { SortId = 40 });
            identity.AddChild(new MenuNode(814, "后台菜单", "sys_menu_backend", Permissions.System.Menu.View, "/manager/menu/list", "", "manager/menu/list.vue", "/manager/menu/list", "ManagerMenu", "show,view,add,edit,delete") { SortId = 50 });
            root.AddChild(identity);

            var siteConfig = new MenuNode(820, "站点配置", "site_config", Permissions.System.Site.Config, "", "", "ParentView", "", "SiteConfig", "show") { SortId = 20 };
            var siteList = new MenuNode(821, "站点列表", "site_list", Permissions.System.Site.View, "/setting/site/list", "", "setting/site/list.vue", "/setting/site/list", "Site", "show,view,add,edit,delete") { SortId = 10 };
            siteList.AddChild(new MenuNode(8211, "站点编辑", "site_edit", Permissions.System.Site.Edit, "/setting/site/edit/:id?", "", "setting/site/edit.vue", "/setting/site/edit/:id?", "Site", "view,edit,add") { IsHidden = true, SortId = 10 });
            siteConfig.AddChild(siteList);

            var channelList = new MenuNode(822, "频道管理", "channel_list", Permissions.System.Channel.View, "/setting/channel/list", "", "setting/channel/list.vue", "/setting/channel/list", "Channel", "show,view,add,edit,delete") { SortId = 20 };
            channelList.AddChild(new MenuNode(8221, "频道编辑", "channel_edit", Permissions.System.Channel.Edit, "/setting/channel/edit/:id?", "", "setting/channel/edit.vue", "/setting/channel/edit/:id?", "Channel", "view,edit,add") { IsHidden = true, SortId = 10 });
            siteConfig.AddChild(channelList);

            var frontMenu = new MenuNode(824, "前台菜单", "sys_menu_frontend", Permissions.System.SiteMenu.View, "/setting/menu/list", "", "setting/menu/list.vue", "/setting/menu/list", "SiteMenu", "show,view,add,edit,delete") { SortId = 40 };
            frontMenu.AddChild(new MenuNode(8241, "菜单编辑", "sys_menu_frontend_edit", Permissions.System.SiteMenu.Edit, "/setting/menu/edit/:id?", "", "setting/menu/edit.vue", "/setting/menu/edit/:id?", "SiteMenu", "view,edit,add") { IsHidden = true, SortId = 10 });
            siteConfig.AddChild(frontMenu);
            
            root.AddChild(siteConfig);

            var features = new MenuNode(830, "接口集成", "feature_root", Permissions.System.Feature.View, "", "", "ParentView", "", "Plugin", "show")
            {
                SortId = 30, IsSystem = true
            };
            var payment = new MenuNode(831, "支付方式", "payment", Permissions.System.Payment.View, "/setting/payment/list", "", "setting/payment/list.vue", "/setting/payment/list", "Payment", "show,view,add,edit,delete") { SortId = 20 };
            payment.AddChild(new MenuNode(8311, "支付编辑", "payment_edit", Permissions.System.Payment.Edit, "/setting/payment/edit/:id?", "", "setting/payment/edit.vue", "/setting/payment/edit/:id?", "Payment", "view,edit,add") { IsHidden = true, SortId = 10 });
            // Add Payee (SitePayment) - 接入商配置
            payment.AddChild(new MenuNode(8312, "接入配置", "payment_site", Permissions.System.Payment.View, "/setting/payee/list", "", "setting/payee/list.vue", "/setting/payee/list", "Payment", "show,view,add,edit,delete") { IsHidden = true, SortId = 20 });
            payment.AddChild(new MenuNode(8313, "接入编辑", "payment_site_edit", Permissions.System.Payment.Edit, "/setting/payee/edit/:id?", "", "setting/payee/edit.vue", "/setting/payee/edit/:id?", "Payment", "view,edit,add") { IsHidden = true, SortId = 21 });
            features.AddChild(payment);

            var oauth = new MenuNode(832, "授权管理", "oauth", Permissions.System.OAuth.View, "/setting/oauth/list", "", "setting/oauth/list.vue", "/setting/oauth/list", "OAuth", "show,view,add,edit,delete") { SortId = 40 };
            oauth.AddChild(new MenuNode(8321, "授权编辑", "oauth_edit", Permissions.System.OAuth.Edit, "/setting/oauth/edit/:id?", "", "setting/oauth/edit.vue", "/setting/oauth/edit/:id?", "OAuth", "view,edit,add") { IsHidden = true, SortId = 10 });
            features.AddChild(oauth);
            
            // Add OAuth Login Records
            features.AddChild(new MenuNode(834, "授权记录", "oauth_login", Permissions.System.OAuth.View, "/setting/oauth/login", "", "setting/oauth/login.vue", "/setting/oauth/login", "OAuth", "show,view,delete") { SortId = 45 });
            
            root.AddChild(features);

            root.AddChild(new MenuNode(860, "任务中心", "jobs", Permissions.System.Jobs.View, "/setting/jobs/list", "", "setting/jobs/list.vue", "/setting/jobs/list", "Job", "show,view,edit,add,delete") { SortId = 60 });
            root.AddChild(new MenuNode(861, "文件资产", "file_list", Permissions.System.FileAsset.View, "/setting/file/list", "", "setting/file/list.vue", "/setting/file/list", "FileAsset", "show,view,delete") { SortId = 61 });
            root.AddChild(new MenuNode(862, "OpenAPI", "sys_app", Permissions.System.OpenApi.View, "/setting/app/list", "", "setting/app/list.vue", "/setting/app/list", "SysApp", "show,view,add,edit,delete") { SortId = 62 });
            var area = new MenuNode(863, "地区管理", "area", Permissions.System.Area.View, "/setting/area/list", "", "setting/area/list.vue", "/setting/area/list", "Area", "show,view,add,edit,delete") { SortId = 63 };
            area.AddChild(new MenuNode(8631, "地区编辑", "area_edit", Permissions.System.Area.Edit, "/setting/area/edit/:id?", "", "setting/area/edit.vue", "/setting/area/edit/:id?", "Area", "view,edit,add") { IsHidden = true, SortId = 10 });
            root.AddChild(area);
            root.AddChild(new MenuNode(864, "审计日志", "sys_log", Permissions.System.Log.View, "/manager/log/list", "", "manager/log/list.vue", "/manager/log/list", "ManagerLog", "show,view,delete") { SortId = 64 });
            
            root.AddChild(new MenuNode(880, "系统设置", "sys_config", Permissions.System.Setting.View, "/setting/config", "", "setting/config.vue", "/setting/config", "Setting@SysConfig", "show,view,edit") { SortId = 70 });

            root.AddChild(new MenuNode(870, "开发者工具", "devtool", Permissions.System.DevTool.View, "", "", "ParentView", "", "DevTool", "show")
            {
                SortId = 80, IsSystem = true,
                Children = new List<MenuNode>
                {
                    new MenuNode(871, "组件库", "devtool_components", "system:devtool:components", "/devtool/components", "", "devtool/components.vue", "/devtool/components", "DevTool", "show"),
                    new MenuNode(872, "接口文档", "devtool_swagger", "system:devtool:swagger", "/devtool/swagger", "", "devtool/swagger.vue", "/devtool/swagger", "DevTool", "show"),
                    new MenuNode(873, "任务调度", "devtool_hangfire", "system:devtool:hangfire", "/devtool/hangfire", "", "devtool/hangfire.vue", "/devtool/hangfire", "DevTool", "show"),
                }
            });

            return new List<MenuNode> { root };
        }
    }
}
