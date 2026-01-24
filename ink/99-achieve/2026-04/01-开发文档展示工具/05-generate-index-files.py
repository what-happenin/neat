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
    "01-authentication": "身份认证",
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
    
    # System Module
    "system": "系统模块",
    "01-menu-permission": "菜单权限",
    "02-organization": "组织架构",
    "02-request-logging": "请求日志",
    "03-theme-replacement": "主题样式",
    "04-task-center": "任务中心",
    "05-api-design-refactor": "API 设计",
    "06-logo-design": "Logo 设计",
    
    # Guide
    "getting-started": "快速开始",
    "directory-structure": "目录结构",
    "configuration": "配置说明",
    "01-core-setup": "核心组件",
    "02-task-scheduling": "任务调度",
    "03-ocr-integration": "OCR 集成",
    "04-data-import-export": "数据导入导出",
    "05-realtime-events": "实时事件",
    "06-http-client": "HTTP 客户端",
    "08-file-storage": "文件存储",
    "09-localization": "国际化",
    "10-exception-handling": "异常处理",
    "11-security": "安全模块",
    "12-caching": "缓存系统",
    "13-id-generator": "ID 生成器",
    "14-ai-integration": "AI 集成",
    "15-configuration": "配置管理",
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
    
    # Force update index.md if it exists, to ensure title is correct
    # But preserve manual content if possible? No, user wants to fix titles.
    # Let's just overwrite for now as these are generated files.
    
    print(f"Updating index.md for {dirname} ({title})")
    
    # 生成子文件列表链接
    links = []
    try:
        items = sorted(os.listdir(dir_path))
        for item in items:
            if item.lower() in ["index.md", "readme.md", ".ds_store"]:
                continue
            
            # Skip images/assets
            if item.lower() in ["images", "assets", "img", "public"]:
                continue

            item_path = os.path.join(dir_path, item)
            if os.path.isdir(item_path):
                links.append(f"- [{get_title_for_dir(item)}]({item}/)")
            elif item.endswith(".md"):
                # 简单读取文件标题或使用文件名
                item_title = item.replace(".md", "")
                # Try to get title from mapping if it's a known file (like getting-started.md)
                mapped_title = get_title_for_dir(item_title)
                if mapped_title != item_title.replace("-", " ").title():
                     item_title = mapped_title
                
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
