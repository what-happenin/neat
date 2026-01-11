using System.Collections.Generic;
using Model.Entities.Manager;

namespace DBFactory.Seeders.System
{
    public partial class MenuSeeder
    {
        private static readonly List<ManagerMenus> Menus = new()
        {
            new ManagerMenus { Id = 1, ParentId = 0, ChannelId = 0, Name = "sys_contents", Title = "站点管理", SubTitle = "站点", IconUrl = "iconfont icon-home-full", SortId = 99, Status = 0, IsSystem = 1, Remark = "系统默认导航，请勿更改", Controller = "Site", Resource = "Show" },
            new ManagerMenus { Id = 2, ParentId = 0, ChannelId = 0, Name = "sys_application", Title = "应用管理", SubTitle = "应用", IconUrl = "iconfont icon-plugin-full", SortId = 102, Status = 0, IsSystem = 1, Remark = "系统默认导航，请勿更改", Controller = "Plugin", Resource = "Show" },
            new ManagerMenus { Id = 3, ParentId = 0, ChannelId = 0, Name = "sys_members", Title = "会员管理", SubTitle = "会员", IconUrl = "iconfont icon-user-full", SortId = 103, Status = 0, IsSystem = 1, Remark = "系统默认导航，请勿更改", Controller = "Member", Resource = "Show" },
            new ManagerMenus { Id = 200, ParentId = 0, ChannelId = 0, Name = "sys_learning", Title = "教学管理", SubTitle = "教学", IconUrl = "iconfont icon-plugin-full", SortId = 104, Status = 0, IsSystem = 0, Remark = "教学相关功能模块", Controller = "Learning", Resource = "Show" },
            new ManagerMenus { Id = 300, ParentId = 0, ChannelId = 0, Name = "sys_testing", Title = "测评管理", SubTitle = "测评", IconUrl = "iconfont icon-list-img", SortId = 105, Status = 0, IsSystem = 0, Remark = "题库、试卷、考试等测评相关功能模块", Controller = "Testing", Resource = "Show" },
            // DataOrg (Digital Organization)
            new ManagerMenus { Id = 800, ParentId = 0, ChannelId = 0, Name = "sys_data_org", Title = "数字整理", SubTitle = "整理", IconUrl = "iconfont icon-folder", SortId = 110, Status = 0, IsSystem = 1, Remark = "数字整理相关功能模块", Controller = "DataOrg", Resource = "Show" },
            new ManagerMenus { Id = 6, ParentId = 0, ChannelId = 0, Name = "sys_Controller", Title = "控制面板", SubTitle = "控制面板", IconUrl = "iconfont icon-setting-full", SortId = 120, Status = 0, IsSystem = 0, Remark = "系统默认导航，请勿更改", Controller = "Setting", Resource = "Show" },
            
            new ManagerMenus { Id = 10, ParentId = 1, ChannelId = 0, Name = "site_main", Title = "默认站点", SortId = 99, Status = 0, IsSystem = 0, Controller = "Channel", Resource = "Show" },
            
            // 应用模块
            new ManagerMenus { Id = 20, ParentId = 2, ChannelId = 0, Name = "apply_link_manage", Title = "友情链接", SortId = 99, Status = 0, IsSystem = 0, Controller = "Link", Resource = "Show" },
            new ManagerMenus { Id = 21, ParentId = 20, ChannelId = 0, Name = "apply_link_list", Title = "链接列表", LinkUrl = "/apply/link/list", SortId = 99, Controller = "Link", Resource = "Show,View,Add,Edit,Audit,Delete" },
            new ManagerMenus { Id = 23, ParentId = 2, ChannelId = 0, Name = "apply_feedback_manage", Title = "留言反馈", SortId = 103, Status = 0, IsSystem = 0, Controller = "Feedback", Resource = "Show" },
            new ManagerMenus { Id = 24, ParentId = 23, ChannelId = 0, Name = "apply_feedback_list", Title = "留言列表", LinkUrl = "/apply/feedback/list", SortId = 99, Controller = "Feedback", Resource = "Show,View,Add,Edit,Audit,Delete" },
            
            new ManagerMenus { Id = 25, ParentId = 2, ChannelId = 0, Name = "apply_advert_manage", Title = "广告管理", SortId = 105, Status = 0, IsSystem = 0, Controller = "Advert", Resource = "Show" },
            new ManagerMenus { Id = 26, ParentId = 25, ChannelId = 0, Name = "apply_advert_list", Title = "广告位管理", LinkUrl = "/apply/advert/list", SortId = 99, Controller = "Advert", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 27, ParentId = 25, ChannelId = 0, Name = "apply_banner_list", Title = "内容管理", LinkUrl = "/apply/advert/banner/list", SortId = 100, Controller = "AdvertBanner", Resource = "Show,View,Add,Edit,Delete" },
            
            // 会员模块
            new ManagerMenus { Id = 50, ParentId = 3, ChannelId = 0, Name = "member_manage", Title = "会员管理", SortId = 99, Controller = "Member", Resource = "Show" },
            new ManagerMenus { Id = 51, ParentId = 50, ChannelId = 0, Name = "member_audit", Title = "会员审核", LinkUrl = "/member/audit", SortId = 99, Controller = "Member", Resource = "Show,View,Audit" },
            new ManagerMenus { Id = 52, ParentId = 50, ChannelId = 0, Name = "member_list", Title = "会员列表", LinkUrl = "/member/list", SortId = 100, Controller = "Member", Resource = "Show,View,Add,Edit,Audit,Delete" },
            new ManagerMenus { Id = 53, ParentId = 50, ChannelId = 0, Name = "member_group", Title = "会员组别", LinkUrl = "/member/group/list", SortId = 101, Controller = "MemberGroup", Resource = "Show,View,Add,Edit,Delete" },
            
            new ManagerMenus { Id = 60, ParentId = 3, ChannelId = 0, Name = "member_log", Title = "会员日志", SortId = 100, Controller = "Member", Resource = "Show" },
            new ManagerMenus { Id = 61, ParentId = 60, ChannelId = 0, Name = "member_message", Title = "站内消息", LinkUrl = "/member/message/list", SortId = 99, Controller = "MemberMessage", Resource = "Show,View,Add,Delete" },
            new ManagerMenus { Id = 62, ParentId = 60, ChannelId = 0, Name = "member_recharge", Title = "充值记录", LinkUrl = "/member/recharge/list", SortId = 100, Controller = "MemberRecharge", Resource = "Show,View,Add,Complete,Delete" },
            new ManagerMenus { Id = 63, ParentId = 60, ChannelId = 0, Name = "member_balance", Title = "消费记录", LinkUrl = "/member/balance/list", SortId = 101, Controller = "MemberBalance", Resource = "Show,View,Add,Delete" },
            new ManagerMenus { Id = 64, ParentId = 60, ChannelId = 0, Name = "member_point", Title = "积分记录", LinkUrl = "/member/point/list", SortId = 102, Controller = "MemberPoint", Resource = "Show,View,Add,Delete" },
            
            new ManagerMenus { Id = 70, ParentId = 3, ChannelId = 0, Name = "member_settings", Title = "会员设置", SortId = 101, Controller = "Member", Resource = "Show" },
            new ManagerMenus { Id = 71, ParentId = 70, ChannelId = 0, Name = "member_config", Title = "参数设置", LinkUrl = "/member/config", SortId = 99, Controller = "Setting@MemberConfig", Resource = "Show,View,Edit" },
            new ManagerMenus { Id = 72, ParentId = 70, ChannelId = 0, Name = "member_template", Title = "消息模板", LinkUrl = "/member/template/list", SortId = 100, Controller = "NotifyTemplate", Resource = "Show,View,Add,Edit,Delete" },
            
            new ManagerMenus { Id = 601, ParentId = 3, ChannelId = 0, Name = "team_manage", Title = "团队管理", IconUrl = "iconfont icon-user-full", SortId = 99, Status = 0, IsSystem = 0, Remark = "团队与成员管理", Controller = "Team", Resource = "Show" },
            new ManagerMenus { Id = 602, ParentId = 601, ChannelId = 0, Name = "team_list", Title = "团队列表", LinkUrl = "/team/list", SortId = 99, Controller = "Team", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 603, ParentId = 601, ChannelId = 0, Name = "team_member_list", Title = "成员管理", LinkUrl = "/team/member/list", SortId = 100, Controller = "TeamMember", Resource = "Show,View,Add,Edit,Delete" },
            
            // 系统设置
            new ManagerMenus { Id = 130, ParentId = 6, ChannelId = 0, Name = "sys_settings", Title = "系统管理", SortId = 99, Controller = "Setting", Resource = "Show" },
            
            new ManagerMenus { Id = 131, ParentId = 130, ChannelId = 0, Name = "sys_config", Title = "系统设置", LinkUrl = "/setting/config", SortId = 99, Controller = "Setting@SysConfig", Resource = "Show,View,Edit" },
            new ManagerMenus { Id = 132, ParentId = 130, ChannelId = 0, Name = "sys_site_manage", Title = "站点管理", LinkUrl = "/setting/site/list", SortId = 101, Controller = "Site", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 133, ParentId = 130, ChannelId = 0, Name = "sys_channel_manage", Title = "频道管理", LinkUrl = "/setting/channel/list", SortId = 103, Controller = "Channel", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 138, ParentId = 130, ChannelId = 0, Name = "sys_job_center", Title = "任务中心", LinkUrl = "/setting/jobs/list", SortId = 104, Controller = "Job", Resource = "Show,View,Edit,Add,Delete" },
            
            new ManagerMenus { Id = 140, ParentId = 6, ChannelId = 0, Name = "sys_module_manage", Title = "功能管理", SortId = 101, Controller = "Setting", Resource = "Show" },
            new ManagerMenus { Id = 141, ParentId = 140, ChannelId = 0, Name = "area_list", Title = "地区管理", LinkUrl = "/setting/area/list", SortId = 99, Controller = "Area", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 142, ParentId = 140, ChannelId = 0, Name = "payment_list", Title = "支付方式", LinkUrl = "/setting/payment/list", SortId = 101, Controller = "Payment", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 143, ParentId = 140, ChannelId = 0, Name = "oauth_list", Title = "授权管理", LinkUrl = "/setting/oauth/list", SortId = 103, Controller = "OAuth", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 144, ParentId = 140, ChannelId = 0, Name = "site_menu_list", Title = "前台菜单", LinkUrl = "/setting/menu/list", SortId = 105, Controller = "SiteMenu", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 145, ParentId = 140, ChannelId = 0, Name = "manager_menu_list", Title = "后台菜单", LinkUrl = "/manager/menu/list", SortId = 107, Controller = "ManagerMenu", Resource = "Show,View,Add,Edit,Delete" },
            
            // 控制面板 - 开发工具
            new ManagerMenus { Id = 146, ParentId = 6, ChannelId = 0, Name = "devtools_manage", Title = "开发工具", SortId = 110, Controller = "DevTools", Resource = "Show" },
            new ManagerMenus { Id = 147, ParentId = 146, ChannelId = 0, Name = "devtools_components", Title = "常用组件", LinkUrl = "/devtool/components", SortId = 99, Controller = "DevTools", Resource = "Show,View" },
            new ManagerMenus { Id = 148, ParentId = 146, ChannelId = 0, Name = "devtools_swagger", Title = "接口调试", LinkUrl = "/devtool/swagger", SortId = 100, Controller = "DevTools", Resource = "Show,View" },
            new ManagerMenus { Id = 149, ParentId = 146, ChannelId = 0, Name = "devtools_hangfire", Title = "定时任务", LinkUrl = "/devtool/hangfire", SortId = 101, Controller = "DevTools", Resource = "Show,View" },
            
            // 控制面板 - 系统用户
            new ManagerMenus { Id = 150, ParentId = 6, ChannelId = 0, Name = "sys_manager", Title = "系统用户", SortId = 103, Controller = "Manager", Resource = "Show" },
            new ManagerMenus { Id = 151, ParentId = 150, ChannelId = 0, Name = "manager_list", Title = "管理员管理", LinkUrl = "/manager/list", SortId = 99, Controller = "Manager", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 152, ParentId = 150, ChannelId = 0, Name = "manager_role", Title = "角色管理", LinkUrl = "/manager/role/list", SortId = 101, Controller = "ManagerRole", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 153, ParentId = 150, ChannelId = 0, Name = "manager_log", Title = "管理日志", LinkUrl = "/manager/log/list", SortId = 103, Controller = "ManagerLog", Resource = "Show,View,Delete" },
            
            // Channel 1: News
            new ManagerMenus { Id = 154, ParentId = 10, ChannelId = 1, Name = "site_main_news_manage", Title = "新闻资讯", SortId = 99, IsSystem = 1, Controller = "Article@1", Resource = "Show" },
            new ManagerMenus { Id = 155, ParentId = 154, ChannelId = 1, Name = "site_main_news_article", Title = "内容管理", LinkUrl = "/article/list", SortId = 99, IsSystem = 1, Controller = "Article@1", Resource = "Show,View,Add,Edit,Audit,Delete" },
            new ManagerMenus { Id = 156, ParentId = 154, ChannelId = 1, Name = "site_main_news_ategory", Title = "栏目类别", LinkUrl = "/article/category/list", SortId = 101, IsSystem = 1, Controller = "ArticleCategory@1", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 157, ParentId = 154, ChannelId = 1, Name = "site_main_news_label", Title = "标签管理", LinkUrl = "/article/label/list", SortId = 105, IsSystem = 1, Controller = "ArticleLabel@1", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 158, ParentId = 154, ChannelId = 1, Name = "site_main_news_comment", Title = "评论管理", LinkUrl = "/article/comment/list", SortId = 107, IsSystem = 1, Controller = "ArticleComment@1", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 159, ParentId = 154, ChannelId = 1, Name = "site_main_news_contribute", Title = "投稿管理", LinkUrl = "/article/contribute/list", SortId = 109, IsSystem = 1, Controller = "ArticleContribute@1", Resource = "Show,View,Add,Edit,Delete" },
            
            // Channel 2: Photo
            new ManagerMenus { Id = 160, ParentId = 10, ChannelId = 2, Name = "site_main_photo_manage", Title = "图片分享", SortId = 100, IsSystem = 1, Controller = "Article@2", Resource = "Show" },
            new ManagerMenus { Id = 161, ParentId = 160, ChannelId = 2, Name = "site_main_photo_article", Title = "内容管理", LinkUrl = "/article/list", SortId = 99, IsSystem = 1, Controller = "Article@2", Resource = "Show,View,Add,Edit,Audit,Delete" },
            new ManagerMenus { Id = 162, ParentId = 160, ChannelId = 2, Name = "site_main_photo_ategory", Title = "栏目类别", LinkUrl = "/article/category/list", SortId = 101, IsSystem = 1, Controller = "ArticleCategory@2", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 163, ParentId = 160, ChannelId = 2, Name = "site_main_photo_label", Title = "标签管理", LinkUrl = "/article/label/list", SortId = 105, IsSystem = 1, Controller = "ArticleLabel@2", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 164, ParentId = 160, ChannelId = 2, Name = "site_main_photo_comment", Title = "评论管理", LinkUrl = "/article/comment/list", SortId = 107, IsSystem = 1, Controller = "ArticleComment@2", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 165, ParentId = 160, ChannelId = 2, Name = "site_main_photo_contribute", Title = "投稿管理", LinkUrl = "/article/contribute/list", SortId = 109, IsSystem = 1, Controller = "ArticleContribute@2", Resource = "Show,View,Add,Edit,Delete" },
            
            // Channel 3: Video
            new ManagerMenus { Id = 166, ParentId = 10, ChannelId = 3, Name = "site_main_video_manage", Title = "视频中心", SortId = 101, IsSystem = 1, Controller = "Article@3", Resource = "Show" },
            new ManagerMenus { Id = 167, ParentId = 166, ChannelId = 3, Name = "site_main_video_article", Title = "内容管理", LinkUrl = "/article/list", SortId = 99, IsSystem = 1, Controller = "Article@3", Resource = "Show,View,Add,Edit,Audit,Delete" },
            new ManagerMenus { Id = 168, ParentId = 166, ChannelId = 3, Name = "site_main_video_ategory", Title = "栏目类别", LinkUrl = "/article/category/list", SortId = 101, IsSystem = 1, Controller = "ArticleCategory@3", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 169, ParentId = 166, ChannelId = 3, Name = "site_main_video_label", Title = "标签管理", LinkUrl = "/article/label/list", SortId = 105, IsSystem = 1, Controller = "ArticleLabel@3", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 170, ParentId = 166, ChannelId = 3, Name = "site_main_video_comment", Title = "评论管理", LinkUrl = "/article/comment/list", SortId = 107, IsSystem = 1, Controller = "ArticleComment@3", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 171, ParentId = 166, ChannelId = 3, Name = "site_main_video_contribute", Title = "投稿管理", LinkUrl = "/article/contribute/list", SortId = 109, IsSystem = 1, Controller = "ArticleContribute@3", Resource = "Show,View,Add,Edit,Delete" },
            
            // Channel 4: Download
            new ManagerMenus { Id = 172, ParentId = 10, ChannelId = 4, Name = "site_main_down_manage", Title = "资源下载", SortId = 102, IsSystem = 1, Controller = "Article@4", Resource = "Show" },
            new ManagerMenus { Id = 173, ParentId = 172, ChannelId = 4, Name = "site_main_down_article", Title = "内容管理", LinkUrl = "/article/list", SortId = 99, IsSystem = 1, Controller = "Article@4", Resource = "Show,View,Add,Edit,Audit,Delete" },
            new ManagerMenus { Id = 174, ParentId = 172, ChannelId = 4, Name = "site_main_down_ategory", Title = "栏目类别", LinkUrl = "/article/category/list", SortId = 101, IsSystem = 1, Controller = "ArticleCategory@4", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 175, ParentId = 172, ChannelId = 4, Name = "site_main_down_label", Title = "标签管理", LinkUrl = "/article/label/list", SortId = 105, IsSystem = 1, Controller = "ArticleLabel@4", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 176, ParentId = 172, ChannelId = 4, Name = "site_main_down_comment", Title = "评论管理", LinkUrl = "/article/comment/list", SortId = 107, IsSystem = 1, Controller = "ArticleComment@4", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 177, ParentId = 172, ChannelId = 4, Name = "site_main_down_contribute", Title = "投稿管理", LinkUrl = "/article/contribute/list", SortId = 109, IsSystem = 1, Controller = "ArticleContribute@4", Resource = "Show,View,Add,Edit,Delete" },
            
            // Channel 5: Content
            new ManagerMenus { Id = 178, ParentId = 10, ChannelId = 5, Name = "site_main_content_manage", Title = "公司介绍", SortId = 103, IsSystem = 1, Controller = "Article@5", Resource = "Show" },
            new ManagerMenus { Id = 179, ParentId = 178, ChannelId = 5, Name = "site_main_content_article", Title = "内容管理", LinkUrl = "/article/list", SortId = 99, IsSystem = 1, Controller = "Article@5", Resource = "Show,View,Add,Edit,Audit,Delete" },
            new ManagerMenus { Id = 180, ParentId = 178, ChannelId = 5, Name = "site_main_content_ategory", Title = "栏目类别", LinkUrl = "/article/category/list", SortId = 101, IsSystem = 1, Controller = "ArticleCategory@5", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 181, ParentId = 178, ChannelId = 5, Name = "site_main_content_label", Title = "标签管理", LinkUrl = "/article/label/list", SortId = 105, IsSystem = 1, Controller = "ArticleLabel@5", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 182, ParentId = 178, ChannelId = 5, Name = "site_main_content_comment", Title = "评论管理", LinkUrl = "/article/comment/list", SortId = 107, IsSystem = 1, Controller = "ArticleComment@5", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 183, ParentId = 178, ChannelId = 5, Name = "site_main_content_contribute", Title = "投稿管理", LinkUrl = "/article/contribute/list", SortId = 109, IsSystem = 1, Controller = "ArticleContribute@5", Resource = "Show,View,Add,Edit,Delete" },
            
            // 教学模块 - 课程管理
            new ManagerMenus { Id = 201, ParentId = 200, ChannelId = 0, Name = "learning_course_manage", Title = "课程管理", SortId = 99, Status = 0, IsSystem = 0, Controller = "Course", Resource = "Show" },
            new ManagerMenus { Id = 202, ParentId = 201, ChannelId = 0, Name = "learning_course_list", Title = "课程列表", LinkUrl = "/learning/course/list", SortId = 99, Controller = "Course", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 203, ParentId = 201, ChannelId = 0, Name = "learning_category_list", Title = "课程分类", LinkUrl = "/learning/category/list", SortId = 100, Controller = "CourseCategory", Resource = "Show,View,Add,Edit,Delete" },
            
            // 教学模块 - 课程结构
            new ManagerMenus { Id = 210, ParentId = 200, ChannelId = 0, Name = "learning_structure_manage", Title = "课程结构", SortId = 100, Status = 0, IsSystem = 0, Controller = "LearningStructure", Resource = "Show" },
            new ManagerMenus { Id = 211, ParentId = 210, ChannelId = 0, Name = "learning_chapter_list", Title = "章节列表", LinkUrl = "/learning/chapter/list", SortId = 99, Controller = "Chapter", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 212, ParentId = 210, ChannelId = 0, Name = "learning_content_list", Title = "章节内容", LinkUrl = "/learning/content/list", SortId = 100, Controller = "Content", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 213, ParentId = 210, ChannelId = 0, Name = "learning_resource_list", Title = "课程资源", LinkUrl = "/learning/resource/list", SortId = 101, Controller = "Resource", Resource = "Show,View,Add,Edit,Delete" },
            
            // 教学模块 - 作业管理
            new ManagerMenus { Id = 220, ParentId = 200, ChannelId = 0, Name = "learning_work_manage", Title = "作业管理", SortId = 101, Status = 0, IsSystem = 0, Controller = "Work", Resource = "Show" },
            new ManagerMenus { Id = 221, ParentId = 220, ChannelId = 0, Name = "learning_worktpl_list", Title = "作业模板", LinkUrl = "/learning/worktpl/list", SortId = 99, Controller = "WorkTpl", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 222, ParentId = 220, ChannelId = 0, Name = "learning_work_list", Title = "作业列表", LinkUrl = "/learning/work/list", SortId = 100, Controller = "Work", Resource = "Show,View,Add,Edit,Delete" },
            
            // 测评模块 - 题库管理
            new ManagerMenus { Id = 301, ParentId = 300, ChannelId = 0, Name = "testing_bank_manage", Title = "题库管理", SortId = 99, Status = 0, IsSystem = 0, Controller = "TestingBank", Resource = "Show" },
            new ManagerMenus { Id = 302, ParentId = 301, ChannelId = 0, Name = "testing_bank_list", Title = "题库列表", LinkUrl = "/testing/bank/list", SortId = 99, Controller = "TestingBank", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 303, ParentId = 301, ChannelId = 0, Name = "testing_question_category_list", Title = "题目分类", LinkUrl = "/testing/category/list", SortId = 100, Controller = "TestingQuestionCategory", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 304, ParentId = 301, ChannelId = 0, Name = "testing_question_list", Title = "题目列表", LinkUrl = "/testing/question/list", SortId = 101, Controller = "TestingQuestion", Resource = "Show,View,Add,Edit,Delete" },
            
            // 测评模块 - 测评任务
            new ManagerMenus { Id = 305, ParentId = 300, ChannelId = 0, Name = "testing_quiz_manage", Title = "测评任务", SortId = 100, Status = 0, IsSystem = 0, Controller = "TestingQuiz", Resource = "Show" },
            new ManagerMenus { Id = 306, ParentId = 305, ChannelId = 0, Name = "testing_paper_list", Title = "试卷列表", LinkUrl = "/testing/paper/list", SortId = 99, Controller = "TestingPaper", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 307, ParentId = 305, ChannelId = 0, Name = "testing_quiz_list", Title = "测评列表", LinkUrl = "/testing/quiz/list", SortId = 100, Controller = "TestingQuiz", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 308, ParentId = 305, ChannelId = 0, Name = "testing_score_list", Title = "成绩与阅卷", LinkUrl = "/testing/score/list", SortId = 101, Controller = "TestingScore", Resource = "Show,View,Edit,Delete" },
            
            // 测评模块 - 题库工具
            new ManagerMenus { Id = 309, ParentId = 300, ChannelId = 0, Name = "testing_tools_manage", Title = "题库工具", SortId = 102, Status = 0, IsSystem = 0, Controller = "TestingTools", Resource = "Show" },
            new ManagerMenus { Id = 310, ParentId = 309, ChannelId = 0, Name = "testing_import_tool", Title = "整理题目", LinkUrl = "/testing/qo/list", SortId = 99, Controller = "TestingImport", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 311, ParentId = 309, ChannelId = 0, Name = "testing_convert_tool", Title = "格式转换", LinkUrl = "/testing/tools/convert", SortId = 100, Controller = "TestingConvert", Resource = "Show,View,Add,Edit,Delete" },
            
            // 测评模块 - AI 助力
            new ManagerMenus { Id = 312, ParentId = 300, ChannelId = 0, Name = "testing_ai_manage", Title = "AI 助力", SortId = 103, Status = 0, IsSystem = 0, Controller = "TestingAI", Resource = "Show" },
            new ManagerMenus { Id = 313, ParentId = 312, ChannelId = 0, Name = "testing_ai_assemble", Title = "AI 组卷", LinkUrl = "/testing/ai/assemble", SortId = 99, Controller = "TestingAIAssemble", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 314, ParentId = 312, ChannelId = 0, Name = "testing_ai_grading", Title = "AI 阅卷", LinkUrl = "/testing/ai/grading", SortId = 100, Controller = "TestingAIGrading", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 315, ParentId = 312, ChannelId = 0, Name = "testing_ai_recommend", Title = "相似题推荐", LinkUrl = "/testing/ai/recommend", SortId = 101, Controller = "TestingAIRecommend", Resource = "Show,View,Add,Edit,Delete" },
            
            // 测评模块 - 考试安全
            new ManagerMenus { Id = 316, ParentId = 300, ChannelId = 0, Name = "testing_security_manage", Title = "考试安全", SortId = 104, Status = 0, IsSystem = 0, Controller = "TestingSecurity", Resource = "Show" },
            new ManagerMenus { Id = 317, ParentId = 316, ChannelId = 0, Name = "testing_security_policy", Title = "安全策略", LinkUrl = "/testing/security/policy", SortId = 99, Controller = "TestingSecurityPolicy", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 318, ParentId = 316, ChannelId = 0, Name = "testing_security_monitor", Title = "防切屏监控", LinkUrl = "/testing/security/monitor", SortId = 100, Controller = "TestingSecurityMonitor", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 319, ParentId = 316, ChannelId = 0, Name = "testing_security_face", Title = "人脸识别", LinkUrl = "/testing/security/face", SortId = 101, Controller = "TestingSecurityFace", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 320, ParentId = 316, ChannelId = 0, Name = "testing_security_anomaly", Title = "异常行为记录", LinkUrl = "/testing/security/anomaly", SortId = 102, Controller = "TestingSecurityAnomaly", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 321, ParentId = 316, ChannelId = 0, Name = "testing_security_recording", Title = "录屏检测记录", LinkUrl = "/testing/security/recording", SortId = 103, Controller = "TestingSecurityRecording", Resource = "Show,View,Add,Edit,Delete" },
            
            // 测评模块 - 比赛管理
            new ManagerMenus { Id = 401, ParentId = 300, ChannelId = 0, Name = "competition_manage", Title = "比赛管理", SubTitle = "比赛", SortId = 99, Status = 0, IsSystem = 0, Controller = "Competition", Resource = "Show" },
            new ManagerMenus { Id = 402, ParentId = 401, ChannelId = 0, Name = "competition_list", Title = "比赛任务", LinkUrl = "/testing/quiz/list?type=competition", SortId = 99, Controller = "TestingQuiz", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 403, ParentId = 401, ChannelId = 0, Name = "competition_track_list", Title = "赛道管理", LinkUrl = "/competition/track/list", SortId = 100, Controller = "CompetitionTrack", Resource = "Show,View,Add,Edit,Delete" },
            
            // 测评模块 - 证书管理
            new ManagerMenus { Id = 501, ParentId = 300, ChannelId = 0, Name = "cert_manage", Title = "证书管理", SubTitle = "证书", SortId = 99, Status = 0, IsSystem = 0, Controller = "Cert", Resource = "Show" },
            new ManagerMenus { Id = 502, ParentId = 501, ChannelId = 0, Name = "cert_template_list", Title = "证书模板", LinkUrl = "/cert/template/list", SortId = 99, Controller = "CertTemplate", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 503, ParentId = 501, ChannelId = 0, Name = "cert_issue_list", Title = "发证记录", LinkUrl = "/cert/issue/list", SortId = 100, Controller = "CertIssue", Resource = "Show,View,Add,Edit,Delete" },
            
            
            
            // 数据整理 - 数据精炼
            new ManagerMenus { Id = 801, ParentId = 800, ChannelId = 0, Name = "data_org_import", Title = "数据精炼", SortId = 99, Status = 0, IsSystem = 0, Controller = "DataOrgImport", Resource = "Show" },
            new ManagerMenus { Id = 802, ParentId = 801, ChannelId = 0, Name = "data_org_import_list", Title = "导入任务", LinkUrl = "/data-org/import/list", SortId = 99, Controller = "DataOrgImport", Resource = "Show,View,Add,Edit,Delete" },
            new ManagerMenus { Id = 803, ParentId = 801, ChannelId = 0, Name = "data_org_import_history", Title = "历史记录", LinkUrl = "/data-org/import/history", SortId = 100, Controller = "DataOrgImportHistory", Resource = "Show,View,Delete" },

            // 数据整理 - 整理中心
            new ManagerMenus { Id = 810, ParentId = 800, ChannelId = 0, Name = "data_org_center", Title = "整理中心", SortId = 100, Status = 0, IsSystem = 0, Controller = "DataOrgCenter", Resource = "Show" },
            new ManagerMenus { Id = 811, ParentId = 810, ChannelId = 0, Name = "data_org_workspace", Title = "功能工作台", LinkUrl = "/data-org/workspace", SortId = 99, Controller = "DataOrgWorkspace", Resource = "Show,View" }
        };
    }
}
