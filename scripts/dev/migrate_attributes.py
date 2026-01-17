# -*- coding: utf-8 -*-
"""
权限特性迁移脚本 (Attribute Migration Script)

功能：
    扫描 server/API/Controllers 目录，将旧的 [AuthorizeFilter] 替换为新的 [PermissionAuthorize]。
    
使用方法：
    python migrate_attributes.py
    
说明：
    脚本会根据预定义的映射字典自动替换代码。
    替换前会自动备份文件。
"""

import os
import re

# 路径配置
BASE_DIR = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
CONTROLLERS_DIR = os.path.join(BASE_DIR, "server", "API", "Controllers")

# 权限映射字典 (Legacy Resource + ActionType -> New Permission Key)
# 对应 Permissions.cs 中的定义
PERMISSION_MAP = {
    # System Module
    ('Manager', 'View'): 'Permissions.System.User.View',
    ('Manager', 'Add'): 'Permissions.System.User.Add',
    ('Manager', 'Edit'): 'Permissions.System.User.Edit',
    ('Manager', 'Delete'): 'Permissions.System.User.Delete',
    
    ('ManagerRole', 'View'): 'Permissions.System.Role.View',
    ('ManagerRole', 'Add'): 'Permissions.System.Role.Add',
    ('ManagerRole', 'Edit'): 'Permissions.System.Role.Edit',
    ('ManagerRole', 'Delete'): 'Permissions.System.Role.Delete',
    
    ('ManagerMenu', 'View'): 'Permissions.System.Menu.View',
    ('ManagerMenu', 'Add'): 'Permissions.System.Menu.Add',
    ('ManagerMenu', 'Edit'): 'Permissions.System.Menu.Edit',
    ('ManagerMenu', 'Delete'): 'Permissions.System.Menu.Delete',
    
    ('SysOrg', 'View'): 'Permissions.System.Org.View',
    ('SysOrg', 'Add'): 'Permissions.System.Org.Add',
    ('SysOrg', 'Edit'): 'Permissions.System.Org.Edit',
    ('SysOrg', 'Delete'): 'Permissions.System.Org.Delete',
    
    # Content Module
    ('Article', 'View'): 'Permissions.Content.Article.View',
    ('Article', 'Add'): 'Permissions.Content.Article.Add',
    ('Article', 'Edit'): 'Permissions.Content.Article.Edit',
    ('Article', 'Delete'): 'Permissions.Content.Article.Delete',
    ('Article', 'Audit'): 'Permissions.Content.Article.Audit',
}

def migrate_file(file_path):
    with open(file_path, 'r', encoding='utf-8') as f:
        content = f.read()
        
    original_content = content
    modified = False
    
    # 替换 [AuthorizeFilter("Resource", ActionType.Action)]
    # 正则捕获 Resource 和 Action
    # 示例: [AuthorizeFilter("Manager", ActionType.View)]
    pattern = r'\[AuthorizeFilter\("(\w+)",\s*ActionType\.(\w+)\)\]'
    
    def replace_match(match):
        resource = match.group(1)
        action = match.group(2)
        key = (resource, action)
        
        if key in PERMISSION_MAP:
            new_perm = PERMISSION_MAP[key]
            # 还需要确保引入了 Permissions 命名空间
            return f'[PermissionAuthorize({new_perm})]'
        else:
            print(f"  警告: 未找到映射 {resource}.{action}")
            return match.group(0) # 保持原样
            
    new_content = re.sub(pattern, replace_match, content)
    
    if new_content != original_content:
        # 检查并添加 using Common.Constants;
        if "using Common.Constants;" not in new_content:
            # 插入到最后一个 using 之后
            last_using_index = new_content.rfind("using ")
            if last_using_index != -1:
                end_of_line = new_content.find("\n", last_using_index) + 1
                new_content = new_content[:end_of_line] + "using Common.Constants;\n" + new_content[end_of_line:]
        
        # 备份原文件
        backup_path = file_path + ".bak"
        with open(backup_path, 'w', encoding='utf-8') as f:
            f.write(original_content)
            
        # 写入新文件
        with open(file_path, 'w', encoding='utf-8') as f:
            f.write(new_content)
            
        print(f"已修改: {os.path.basename(file_path)}")
        return True
    return False

def main():
    print(f"开始扫描目录: {CONTROLLERS_DIR}")
    if not os.path.exists(CONTROLLERS_DIR):
        print(f"错误: 目录不存在 {CONTROLLERS_DIR}")
        return

    count = 0
    for root, dirs, files in os.walk(CONTROLLERS_DIR):
        for file in files:
            if file.endswith(".cs"):
                file_path = os.path.join(root, file)
                if migrate_file(file_path):
                    count += 1
                    
    print(f"完成。共修改 {count} 个文件。")

if __name__ == "__main__":
    main()
