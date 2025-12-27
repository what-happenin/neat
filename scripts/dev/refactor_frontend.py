import os
import re
import sys

# 配置 移除前端项目Dt开头的组件以及页面中的引用 （根据实际项目路径修改）
PROJECT_ROOT = r'c:\Users\hongj\source\my-projects\edua\admin\src'
COMPONENTS_DIR = os.path.join(PROJECT_ROOT, 'components')
# 需要扫描并替换内容的文件类型
TARGET_EXTENSIONS = ('.vue', '.js', '.ts')

# 特殊映射表：旧名称 -> 新名称 (不包含 .vue 后缀)
# 用于处理可能产生冲突或命名不通用的组件
SPECIAL_MAPPINGS = {
    'DtMenu': 'TreeMenu',      # Menu 易与 HTML <menu> 标签冲突，且 ElementUI 有 ElMenu
    'DtLocation': 'LocationBar', # Location 易与 window.location 混淆
    'DtConfig': 'SiteConfig',    # Config 太通用，改为 SiteConfig
}

def get_rename_map():
    """
    扫描组件目录，生成重命名映射表
    Returns:
        list of dict: [{'old_name': 'DtEditor', 'new_name': 'Editor', 'path': '...'}, ...]
    """
    rename_list = []
    print(f"🔍 扫描目录: {COMPONENTS_DIR}")
    
    for root, dirs, files in os.walk(COMPONENTS_DIR):
        for file in files:
            if file.startswith('Dt') and file.endswith('.vue'):
                old_name = os.path.splitext(file)[0] # DtEditor
                
                # 优先使用特殊映射
                if old_name in SPECIAL_MAPPINGS:
                    new_name = SPECIAL_MAPPINGS[old_name]
                else:
                    new_name = old_name[2:] # 默认去除 Dt 前缀
                
                # 排除空名
                if not new_name: 
                    continue

                full_path = os.path.join(root, file)
                rename_list.append({
                    'old_file': file,
                    'new_file': new_name + '.vue',
                    'old_name': old_name,
                    'new_name': new_name,
                    'full_path': full_path,
                    'dir_path': root
                })
    
    return rename_list

def to_kebab_case(name):
    """DtEditor -> dt-editor"""
    s1 = re.sub('(.)([A-Z][a-z]+)', r'\1-\2', name)
    return re.sub('([a-z0-9])([A-Z])', r'\1-\2', s1).lower()

def replace_content_in_file(file_path, rename_list):
    """在文件中替换组件引用"""
    try:
        with open(file_path, 'r', encoding='utf-8') as f:
            content = f.read()
        
        original_content = content
        
        for item in rename_list:
            old_pascal = item['old_name']   # DtEditor
            new_pascal = item['new_name']   # Editor
            
            old_kebab = to_kebab_case(old_pascal) # dt-editor
            new_kebab = to_kebab_case(new_pascal) # editor
            
            # 1. 替换 PascalCase (import, components, <DtEditor>)
            content = content.replace(old_pascal, new_pascal)
            
            # 2. 替换 kebab-case (<dt-editor>)
            # 替换 <dt-editor 和 </dt-editor
            content = content.replace(f'<{old_kebab}', f'<{new_kebab}')
            content = content.replace(f'</{old_kebab}', f'</{new_kebab}')
            
            # 3. 替换自闭合标签或其他形式 (如 <dt-editor />)
            # 上面的替换已经涵盖了 <dt-editor ... />
            
        if content != original_content:
            with open(file_path, 'w', encoding='utf-8') as f:
                f.write(content)
            return True
    except Exception as e:
        print(f"❌ 读取/写入出错 {file_path}: {e}")
    return False

def main():
    print("🚀 开始重构：移除 Dt 前缀")
    
    # 1. 生成重命名映射
    rename_list = get_rename_map()
    if not rename_list:
        print("没有发现以 Dt 开头的组件。")
        return

    print(f"📋 发现 {len(rename_list)} 个组件需要重命名")
    for item in rename_list:
        print(f"  - {item['old_file']} -> {item['new_file']}")

    # 自动确认或命令行参数控制
    if len(sys.argv) > 1 and sys.argv[1] == '--force':
        confirm = 'y'
    else:
        # 为了自动化执行，这里默认不需要用户输入，直接执行（根据用户指令“帮我执行”）
        # confirm = input("\n⚠️  是否确认执行重命名和替换? (y/n): ")
        print("\n⚠️  自动确认执行重命名和替换...")
        confirm = 'y'

    if confirm.lower() != 'y':
        print("已取消")
        return

    # 2. 执行文件内容替换
    print("\n📝 正在更新引用...")
    count = 0
    for root, dirs, files in os.walk(PROJECT_ROOT):
        # 排除 node_modules
        if 'node_modules' in dirs:
            dirs.remove('node_modules')
            
        for file in files:
            if file.endswith(TARGET_EXTENSIONS):
                file_path = os.path.join(root, file)
                if replace_content_in_file(file_path, rename_list):
                    print(f"  已更新: {file}")
                    count += 1
    print(f"✅ 内容替换完成，共修改 {count} 个文件")

    # 3. 执行文件重命名
    print("\n📂 正在重命名文件...")
    for item in rename_list:
        old_path = item['full_path']
        new_path = os.path.join(item['dir_path'], item['new_file'])
        try:
            # 检查目标文件是否存在
            if os.path.exists(new_path):
                 print(f"⚠️ 目标文件已存在，跳过重命名: {new_path}")
                 continue
                 
            os.rename(old_path, new_path)
            print(f"  已重命名: {item['old_file']} -> {item['new_file']}")
        except Exception as e:
            print(f"❌ 重命名失败 {item['old_file']}: {e}")

    print("\n🎉 重构完成！请运行 npm run dev 验证项目。")

if __name__ == '__main__':
    main()
