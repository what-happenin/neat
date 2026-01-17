# -*- coding: utf-8 -*-
"""
权限特性迁移脚本 (Attribute Migration Script) v2.0
功能：
    扫描指定目录（或默认 server/API/Controllers），将旧的 [AuthorizeFilter] 替换为新的 [PermissionAuthorize]。
    
使用方法：
    python migrate_attributes.py [target_directory]
    
    示例：
    python migrate_attributes.py server/API/Controllers/Manager
    python migrate_attributes.py server/API/Controllers/Member

说明：
    脚本会根据预定义的映射字典自动替换代码。
    替换前会自动备份文件 (.bak)。
    会自动添加必要的 using 引用。
"""

import os
import re
import sys
import argparse

# 路径配置
BASE_DIR = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
DEFAULT_CONTROLLERS_DIR = os.path.join(BASE_DIR, "server", "API", "Controllers")

# 权限映射字典 (Legacy Resource + ActionType -> New Permission Key)
# 键格式: (LegacyResource, LegacyAction)
# 值格式: Permissions.Module.Resource.Action
PERMISSION_MAP = {
    # --- System Module ---
    # Manager -> System.User
    ('Manager', 'View'): 'Permissions.System.User.View',
    ('Manager', 'Add'): 'Permissions.System.User.Add',
    ('Manager', 'Edit'): 'Permissions.System.User.Edit',
    ('Manager', 'Delete'): 'Permissions.System.User.Delete',
    
    # ManagerRole -> System.Role
    ('ManagerRole', 'View'): 'Permissions.System.Role.View',
    ('ManagerRole', 'Add'): 'Permissions.System.Role.Add',
    ('ManagerRole', 'Edit'): 'Permissions.System.Role.Edit',
    ('ManagerRole', 'Delete'): 'Permissions.System.Role.Delete',
    ('ManagerRole', 'Auth'): 'Permissions.System.Role.Auth',
    
    # ManagerMenu -> System.Menu
    ('ManagerMenu', 'View'): 'Permissions.System.Menu.View',
    ('ManagerMenu', 'Add'): 'Permissions.System.Menu.Add',
    ('ManagerMenu', 'Edit'): 'Permissions.System.Menu.Edit',
    ('ManagerMenu', 'Delete'): 'Permissions.System.Menu.Delete',
    
    # SysOrg -> System.Org
    ('SysOrg', 'View'): 'Permissions.System.Org.View',
    ('SysOrg', 'Add'): 'Permissions.System.Org.Add',
    ('SysOrg', 'Edit'): 'Permissions.System.Org.Edit',
    ('SysOrg', 'Delete'): 'Permissions.System.Org.Delete',

    # ManagerLog -> System.Log
    ('ManagerLog', 'View'): 'Permissions.System.Log.View',
    ('ManagerLog', 'Delete'): 'Permissions.System.Log.Delete',

    # Site -> System.Site
    ('Site', 'View'): 'Permissions.System.Site.View',
    ('Site', 'Add'): 'Permissions.System.Site.Add',
    ('Site', 'Edit'): 'Permissions.System.Site.Edit',
    ('Site', 'Delete'): 'Permissions.System.Site.Delete',

    # Channel -> System.Channel
    ('Channel', 'View'): 'Permissions.System.Channel.View',
    ('Channel', 'Add'): 'Permissions.System.Channel.Add',
    ('Channel', 'Edit'): 'Permissions.System.Channel.Edit',
    ('Channel', 'Delete'): 'Permissions.System.Channel.Delete',

    # SiteMenu -> System.SiteMenu
    ('SiteMenu', 'View'): 'Permissions.System.SiteMenu.View',
    ('SiteMenu', 'Add'): 'Permissions.System.SiteMenu.Add',
    ('SiteMenu', 'Edit'): 'Permissions.System.SiteMenu.Edit',
    ('SiteMenu', 'Delete'): 'Permissions.System.SiteMenu.Delete',

    # Area -> System.Area
    ('Area', 'View'): 'Permissions.System.Area.View',
    ('Area', 'Add'): 'Permissions.System.Area.Add',
    ('Area', 'Edit'): 'Permissions.System.Area.Edit',
    ('Area', 'Delete'): 'Permissions.System.Area.Delete',

    # Payment -> System.Payment
    ('Payment', 'View'): 'Permissions.System.Payment.View',
    ('Payment', 'Add'): 'Permissions.System.Payment.Add',
    ('Payment', 'Edit'): 'Permissions.System.Payment.Edit',
    ('Payment', 'Delete'): 'Permissions.System.Payment.Delete',

    # OAuth -> System.OAuth
    ('OAuth', 'View'): 'Permissions.System.OAuth.View',
    ('OAuth', 'Add'): 'Permissions.System.OAuth.Add',
    ('OAuth', 'Edit'): 'Permissions.System.OAuth.Edit',
    ('OAuth', 'Delete'): 'Permissions.System.OAuth.Delete',

    # NotifyTemplate -> System.NotifyTemplate
    ('NotifyTemplate', 'View'): 'Permissions.System.NotifyTemplate.View',
    ('NotifyTemplate', 'Add'): 'Permissions.System.NotifyTemplate.Add',
    ('NotifyTemplate', 'Edit'): 'Permissions.System.NotifyTemplate.Edit',
    ('NotifyTemplate', 'Delete'): 'Permissions.System.NotifyTemplate.Delete',

    # Setting -> System.Setting
    ('Setting', 'View'): 'Permissions.System.Setting.View',
    ('Setting', 'Edit'): 'Permissions.System.Setting.Edit',

    # --- Apply Module ---
    # Advert -> Apply.Advert
    ('Advert', 'View'): 'Permissions.Apply.Advert.View',
    ('Advert', 'Add'): 'Permissions.Apply.Advert.Add',
    ('Advert', 'Edit'): 'Permissions.Apply.Advert.Edit',
    ('Advert', 'Delete'): 'Permissions.Apply.Advert.Delete',
    
    # AdvertBanner -> Apply.AdvertBanner
    ('AdvertBanner', 'View'): 'Permissions.Apply.AdvertBanner.View',
    ('AdvertBanner', 'Add'): 'Permissions.Apply.AdvertBanner.Add',
    ('AdvertBanner', 'Edit'): 'Permissions.Apply.AdvertBanner.Edit',
    ('AdvertBanner', 'Delete'): 'Permissions.Apply.AdvertBanner.Delete',
    
    # Feedback -> Apply.Feedback
    ('Feedback', 'View'): 'Permissions.Apply.Feedback.View',
    ('Feedback', 'Add'): 'Permissions.Apply.Feedback.Add',
    ('Feedback', 'Edit'): 'Permissions.Apply.Feedback.Edit',
    ('Feedback', 'Audit'): 'Permissions.Apply.Feedback.Audit',
    ('Feedback', 'Delete'): 'Permissions.Apply.Feedback.Delete',
    
    # Link -> Apply.Link
    ('Link', 'View'): 'Permissions.Apply.Link.View',
    ('Link', 'Add'): 'Permissions.Apply.Link.Add',
    ('Link', 'Edit'): 'Permissions.Apply.Link.Edit',
    ('Link', 'Audit'): 'Permissions.Apply.Link.Audit',
    ('Link', 'Delete'): 'Permissions.Apply.Link.Delete',

    # --- Order Module ---
    # OrderPayment -> Order.Payment
    ('OrderPayment', 'View'): 'Permissions.Order.Payment.View',
    ('OrderPayment', 'Delete'): 'Permissions.Order.Payment.Delete',

    # --- Member Module ---
    # Member -> Member.MemberInfo
    ('Member', 'View'): 'Permissions.Member.MemberInfo.View',
    ('Member', 'Add'): 'Permissions.Member.MemberInfo.Add',
    ('Member', 'Edit'): 'Permissions.Member.MemberInfo.Edit',
    ('Member', 'Delete'): 'Permissions.Member.MemberInfo.Delete',
    ('Member', 'Audit'): 'Permissions.Member.MemberInfo.Audit',
    
    # MemberGroup -> Member.Group
    ('MemberGroup', 'View'): 'Permissions.Member.Group.View',
    ('MemberGroup', 'Add'): 'Permissions.Member.Group.Add',
    ('MemberGroup', 'Edit'): 'Permissions.Member.Group.Edit',
    ('MemberGroup', 'Delete'): 'Permissions.Member.Group.Delete',
    
    # MemberMessage -> Member.Message
    ('MemberMessage', 'View'): 'Permissions.Member.Message.View',
    ('MemberMessage', 'Add'): 'Permissions.Member.Message.Add',
    ('MemberMessage', 'Edit'): 'Permissions.Member.Message.Edit',
    ('MemberMessage', 'Delete'): 'Permissions.Member.Message.Delete',
    
    # MemberAttach -> Member.Attach
    ('MemberAttach', 'View'): 'Permissions.Member.Attach.View',
    ('MemberAttach', 'Delete'): 'Permissions.Member.Attach.Delete',
    
    # MemberRecharge -> Member.Recharge
    ('MemberRecharge', 'View'): 'Permissions.Member.Recharge.View',
    ('MemberRecharge', 'Add'): 'Permissions.Member.Recharge.Add',
    ('MemberRecharge', 'Audit'): 'Permissions.Member.Recharge.Audit',
    ('MemberRecharge', 'Delete'): 'Permissions.Member.Recharge.Delete',
    
    # MemberBalance -> Member.Balance
    ('MemberBalance', 'View'): 'Permissions.Member.Balance.View',
    ('MemberBalance', 'Add'): 'Permissions.Member.Balance.Add', # 充值/扣款
    ('MemberBalance', 'Delete'): 'Permissions.Member.Balance.Delete',
    
    # MemberPoint -> Member.Point
    ('MemberPoint', 'View'): 'Permissions.Member.Point.View',
    ('MemberPoint', 'Add'): 'Permissions.Member.Point.Add', # 积分调整
    ('MemberPoint', 'Delete'): 'Permissions.Member.Point.Delete',

    # --- Article Module ---
    # Article -> Article.Base
    ('Article', 'View'): 'Permissions.Article.Base.View',
    ('Article', 'Add'): 'Permissions.Article.Base.Add',
    ('Article', 'Edit'): 'Permissions.Article.Base.Edit',
    ('Article', 'Delete'): 'Permissions.Article.Base.Delete',
    ('Article', 'Audit'): 'Permissions.Article.Base.Audit',
    
    # ArticleCategory -> Article.Category
    ('ArticleCategory', 'View'): 'Permissions.Article.Category.View',
    ('ArticleCategory', 'Add'): 'Permissions.Article.Category.Add',
    ('ArticleCategory', 'Edit'): 'Permissions.Article.Category.Edit',
    ('ArticleCategory', 'Delete'): 'Permissions.Article.Category.Delete',
    
    # ArticleLabel -> Article.Label
    ('ArticleLabel', 'View'): 'Permissions.Article.Label.View',
    ('ArticleLabel', 'Add'): 'Permissions.Article.Label.Add',
    ('ArticleLabel', 'Edit'): 'Permissions.Article.Label.Edit',
    ('ArticleLabel', 'Delete'): 'Permissions.Article.Label.Delete',
    
    # ArticleComment -> Article.Comment
    ('ArticleComment', 'View'): 'Permissions.Article.Comment.View',
    ('ArticleComment', 'Delete'): 'Permissions.Article.Comment.Delete',
    ('ArticleComment', 'Audit'): 'Permissions.Article.Comment.Audit',
    ('ArticleComment', 'Edit'): 'Permissions.Article.Comment.Edit',
    
    # ArticleContribute -> Article.Contribute
    ('ArticleContribute', 'View'): 'Permissions.Article.Contribute.View',
    ('ArticleContribute', 'Audit'): 'Permissions.Article.Contribute.Audit',
    ('ArticleContribute', 'Edit'): 'Permissions.Article.Contribute.Edit',
    ('ArticleContribute', 'Add'): 'Permissions.Article.Contribute.Add',
    ('ArticleContribute', 'Delete'): 'Permissions.Article.Contribute.Delete',

    # --- Learning Module ---
    # Course -> Learning.Course
    ('Course', 'View'): 'Permissions.Learning.Course.View',
    ('Course', 'Add'): 'Permissions.Learning.Course.Add',
    ('Course', 'Edit'): 'Permissions.Learning.Course.Edit',
    ('Course', 'Delete'): 'Permissions.Learning.Course.Delete',
    
    # CourseCategory -> Learning.Category
    ('CourseCategory', 'View'): 'Permissions.Learning.Category.View',
    ('CourseCategory', 'Add'): 'Permissions.Learning.Category.Add',
    ('CourseCategory', 'Edit'): 'Permissions.Learning.Category.Edit',
    ('CourseCategory', 'Delete'): 'Permissions.Learning.Category.Delete',
    
    # Chapter -> Learning.Chapter
    ('Chapter', 'View'): 'Permissions.Learning.Chapter.View',
    ('Chapter', 'Add'): 'Permissions.Learning.Chapter.Add',
    ('Chapter', 'Edit'): 'Permissions.Learning.Chapter.Edit',
    ('Chapter', 'Delete'): 'Permissions.Learning.Chapter.Delete',
    
    # Resource -> Learning.Resource
    ('Resource', 'View'): 'Permissions.Learning.Resource.View',
    ('Resource', 'Add'): 'Permissions.Learning.Resource.Add',
    ('Resource', 'Edit'): 'Permissions.Learning.Resource.Edit',
    ('Resource', 'Delete'): 'Permissions.Learning.Resource.Delete',
    
    # --- Testing Module ---
    # TestingQuestion -> Testing.Question (Legacy string literal)
    ('TestingQuestion', 'View'): 'Permissions.Testing.Question.View',
    ('TestingQuestion', 'Add'): 'Permissions.Testing.Question.Add',
    ('TestingQuestion', 'Edit'): 'Permissions.Testing.Question.Edit',
    ('TestingQuestion', 'Delete'): 'Permissions.Testing.Question.Delete',
    ('TestingQuestion', 'Import'): 'Permissions.Testing.Question.Import',

    # Question -> Testing.Question (Permissions.Question constant)
    ('Question', 'View'): 'Permissions.Testing.Question.View',
    ('Question', 'Add'): 'Permissions.Testing.Question.Add',
    ('Question', 'Edit'): 'Permissions.Testing.Question.Edit',
    ('Question', 'Delete'): 'Permissions.Testing.Question.Delete',
    ('Question', 'Import'): 'Permissions.Testing.Question.Import',
    
    # TestingQuestionCategory -> Testing.Category (Legacy string literal)
    ('TestingQuestionCategory', 'View'): 'Permissions.Testing.Category.View',
    ('TestingQuestionCategory', 'Add'): 'Permissions.Testing.Category.Add',
    ('TestingQuestionCategory', 'Edit'): 'Permissions.Testing.Category.Edit',
    ('TestingQuestionCategory', 'Delete'): 'Permissions.Testing.Category.Delete',

    # QuestionCategory -> Testing.Category (Permissions.QuestionCategory constant)
    ('QuestionCategory', 'View'): 'Permissions.Testing.Category.View',
    ('QuestionCategory', 'Add'): 'Permissions.Testing.Category.Add',
    ('QuestionCategory', 'Edit'): 'Permissions.Testing.Category.Edit',
    ('QuestionCategory', 'Delete'): 'Permissions.Testing.Category.Delete',
    
    # TestingPaper -> Testing.Paper
    ('TestingPaper', 'View'): 'Permissions.Testing.Paper.View',
    ('TestingPaper', 'Add'): 'Permissions.Testing.Paper.Add',
    ('TestingPaper', 'Edit'): 'Permissions.Testing.Paper.Edit',
    ('TestingPaper', 'Delete'): 'Permissions.Testing.Paper.Delete',
    
    # TestingQuiz -> Testing.Quiz
    ('TestingQuiz', 'View'): 'Permissions.Testing.Quiz.View',
    ('TestingQuiz', 'Add'): 'Permissions.Testing.Quiz.Add',
    ('TestingQuiz', 'Edit'): 'Permissions.Testing.Quiz.Edit',
    ('TestingQuiz', 'Delete'): 'Permissions.Testing.Quiz.Delete',
}

