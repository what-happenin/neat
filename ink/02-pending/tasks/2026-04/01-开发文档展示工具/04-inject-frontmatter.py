import os
import re

DOCS_DIR = r"c:\Users\hongj\source\my-projects\neat\docs"

# 目录名称映射 (用于生成 index.md)
DIR_MAP = {
    "standards": "开发规范",
    "guide": "组件指南",
    "architecture": "架构设计",
    "modules": "业务模块",
    "ops": "运维手册",
    "changes": "变更记录",
    
    # Guide 子目录
    "01-core-setup": "核心组件",
    "02-task-scheduling": "任务调度",
    "03-ocr-integration": "OCR 集成",
    "04-data-import-export": "数据导入导出",
    "05-realtime-events": "实时事件",
    "06-http-client": "HTTP 客户端",
    "07-logging": "日志系统",
    "08-file-storage": "文件存储",
    "09-localization": "国际化",
    "10-exception-handling": "异常处理",
    "11-security": "安全模块",
    "12-caching": "缓存系统",
    "13-id-generator": "ID 生成器",
    "14-ai-integration": "AI 集成",
    "15-configuration": "配置管理",

    # Architecture 子目录
    "data-access": "数据访问",
    "01-architecture": "架构设计",
    "02-data-permission": "数据权限",
    "03-seed-data": "种子数据",
    "04-migration": "数据库迁移",
    "06-read-write-splitting": "读写分离",
    "07-multi-database": "多库支持",

    # Ops 子目录
    "01-deployment": "部署指南",
    "02-hub-https": "HTTPS 配置",
    "03-troubleshooting": "故障排查",
    
    # Modules 子目录
    "dataorg": "数据组织",
    "identity": "身份认证",
    "learning": "学习中心",
    "system": "系统管理",
    "testing": "题库系统",
}

def inject_frontmatter(file_path):
    try:
        with open(file_path, 'r', encoding='utf-8') as f:
            content = f.read()

        # 检查是否已有 title
        if re.match(r'^---\s+[\s\S]*?title:', content):
            print(f"Skipped (Existing Title): {file_path}")
            return

        # 提取 H1
        h1_match = re.search(r'^#\s+(.+?)(\r|\n|$)', content, re.MULTILINE)
        title = ""
        if h1_match:
            title = h1_match.group(1).strip()
        else:
            # 使用文件名
            filename = os.path.basename(file_path)
            title = os.path.splitext(filename)[0]

        # 构造 Frontmatter
        frontmatter = f"---\ntitle: {title}\n---\n\n"
        
        # 如果文件开头已有 Frontmatter 但没有 title (不常见，但为了健壮性)
        if content.startswith('---'):
             # 简单起见，这里假设如果没有 title，就重新插入一个完整的 block 或者追加
             # 但为了安全，如果已有 Frontmatter 我们最好先手动处理或使用更复杂的解析。
             # 这里只处理没有 Frontmatter 的情况
             print(f"Skipped (Existing Frontmatter): {file_path}")
             return

        new_content = frontmatter + content
        
        with open(file_path, 'w', encoding='utf-8') as f:
            f.write(new_content)
            
        print(f"Injected: {title} -> {os.path.basename(file_path)}")
        
    except Exception as e:
        print(f"Error processing {file_path}: {e}")

def create_index_for_dirs():
    for root, dirs, files in os.walk(DOCS_DIR):
        dir_name = os.path.basename(root)
        
        # 如果当前目录在映射表中
        if dir_name in DIR_MAP:
            index_path = os.path.join(root, 'index.md')
            readme_path = os.path.join(root, 'readme.md')
            
            # 如果已经有 index.md 或 readme.md，跳过
            if os.path.exists(index_path) or os.path.exists(readme_path) or os.path.exists(readme_path.upper()):
                continue
                
            # 创建 index.md
            title = DIR_MAP[dir_name]
            content = f"""---
title: {title}
---

# {title}

{title} 目录下的文档列表。
"""
            with open(index_path, 'w', encoding='utf-8') as f:
                f.write(content)
            print(f"Created Index: {index_path} ({title})")

def main():
    # 1. 为所有 md 文件注入 Frontmatter
    for root, dirs, files in os.walk(DOCS_DIR):
        for file in files:
            if file.endswith('.md') and file.lower() not in ['index.md', 'readme.md']:
                inject_frontmatter(os.path.join(root, file))

    # 2. 为目录创建 index.md (如果需要)
    create_index_for_dirs()

if __name__ == "__main__":
    main()
