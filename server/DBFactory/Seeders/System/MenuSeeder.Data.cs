using System.Collections.Generic;
using Model.Entities.Manager;

namespace DBFactory.Seeders.System
{
    public partial class MenuSeeder
    {
        /// <summary>
        /// 获取所有后台菜单数据
        /// 遵循模块化原则，将不同模块的菜单分开定义，便于裁剪
        /// </summary>
        private static List<ManagerMenus> Menus
        {
            get
            {
                var list = new List<ManagerMenus>();
                list.AddRange(GetHomeMenus());      // 1. 首页 (100)
                list.AddRange(GetContentMenus());   // 2. 内容管理 (200+)
                list.AddRange(GetAppMenus());       // 3. 应用管理 (300+)
                list.AddRange(GetLearningMenus());  // 4. 在线学习 (400+)
                list.AddRange(GetAssessmentMenus());// 5. 测评中心 (500+)
                list.AddRange(GetDataMenus());      // 6. 数据整理 (600+)
                list.AddRange(GetMemberMenus());    // 7. 会员管理 (700+)
                list.AddRange(GetSystemMenus());    // 8. 系统管理 (800+)
                return list;
            }
        }

        /// <summary>
        /// 1. 首页 (Home)
        /// ID Range: 100 - 199
        /// </summary>
        private static List<ManagerMenus> GetHomeMenus()
        {
            return new List<ManagerMenus>
            {
                new ManagerMenus { Id = 100, ParentId = 0, ChannelId = 0, Name = "home_root", Title = "首页", SubTitle = "首页", IconUrl = "iconfont icon-home", SortId = 10, Status = 0, IsSystem = 1, Remark = "系统首页", LinkUrl = "/", Controller = "Home", Resource = "Show" }
            };
        }