def ensure_using(content, using_statement):
    """
    确保内容中包含指定的 using 语句
    """
    if using_statement in content:
        return content
        
    # 查找最后一个 using 语句的位置
    last_using_index = content.rfind("using ")
    if last_using_index != -1:
        # 找到该行的结束
        end_of_line = content.find("\n", last_using_index) + 1
        # 插入新的 using
        return content[:end_of_line] + using_statement + "\n" + content[end_of_line:]
    else:
        # 如果没有 using (不太可能)，插在最前面
        return using_statement + "\n" + content

def migrate_file(file_path):
    try:
        with open(file_path, 'r', encoding='utf-8') as f:
            content = f.read()
    except Exception as e:
        print(f"  读取失败: {e}")
        return False
        
    original_content = content
    modified = False
    
    # 替换 [AuthorizeFilter("Resource", ActionType.Action)]
    # 正则支持:
    # 1. [AuthorizeFilter("Resource", ActionType.Action)]
    # 2. [AuthorizeFilter(Permissions.Resource, ActionType.Action)]
    pattern = r'\[AuthorizeFilter\((?:\"(\w+)\"|Permissions\.(\w+)),\s*ActionType\.(\w+).*?\)\]'
    
    def replace_match(match):
        # group(1) 是 "Resource" 中的 Resource
        # group(2) 是 Permissions.Resource 中的 Resource
        resource = match.group(1) if match.group(1) else match.group(2)
        action = match.group(3)
        key = (resource, action)
        
        if key in PERMISSION_MAP:
            new_perm = PERMISSION_MAP[key]
            return f'[PermissionAuthorize({new_perm})]'
        else:
            print(f"  [警告] 未找到映射: Resource='{resource}', Action='{action}' 在文件 {os.path.basename(file_path)}")
            return match.group(0) # 保持原样
            
    new_content = re.sub(pattern, replace_match, content)
    
    if new_content != original_content:
        # 添加必要的引用
        new_content = ensure_using(new_content, "using Common.Constants;")
        new_content = ensure_using(new_content, "using API.Filters;") 
        
        # 备份原文件
        backup_path = file_path + ".bak"
        with open(backup_path, 'w', encoding='utf-8') as f:
            f.write(original_content)
            
        # 写入新文件
        with open(file_path, 'w', encoding='utf-8') as f:
            f.write(new_content)
            
        print(f"  [成功] 已修改: {os.path.basename(file_path)}")
        return True
    return False

def main():
    parser = argparse.ArgumentParser(description="迁移 AuthorizeFilter 到 PermissionAuthorize")
    parser.add_argument("target", nargs="?", help="目标目录 (相对于项目根目录或绝对路径)", default=DEFAULT_CONTROLLERS_DIR)
    args = parser.parse_args()

    target_dir = args.target
    # 如果是相对路径，且不是从根目录开始的，尝试拼接
    if not os.path.isabs(target_dir):
         target_dir = os.path.abspath(target_dir)

    print(f"开始扫描目录: {target_dir}")
    if not os.path.exists(target_dir):
        print(f"错误: 目录不存在 {target_dir}")
        return

    count = 0
    skipped = 0
    
    for root, dirs, files in os.walk(target_dir):
        for file in files:
            if file.endswith(".cs"):
                file_path = os.path.join(root, file)
                if migrate_file(file_path):
                    count += 1
                else:
                    skipped += 1
                    
    print(f"\n完成。共修改 {count} 个文件。")

if __name__ == "__main__":
    main()