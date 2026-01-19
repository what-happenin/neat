using System.Collections.Generic;
using Common.Constants;

namespace DBFactory.Seeders.System
{
    public partial class MenuSeeder
    {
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
    }
}