        /// <summary>
        /// 2. 内容管理模块 (CMS)
        /// ID Range: 200 - 299
        /// </summary>
        private static List<ManagerMenus> GetContentMenus()
        {
            return new List<ManagerMenus>
            {
                // Root
                new ManagerMenus { Id = 200, ParentId = 0, ChannelId = 0, Name = "content_root", Title = "内容管理", SubTitle = "内容", IconUrl = "iconfont icon-list-txt", SortId = 20, Status = 0, IsSystem = 1, Remark = "CMS内容管理", Controller = "Article", Resource = "Show" },

                // News
                new ManagerMenus { Id = 210, ParentId = 200, ChannelId = 1, Name = "news_root", Title = "新闻资讯", SortId = 10, Controller = "Article@1", Resource = "Show" },
                new ManagerMenus { Id = 211, ParentId = 210, ChannelId = 1, Name = "news_list", Title = "内容列表", LinkUrl = "/article/list", SortId = 10, Controller = "Article@1", Resource = "Show,View,Add,Edit,Audit,Delete" },
                new ManagerMenus { Id = 212, ParentId = 210, ChannelId = 1, Name = "news_cat", Title = "栏目类别", LinkUrl = "/article/category/list", SortId = 20, Controller = "ArticleCategory@1", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 213, ParentId = 210, ChannelId = 1, Name = "news_label", Title = "标签管理", LinkUrl = "/article/label/list", SortId = 30, Controller = "ArticleLabel@1", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 214, ParentId = 210, ChannelId = 1, Name = "news_comment", Title = "评论管理", LinkUrl = "/article/comment/list", SortId = 40, Controller = "ArticleComment@1", Resource = "Show,View,Edit,Audit,Delete" },
                new ManagerMenus { Id = 215, ParentId = 210, ChannelId = 1, Name = "news_contribute", Title = "投稿管理", LinkUrl = "/article/contribute/list", SortId = 50, Controller = "ArticleContribute@1", Resource = "Show,View,Add,Edit,Audit,Delete" },
                
                // Photo
                new ManagerMenus { Id = 220, ParentId = 200, ChannelId = 2, Name = "photo_root", Title = "图片分享", SortId = 20, Controller = "Article@2", Resource = "Show" },
                new ManagerMenus { Id = 221, ParentId = 220, ChannelId = 2, Name = "photo_list", Title = "内容列表", LinkUrl = "/article/list", SortId = 10, Controller = "Article@2", Resource = "Show,View,Add,Edit,Audit,Delete" },
                new ManagerMenus { Id = 222, ParentId = 220, ChannelId = 2, Name = "photo_cat", Title = "栏目类别", LinkUrl = "/article/category/list", SortId = 20, Controller = "ArticleCategory@2", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 223, ParentId = 220, ChannelId = 2, Name = "photo_label", Title = "标签管理", LinkUrl = "/article/label/list", SortId = 30, Controller = "ArticleLabel@2", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 224, ParentId = 220, ChannelId = 2, Name = "photo_comment", Title = "评论管理", LinkUrl = "/article/comment/list", SortId = 40, Controller = "ArticleComment@2", Resource = "Show,View,Edit,Audit,Delete" },
                new ManagerMenus { Id = 225, ParentId = 220, ChannelId = 2, Name = "photo_contribute", Title = "投稿管理", LinkUrl = "/article/contribute/list", SortId = 50, Controller = "ArticleContribute@2", Resource = "Show,View,Add,Edit,Audit,Delete" },

                // Video
                new ManagerMenus { Id = 230, ParentId = 200, ChannelId = 3, Name = "video_root", Title = "视频中心", SortId = 30, Controller = "Article@3", Resource = "Show" },
                new ManagerMenus { Id = 231, ParentId = 230, ChannelId = 3, Name = "video_list", Title = "内容列表", LinkUrl = "/article/list", SortId = 10, Controller = "Article@3", Resource = "Show,View,Add,Edit,Audit,Delete" },
                new ManagerMenus { Id = 232, ParentId = 230, ChannelId = 3, Name = "video_cat", Title = "栏目类别", LinkUrl = "/article/category/list", SortId = 20, Controller = "ArticleCategory@3", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 233, ParentId = 230, ChannelId = 3, Name = "video_label", Title = "标签管理", LinkUrl = "/article/label/list", SortId = 30, Controller = "ArticleLabel@3", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 234, ParentId = 230, ChannelId = 3, Name = "video_comment", Title = "评论管理", LinkUrl = "/article/comment/list", SortId = 40, Controller = "ArticleComment@3", Resource = "Show,View,Edit,Audit,Delete" },
                new ManagerMenus { Id = 235, ParentId = 230, ChannelId = 3, Name = "video_contribute", Title = "投稿管理", LinkUrl = "/article/contribute/list", SortId = 50, Controller = "ArticleContribute@3", Resource = "Show,View,Add,Edit,Audit,Delete" },

                // Download
                new ManagerMenus { Id = 240, ParentId = 200, ChannelId = 4, Name = "down_root", Title = "资源下载", SortId = 40, Controller = "Article@4", Resource = "Show" },
                new ManagerMenus { Id = 241, ParentId = 240, ChannelId = 4, Name = "down_list", Title = "内容列表", LinkUrl = "/article/list", SortId = 10, Controller = "Article@4", Resource = "Show,View,Add,Edit,Audit,Delete" },
                new ManagerMenus { Id = 242, ParentId = 240, ChannelId = 4, Name = "down_cat", Title = "栏目类别", LinkUrl = "/article/category/list", SortId = 20, Controller = "ArticleCategory@4", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 243, ParentId = 240, ChannelId = 4, Name = "down_label", Title = "标签管理", LinkUrl = "/article/label/list", SortId = 30, Controller = "ArticleLabel@4", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 244, ParentId = 240, ChannelId = 4, Name = "down_comment", Title = "评论管理", LinkUrl = "/article/comment/list", SortId = 40, Controller = "ArticleComment@4", Resource = "Show,View,Edit,Audit,Delete" },
                new ManagerMenus { Id = 245, ParentId = 240, ChannelId = 4, Name = "down_contribute", Title = "投稿管理", LinkUrl = "/article/contribute/list", SortId = 50, Controller = "ArticleContribute@4", Resource = "Show,View,Add,Edit,Audit,Delete" },
            };
        }

