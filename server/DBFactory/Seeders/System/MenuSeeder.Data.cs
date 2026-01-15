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
                list.AddRange(GetSystemMenus());    // 系统核心菜单
                list.AddRange(GetAppMenus());       // 应用模块菜单
                list.AddRange(GetMemberMenus());    // 会员模块菜单
                list.AddRange(GetContentMenus());   // 内容管理菜单 (CMS)
                list.AddRange(GetLearningMenus());  // 教学模块 (可选)
                list.AddRange(GetTestingMenus());   // 测评模块 (可选)
                list.AddRange(GetDataOrgMenus());   // 数字整理模块 (可选)
                return list;
            }
        }

        /// <summary>
        /// 1. 系统核心菜单 (System Core)
        /// 包含: 站点管理, 系统设置, 权限管理(用户/角色/组织)
        /// </summary>
        private static List<ManagerMenus> GetSystemMenus()
        {
            return new List<ManagerMenus>
            {
                // 顶级导航
                new ManagerMenus { Id = 1, ParentId = 0, ChannelId = 0, Name = "sys_contents", Title = "站点管理", SubTitle = "站点", IconUrl = "iconfont icon-home-full", SortId = 99, Status = 0, IsSystem = 1, Remark = "系统默认导航，请勿更改", Controller = "Site", Resource = "Show" },
                new ManagerMenus { Id = 2, ParentId = 0, ChannelId = 0, Name = "sys_application", Title = "应用管理", SubTitle = "应用", IconUrl = "iconfont icon-plugin-full", SortId = 102, Status = 0, IsSystem = 1, Remark = "系统默认导航，请勿更改", Controller = "Plugin", Resource = "Show" },
                new ManagerMenus { Id = 6, ParentId = 0, ChannelId = 0, Name = "sys_Controller", Title = "控制面板", SubTitle = "控制面板", IconUrl = "iconfont icon-setting-full", SortId = 120, Status = 0, IsSystem = 0, Remark = "系统默认导航，请勿更改", Controller = "Setting", Resource = "Show" },

                // 站点管理子菜单
                new ManagerMenus { Id = 10, ParentId = 1, ChannelId = 0, Name = "site_main", Title = "默认站点", SortId = 99, Status = 0, IsSystem = 0, Controller = "Channel", Resource = "Show" },

                // 系统设置 (ParentId = 6)
                new ManagerMenus { Id = 130, ParentId = 6, ChannelId = 0, Name = "sys_settings", Title = "系统管理", SortId = 99, Controller = "Setting", Resource = "Show" },
                new ManagerMenus { Id = 131, ParentId = 130, ChannelId = 0, Name = "sys_config", Title = "系统设置", LinkUrl = "/setting/config", SortId = 99, Controller = "Setting@SysConfig", Resource = "Show,View,Edit" },
                new ManagerMenus { Id = 132, ParentId = 130, ChannelId = 0, Name = "sys_site_manage", Title = "站点管理", LinkUrl = "/setting/site/list", SortId = 101, Controller = "Site", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 133, ParentId = 130, ChannelId = 0, Name = "sys_channel_manage", Title = "频道管理", LinkUrl = "/setting/channel/list", SortId = 103, Controller = "Channel", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 138, ParentId = 130, ChannelId = 0, Name = "sys_job_center", Title = "任务中心", LinkUrl = "/setting/jobs/list", SortId = 104, Controller = "Job", Resource = "Show,View,Edit,Add,Delete" },

                // 功能管理 (ParentId = 6)
                new ManagerMenus { Id = 140, ParentId = 6, ChannelId = 0, Name = "sys_module_manage", Title = "功能管理", SortId = 101, Controller = "Setting", Resource = "Show" },
                new ManagerMenus { Id = 141, ParentId = 140, ChannelId = 0, Name = "area_list", Title = "地区管理", LinkUrl = "/setting/area/list", SortId = 99, Controller = "Area", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 142, ParentId = 140, ChannelId = 0, Name = "payment_list", Title = "支付方式", LinkUrl = "/setting/payment/list", SortId = 101, Controller = "Payment", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 143, ParentId = 140, ChannelId = 0, Name = "oauth_list", Title = "授权管理", LinkUrl = "/setting/oauth/list", SortId = 103, Controller = "OAuth", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 144, ParentId = 140, ChannelId = 0, Name = "site_menu_list", Title = "前台菜单", LinkUrl = "/setting/menu/list", SortId = 105, Controller = "SiteMenu", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 145, ParentId = 140, ChannelId = 0, Name = "manager_menu_list", Title = "后台菜单", LinkUrl = "/manager/menu/list", SortId = 107, Controller = "ManagerMenu", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 185, ParentId = 140, ChannelId = 0, Name = "sys_app_list", Title = "三方应用", LinkUrl = "/setting/app/list", SortId = 108, Controller = "SysApp", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 186, ParentId = 140, ChannelId = 0, Name = "file_asset_list", Title = "文件资产", LinkUrl = "/setting/file/list", SortId = 109, Controller = "FileAsset", Resource = "Show,View,Delete" },

                // 开发工具 (ParentId = 6)
                new ManagerMenus { Id = 146, ParentId = 6, ChannelId = 0, Name = "devtools_manage", Title = "开发工具", SortId = 110, Controller = "DevTools", Resource = "Show" },
                new ManagerMenus { Id = 147, ParentId = 146, ChannelId = 0, Name = "devtools_components", Title = "常用组件", LinkUrl = "/devtool/components", SortId = 99, Controller = "DevTools", Resource = "Show,View" },
                new ManagerMenus { Id = 148, ParentId = 146, ChannelId = 0, Name = "devtools_swagger", Title = "接口调试", LinkUrl = "/devtool/swagger", SortId = 100, Controller = "DevTools", Resource = "Show,View" },
                new ManagerMenus { Id = 149, ParentId = 146, ChannelId = 0, Name = "devtools_hangfire", Title = "定时任务", LinkUrl = "/devtool/hangfire", SortId = 101, Controller = "DevTools", Resource = "Show,View" },

                // 系统用户与权限 (ParentId = 6)
                new ManagerMenus { Id = 150, ParentId = 6, ChannelId = 0, Name = "sys_manager", Title = "系统用户", SortId = 103, Controller = "Manager", Resource = "Show" },
                new ManagerMenus { Id = 151, ParentId = 150, ChannelId = 0, Name = "manager_list", Title = "管理员管理", LinkUrl = "/manager/list", SortId = 99, Controller = "Manager", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 152, ParentId = 150, ChannelId = 0, Name = "manager_role", Title = "角色管理", LinkUrl = "/manager/role/list", SortId = 101, Controller = "ManagerRole", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 153, ParentId = 150, ChannelId = 0, Name = "manager_log", Title = "管理日志", LinkUrl = "/manager/log/list", SortId = 103, Controller = "ManagerLog", Resource = "Show,View,Delete" },
                // [New] 组织架构管理
                new ManagerMenus { Id = 184, ParentId = 150, ChannelId = 0, Name = "sys_org_list", Title = "组织架构", LinkUrl = "/manager/org/list", SortId = 100, Controller = "SysOrg", Resource = "Show,View,Add,Edit,Delete" }
            };
        }

        /// <summary>
        /// 2. 应用模块菜单 (App Modules)
        /// 包含: 友情链接, 留言, 广告
        /// </summary>
        private static List<ManagerMenus> GetAppMenus()
        {
            return new List<ManagerMenus>
            {
                new ManagerMenus { Id = 20, ParentId = 2, ChannelId = 0, Name = "apply_link_manage", Title = "友情链接", SortId = 99, Status = 0, IsSystem = 0, Controller = "Link", Resource = "Show" },
                new ManagerMenus { Id = 21, ParentId = 20, ChannelId = 0, Name = "apply_link_list", Title = "链接列表", LinkUrl = "/apply/link/list", SortId = 99, Controller = "Link", Resource = "Show,View,Add,Edit,Audit,Delete" },
                
                new ManagerMenus { Id = 23, ParentId = 2, ChannelId = 0, Name = "apply_feedback_manage", Title = "留言反馈", SortId = 103, Status = 0, IsSystem = 0, Controller = "Feedback", Resource = "Show" },
                new ManagerMenus { Id = 24, ParentId = 23, ChannelId = 0, Name = "apply_feedback_list", Title = "留言列表", LinkUrl = "/apply/feedback/list", SortId = 99, Controller = "Feedback", Resource = "Show,View,Add,Edit,Audit,Delete" },
                
                new ManagerMenus { Id = 25, ParentId = 2, ChannelId = 0, Name = "apply_advert_manage", Title = "广告管理", SortId = 105, Status = 0, IsSystem = 0, Controller = "Advert", Resource = "Show" },
                new ManagerMenus { Id = 26, ParentId = 25, ChannelId = 0, Name = "apply_advert_list", Title = "广告位管理", LinkUrl = "/apply/advert/list", SortId = 99, Controller = "Advert", Resource = "Show,View,Add,Edit,Delete" },
                new ManagerMenus { Id = 27, ParentId = 25, ChannelId = 0, Name = "apply_banner_list", Title = "内容管理", LinkUrl = "/apply/advert/banner/list", SortId = 100, Controller = "AdvertBanner", Resource = "Show,View,Add,Edit,Delete" }
            };
        }

        /// <summary>
        /// 3. 会员模块菜单 (Member)
        /// </summary>
        private static List<ManagerMenus> GetMemberMenus()
        {
            return new List<ManagerMenus>
            {
                new ManagerMenus { Id = 3, ParentId = 0, ChannelId = 0, Name = "sys_members", Title = "会员管理", SubTitle = "会员", IconUrl = "iconfont icon-user-full", SortId = 103, Status = 0, IsSystem = 1, Remark = "系统默认导航，请勿更改", Controller = "Member", Resource = "Show" },
                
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
                new ManagerMenus { Id = 603, ParentId = 601, ChannelId = 0, Name = "team_member_list", Title = "成员管理", LinkUrl = "/team/member/list", SortId = 100, Controller = "TeamMember", Resource = "Show,View,Add,Edit,Delete" }
            };
        }

        /// <summary>
        /// 4. 内容管理菜单 (CMS Content)
        /// 包含: News, Photo, Video, Download, Content
        /// </summary>
        private static List<ManagerMenus> GetContentMenus()
        {
            return new List<ManagerMenus>
            {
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
                new ManagerMenus { Id = 183, ParentId = 178, ChannelId = 5, Name = "site_main_content_contribute", Title = "投稿管理", LinkUrl = "/article/contribute/list", SortId = 109, IsSystem = 1, Controller = "ArticleContribute@5", Resource = "Show,View,Add,Edit,Delete" }
            };
        }

        /// <summary>
        /// 5. 教学模块 (Learning - Optional)
        /// </summary>
        private static List<ManagerMenus> GetLearningMenus()
        {
            return new List<ManagerMenus>
            {
                new ManagerMenus { Id = 200, ParentId = 0, ChannelId = 0, Name = "sys_learning", Title = "教学管理", SubTitle = "教学", IconUrl = "iconfont icon-plugin-full", SortId = 104, Status = 0, IsSystem = 0, Remark = "教学相关功能模块", Controller = "Learning", Resource = "Show" },
                new ManagerMenus { Id = 201, ParentId = 200, ChannelId = 0, Name = "learning_course_manage", Title = "课程管理", SortId = 99, Status = 0, IsSystem = 0, Controller = "Course", Resource = "Show" },
                new ManagerMenus { Id = 202, ParentId = 201, ChannelId = 0, Name = "learning_course_list", Title = "课程列表", LinkUrl = "/learning/course/list", SortId = 99, Controller = "Course", Resource = "Show,View,Add,Edit,Delete" }
            };
        }

        /// <summary>
        /// 6. 测评模块 (Testing - Optional)
        /// </summary>
        private static List<ManagerMenus> GetTestingMenus()
        {
            return new List<ManagerMenus>
            {
                new ManagerMenus { Id = 300, ParentId = 0, ChannelId = 0, Name = "sys_testing", Title = "测评管理", SubTitle = "测评", IconUrl = "iconfont icon-list-img", SortId = 105, Status = 0, IsSystem = 0, Remark = "题库、试卷、考试等测评相关功能模块", Controller = "Testing", Resource = "Show" }
            };
        }

        /// <summary>
        /// 7. 数字整理模块 (DataOrg - Optional)
        /// </summary>
        private static List<ManagerMenus> GetDataOrgMenus()
        {
            return new List<ManagerMenus>
            {
                new ManagerMenus { Id = 800, ParentId = 0, ChannelId = 0, Name = "sys_data_org", Title = "数字整理", SubTitle = "整理", IconUrl = "iconfont icon-folder", SortId = 110, Status = 0, IsSystem = 1, Remark = "数字整理相关功能模块", Controller = "DataOrg", Resource = "Show" }
            };
        }
    }
}
