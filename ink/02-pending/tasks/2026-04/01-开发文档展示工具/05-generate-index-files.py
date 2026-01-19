import os

# 目录名称到中文标题的映射表
DIR_TITLE_MAPPING = {
    "standards": "开发规范",
    "ops": "运维手册",
    "architecture": "架构设计",
    "guide": "组件指南",
    "modules": "业务模块",
    "changes": "变更日志",
    
    # Subdirectories
    "identity": "身份认证",
    "00-architecture": "架构设计",
    "02-user-management": "用户管理",
    "01-admin-management": "管理员管理",
    "02-account-module": "账号模块",
    "03-member-ui-refactor": "会员中心重构",
    "data-access": "数据访问",
    "01-architecture": "架构设计",
    "03-seed-data": "种子数据",
    "01-core-setup": "核心组件",
    "07-logging": "日志系统",
    "dataorg": "数据整理",
}

DOCS_DIR = r"c:\Users\hongj\source\my-projects\neat\docs"
IGNORE_DIRS = {".vitepress", "public", "assets", "images", "img"}

def get_title_for_dir(dirname):
    # 1. 精确匹配
    if dirname in DIR_TITLE_MAPPING:
        return DIR_TITLE_MAPPING[dirname]
    
    # 2. 去掉数字前缀尝试匹配 (e.g. "01-architecture" -> "architecture")
    parts = dirname.split("-")
    if parts[0].isdigit():
        clean_name = "-".join(parts[1:])
        if clean_name in DIR_TITLE_MAPPING:
            return DIR_TITLE_MAPPING[clean_name]
            
    # 3. Fallback: 使用目录名，但首字母大写
    return dirname.replace("-", " ").title()

def create_index_file(dir_path):
    dirname = os.path.basename(dir_path)
    title = get_title_for_dir(dirname)
    
    index_path = os.path.join(dir_path, "index.md")
    readme_path = os.path.join(dir_path, "readme.md")
    
    # 如果已存在 index.md 或 readme.md，跳过
    if os.path.exists(index_path) or os.path.exists(readme_path):
        return

    print(f"Creating index.md for {dirname} ({title})")
    
    # 生成子文件列表链接
    links = []
    try:
        items = sorted(os.listdir(dir_path))
        for item in items:
            if item.lower() in ["index.md", "readme.md", ".ds_store"]:
                continue
            
            item_path = os.path.join(dir_path, item)
            if os.path.isdir(item_path):
                links.append(f"- [{get_title_for_dir(item)}]({item}/)")
            elif item.endswith(".md"):
                # 简单读取文件标题或使用文件名
                item_title = item.replace(".md", "")
                links.append(f"- [{item_title}]({item})")
    except Exception as e:
        print(f"Error listing dir {dir_path}: {e}")

    links_str = "\n".join(links)
    
    content = f"""---
title: {title}
order: 999
---

# {title}

欢迎访问 {title} 模块文档。

## 目录

{links_str}
"""
    
    with open(index_path, "w", encoding="utf-8") as f:
        f.write(content)

def main():
    for root, dirs, files in os.walk(DOCS_DIR):
        # 过滤忽略的目录
        dirs[:] = [d for d in dirs if d not in IGNORE_DIRS]
        
        # 只要是目录，就尝试创建 index.md (除了根目录 docs/)
        if root == DOCS_DIR:
            # 根目录已经有 index.md 了，处理子目录
            for d in dirs:
                create_index_file(os.path.join(root, d))
        else:
            # 处理当前遍历到的目录
            create_index_file(root)

if __name__ == "__main__":
    main()