        /// <summary>
        /// 3. 应用管理模块 (App Management) - 原站点运营
        /// ID Range: 300 - 399
        /// </summary>
        private static List<ManagerMenus> GetAppMenus()
        {
            return new List<ManagerMenus>
            {
                // Root
                new ManagerMenus { Id = 300, ParentId = 0, ChannelId = 0, Name = "app_root", Title = "应用管理", SubTitle = "应用", IconUrl = "iconfont icon-plugin-full", SortId = 30, Status = 0, IsSystem = 1, Remark = "应用管理", Controller = "Site", Resource = "Show" },
                
                // 互动反馈
                new ManagerMenus { Id = 310, ParentId = 300, ChannelId = 0, Name = "link_root", Title = "友情链接", SortId = 10, Controller = "Link", Resource = "Show" },
                new ManagerMenus { Id = 311, ParentId = 310, ChannelId = 0, Name = "link_list", Title = "链接列表", LinkUrl = "/apply/link/list", SortId = 10, Controller = "Link", Resource = "Show,View,Add,Edit,Audit,Delete" },
                
                new ManagerMenus { Id = 320, ParentId = 300, ChannelId = 0, Name = "feedback_root", Title = "留言反馈", SortId = 20, Controller = "Feedback", Resource = "Show" },
                new ManagerMenus { Id = 321, ParentId = 320, ChannelId = 0, Name = "feedback_list", Title = "留言列表", LinkUrl = "/apply/feedback/list", SortId = 10, Controller = "Feedback", Resource = "Show,View,Add,Edit,Audit,Delete" },
                
                new ManagerMenus { Id = 330, ParentId = 300, ChannelId = 0, Name = "advert_root", Title = "广告管理", SortId = 30, Controller = "Advert", Resource = "Show" },
                new ManagerMenus { Id = 331, ParentId = 330, ChannelId = 0, Name = "advert_pos", Title = "广告位管理", LinkUrl = "/apply/advert/list", SortId = 10, Controller = "Advert", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 332, ParentId = 330, ChannelId = 0, Name = "advert_content", Title = "内容管理", LinkUrl = "/apply/advert/banner/list", SortId = 20, Controller = "AdvertBanner", Resource = "Show,View,Add,Edit,Delete" },
            };
        }

        /// <summary>
        /// 4. 在线学习模块 (Learning)
        /// ID Range: 400 - 499
        /// </summary>
        private static List<ManagerMenus> GetLearningMenus()
        {
            return new List<ManagerMenus>
            {
                // Root
                new ManagerMenus { Id = 400, ParentId = 0, ChannelId = 0, Name = "learning_root", Title = "在线学习", SubTitle = "学习", IconUrl = "iconfont icon-list-txt", SortId = 40, Status = 0, IsSystem = 0, Remark = "在线课程学习", Controller = "Learning", Resource = "Show" },

                // Children
                new ManagerMenus { Id = 410, ParentId = 400, ChannelId = 0, Name = "course_manage", Title = "课程管理", LinkUrl = "/learning/course/list", SortId = 10, Controller = "Course", Resource = "Show,View,Add,Edit,Audit,Delete" },
                new ManagerMenus { Id = 420, ParentId = 400, ChannelId = 0, Name = "course_cat", Title = "课程分类", LinkUrl = "/learning/category/list", SortId = 20, Controller = "CourseCategory", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 430, ParentId = 400, ChannelId = 0, Name = "course_resource", Title = "资源管理", LinkUrl = "/learning/resource/list", SortId = 30, Controller = "Resource", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 440, ParentId = 400, ChannelId = 0, Name = "course_content", Title = "内容管理", LinkUrl = "/learning/content/list", SortId = 40, Controller = "Content", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 450, ParentId = 400, ChannelId = 0, Name = "course_chapter", Title = "章节管理", LinkUrl = "/learning/chapter/list", SortId = 50, Controller = "Chapter", Resource = "Show,View,Add,Edit,Delete" },
            };
        }

        /// <summary>
        /// 5. 测评中心 (Assessment) - 原考试系统
        /// ID Range: 500 - 599
        /// </summary>
        private static List<ManagerMenus> GetAssessmentMenus()
        {
            return new List<ManagerMenus>
            {
                // Root
                new ManagerMenus { Id = 500, ParentId = 0, ChannelId = 0, Name = "testing_root", Title = "测评中心", SubTitle = "测评", IconUrl = "iconfont icon-order-full", SortId = 50, Status = 0, IsSystem = 0, Remark = "在线考试与题库", Controller = "Testing", Resource = "Show" },

                // Children
                new ManagerMenus { Id = 510, ParentId = 500, ChannelId = 0, Name = "question_bank", Title = "题库管理", LinkUrl = "/testing/question/list", SortId = 10, Controller = "Question", Resource = "Show,View,Add,Edit,Audit,Delete" },
                new ManagerMenus { Id = 515, ParentId = 500, ChannelId = 0, Name = "question_cat", Title = "题库分类", LinkUrl = "/testing/question/category/list", SortId = 15, Controller = "QuestionCategory", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 520, ParentId = 500, ChannelId = 0, Name = "paper_manage", Title = "试卷管理", LinkUrl = "/testing/paper/list", SortId = 20, Controller = "TestPaper", Resource = "Show,View,Add,Edit,Audit,Delete" },
                new ManagerMenus { Id = 530, ParentId = 500, ChannelId = 0, Name = "quiz_manage", Title = "测验管理", LinkUrl = "/testing/quiz/list", SortId = 30, Controller = "Quiz", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 540, ParentId = 500, ChannelId = 0, Name = "answer_sheet", Title = "答卷记录", LinkUrl = "/testing/answersheet/list", SortId = 40, Controller = "AnswerSheet", Resource = "Show,View,Delete" },
            };
        }

        /// <summary>
        /// 6. 数据整理模块 (Data Refinement) - 原数据治理
        /// ID Range: 600 - 699
        /// </summary>
        private static List<ManagerMenus> GetDataMenus()
        {
            return new List<ManagerMenus>
            {
                // Root
                new ManagerMenus { Id = 600, ParentId = 0, ChannelId = 0, Name = "dataorg_root", Title = "数据整理", SubTitle = "数据", IconUrl = "iconfont icon-stats-full", SortId = 60, Status = 0, IsSystem = 0, Remark = "数据组织与治理", Controller = "DataOrg", Resource = "Show" },

                // Children
                new ManagerMenus { Id = 610, ParentId = 600, ChannelId = 0, Name = "smart_refine", Title = "智能清洗", LinkUrl = "/dataorg/refine/list", SortId = 10, Controller = "SmartRefine", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 620, ParentId = 600, ChannelId = 0, Name = "template_manage", Title = "模板管理", LinkUrl = "/dataorg/template/list", SortId = 20, Controller = "Template", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 630, ParentId = 600, ChannelId = 0, Name = "template_group", Title = "模板分组", LinkUrl = "/dataorg/template/group/list", SortId = 30, Controller = "TemplateGroup", Resource = "Show,View,Add,Edit,Delete" },
            };
        }

        /// <summary>
        /// 7. 会员管理模块 (Member)
        /// ID Range: 700 - 799
        /// </summary>
        private static List<ManagerMenus> GetMemberMenus()
        {
            return new List<ManagerMenus>
            {
                // Root
                new ManagerMenus { Id = 700, ParentId = 0, ChannelId = 0, Name = "member_root", Title = "会员管理", SubTitle = "会员", IconUrl = "iconfont icon-user-full", SortId = 70, Status = 0, IsSystem = 1, Remark = "会员中心", Controller = "Member", Resource = "Show" },

                // Children
                new ManagerMenus { Id = 710, ParentId = 700, ChannelId = 0, Name = "member_manage", Title = "会员管理", SortId = 10, Controller = "Member", Resource = "Show" },
                new ManagerMenus { Id = 711, ParentId = 710, ChannelId = 0, Name = "member_list", Title = "会员列表", LinkUrl = "/member/list", SortId = 10, Controller = "Member", Resource = "Show,View,Add,Edit,Audit,Delete" },
                new ManagerMenus { Id = 712, ParentId = 710, ChannelId = 0, Name = "member_audit", Title = "会员审核", LinkUrl = "/member/audit", SortId = 20, Controller = "Member", Resource = "Show,View,Audit" },
                new ManagerMenus { Id = 713, ParentId = 710, ChannelId = 0, Name = "member_group", Title = "会员组别", LinkUrl = "/member/group/list", SortId = 30, Controller = "MemberGroup", Resource = "Show,View,Add,Edit,Delete" },

                new ManagerMenus { Id = 720, ParentId = 700, ChannelId = 0, Name = "member_log", Title = "会员日志", SortId = 20, Controller = "Member", Resource = "Show" },
                new ManagerMenus { Id = 721, ParentId = 720, ChannelId = 0, Name = "member_msg", Title = "站内消息", LinkUrl = "/member/message/list", SortId = 10, Controller = "MemberMessage", Resource = "Show,View,Add,Delete" },
                new ManagerMenus { Id = 722, ParentId = 720, ChannelId = 0, Name = "member_recharge", Title = "充值记录", LinkUrl = "/member/recharge/list", SortId = 20, Controller = "MemberRecharge", Resource = "Show,View,Add,Complete,Delete" },
                new ManagerMenus { Id = 723, ParentId = 720, ChannelId = 0, Name = "member_balance", Title = "消费记录", LinkUrl = "/member/balance/list", SortId = 30, Controller = "MemberBalance", Resource = "Show,View,Add,Delete" },
                
                new ManagerMenus { Id = 730, ParentId = 700, ChannelId = 0, Name = "member_settings", Title = "会员设置", SortId = 30, Controller = "Member", Resource = "Show" },
                new ManagerMenus { Id = 731, ParentId = 730, ChannelId = 0, Name = "member_config", Title = "参数设置", LinkUrl = "/member/config", SortId = 10, Controller = "Setting@MemberConfig", Resource = "Show,View,Edit" },
                new ManagerMenus { Id = 732, ParentId = 730, ChannelId = 0, Name = "member_tpl", Title = "消息模板", LinkUrl = "/member/template/list", SortId = 20, Controller = "NotifyTemplate", Resource = "Show,View,Add,Edit,Delete" },

                new ManagerMenus { Id = 740, ParentId = 700, ChannelId = 0, Name = "team_root", Title = "团队管理", SortId = 40, Controller = "Team", Resource = "Show" },
                new ManagerMenus { Id = 741, ParentId = 740, ChannelId = 0, Name = "team_list", Title = "团队列表", LinkUrl = "/team/list", SortId = 10, Controller = "Team", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 742, ParentId = 740, ChannelId = 0, Name = "team_member", Title = "成员管理", LinkUrl = "/team/member/list", SortId = 20, Controller = "TeamMember", Resource = "Show,View,Add,Edit,Delete" },
            };
        }

        /// <summary>
        /// 8. 系统管理模块 (System Management)
        /// ID Range: 800 - 899
        /// </summary>
        private static List<ManagerMenus> GetSystemMenus()
        {
            var list = new List<ManagerMenus>
            {
                // Root
                new ManagerMenus { Id = 800, ParentId = 0, ChannelId = 0, Name = "sys_root", Title = "系统管理", SubTitle = "系统", IconUrl = "iconfont icon-setting-full", SortId = 80, Status = 0, IsSystem = 1, Remark = "系统核心功能", Controller = "Setting", Resource = "Show" },

                // 身份管理 (Identity)
                new ManagerMenus { Id = 810, ParentId = 800, ChannelId = 0, Name = "sys_identity", Title = "身份管理", SortId = 10, Controller = "Identity", Resource = "Show" },
                
                new ManagerMenus { Id = 812, ParentId = 810, ChannelId = 0, Name = "sys_manager", Title = "管理员", LinkUrl = "/manager/list", SortId = 20, Controller = "Manager", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 813, ParentId = 810, ChannelId = 0, Name = "sys_role", Title = "角色管理", LinkUrl = "/manager/role/list", SortId = 30, Controller = "ManagerRole", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 811, ParentId = 810, ChannelId = 0, Name = "sys_org", Title = "组织架构", LinkUrl = "/manager/org/list", SortId = 40, Controller = "SysOrg", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 814, ParentId = 810, ChannelId = 0, Name = "sys_menu_backend", Title = "后台菜单", LinkUrl = "/manager/menu/list", SortId = 50, Controller = "ManagerMenu", Resource = "Show,View,Add,Edit,Delete" },

                // 站点配置 (Site Config) - 原站点运营核心功能
                new ManagerMenus { Id = 820, ParentId = 800, ChannelId = 0, Name = "site_config", Title = "站点配置", SortId = 20, Controller = "SiteConfig", Resource = "Show" },
                new ManagerMenus { Id = 821, ParentId = 820, ChannelId = 0, Name = "site_list", Title = "站点列表", LinkUrl = "/setting/site/list", SortId = 10, Controller = "Site", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 822, ParentId = 820, ChannelId = 0, Name = "channel_list", Title = "频道管理", LinkUrl = "/setting/channel/list", SortId = 20, Controller = "Channel", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 824, ParentId = 820, ChannelId = 0, Name = "sys_menu_frontend", Title = "前台菜单", LinkUrl = "/setting/menu/list", SortId = 40, Controller = "SiteMenu", Resource = "Show,View,Add,Edit,Delete" },

                // 接口集成
                new ManagerMenus { Id = 830, ParentId = 800, ChannelId = 0, Name = "feature_root", Title = "接口集成", SortId = 30, Status = 0, IsSystem = 1, Remark = "扩展功能模块", Controller = "Plugin", Resource = "Show" },
                new ManagerMenus { Id = 831, ParentId = 830, ChannelId = 0, Name = "payment", Title = "支付方式", LinkUrl = "/setting/payment/list", SortId = 20, Controller = "Payment", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 832, ParentId = 830, ChannelId = 0, Name = "oauth", Title = "授权管理", LinkUrl = "/setting/oauth/list", SortId = 40, Controller = "OAuth", Resource = "Show,View,Add,Edit,Delete" },

                // System Settings
                new ManagerMenus { Id = 860, ParentId = 800, ChannelId = 0, Name = "jobs", Title = "任务中心", LinkUrl = "/setting/jobs/list", SortId = 60, Controller = "Job", Resource = "Show,View,Edit,Add,Delete" },
                new ManagerMenus { Id = 861, ParentId = 800, ChannelId = 0, Name = "file_list", Title = "文件资产", LinkUrl = "/setting/file/list", SortId = 61, Controller = "FileAsset", Resource = "Show,View,Delete" },
                new ManagerMenus { Id = 862, ParentId = 800, ChannelId = 0, Name = "sys_app", Title = "OpenAPI", LinkUrl = "/setting/app/list", SortId = 62, Controller = "SysApp", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 863, ParentId = 800, ChannelId = 0, Name = "area", Title = "地区管理", LinkUrl = "/setting/area/list", SortId = 63, Controller = "Area", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 864, ParentId = 800, ChannelId = 0, Name = "sys_log", Title = "审计日志", LinkUrl = "/manager/log/list", SortId = 64, Controller = "ManagerLog", Resource = "Show,View,Delete" },

                new ManagerMenus { Id = 880, ParentId = 800, ChannelId = 0, Name = "sys_config", Title = "系统设置", LinkUrl = "/setting/config", SortId = 80, Controller = "Setting@SysConfig", Resource = "Show,View,Edit" },
            };

            list.AddRange(GetDevMenus());     // 890+

            return list;
        }

        /// <summary>
        /// 10. 开发工具模块 (DevTools) - 移动到系统管理下
        /// ID Range: 860 - 869
        /// </summary>
        private static List<ManagerMenus> GetDevMenus()
        {
            return new List<ManagerMenus>
            {
                // Root - 作为二级菜单
                new ManagerMenus { Id = 890, ParentId = 800, ChannelId = 0, Name = "dev_root", Title = "开发工具", SortId = 90, Status = 0, IsSystem = 0, Remark = "开发人员工具", Controller = "DevTools", Resource = "Show" },

                // Children
                new ManagerMenus { Id = 891, ParentId = 890, ChannelId = 0, Name = "dev_comp", Title = "常用组件", LinkUrl = "/devtool/components", SortId = 10, Controller = "DevTools", Resource = "Show,View" },
                new ManagerMenus { Id = 892, ParentId = 890, ChannelId = 0, Name = "dev_swagger", Title = "接口调试", LinkUrl = "/devtool/swagger", SortId = 20, Controller = "DevTools", Resource = "Show,View" },
                new ManagerMenus { Id = 893, ParentId = 890, ChannelId = 0, Name = "dev_hangfire", Title = "定时任务", LinkUrl = "/devtool/hangfire", SortId = 30, Controller = "DevTools", Resource = "Show,View" },
            };
        }
    }
}