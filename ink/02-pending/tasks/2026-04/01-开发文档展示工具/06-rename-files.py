import os
import re
import subprocess

DOCS_DIR = r"c:\Users\hongj\source\my-projects\neat\docs"

# 1. 定义文件名映射表 (手动维护的高质量映射)
# 格式: "原文件名(不含扩展名)": "新文件名(不含扩展名)"
# 注意：不需要包含路径，只需要文件名。如果有重名文件但含义不同，可能需要特殊处理（这里暂假设文件名具有唯一性或通用性）
NAME_MAP = {
    # Standards
    "01-项目核心开发原则": "01-core-principles",
    "02-API接口开发规范": "02-api-design-specs",
    "02-代码开发规范": "02-coding-standards",
    "07-工程目录结构与脚本规范": "07-directory-structure-and-scripts",
    "08-项目文档管理规范": "08-documentation-guidelines",
    "04-template-dev-guidelines": "04-dev-guidelines", # 移除 template
    
    # Guide
    "01-program重构技术方案": "01-program-refactoring",
    "02-消息警告修复": "02-warning-fixes",
    "01-定时任务": "01-scheduled-tasks",
    "01-集成hangfire": "01-hangfire-integration",
    "阿里云ocr接口对接": "aliyun-ocr-integration",
    "02-架构设计方案": "02-arch-design",
    "03-项目适配方案": "03-project-adaptation",
    "04-多格式支持": "04-multi-format-support",
    "01-架构设计方案": "01-arch-design", # 重复项，通用
    "02-外部接口调用方案": "02-external-api-calls",
    "01-NLog日志规范开发文档": "01-nlog-guidelines",
    "02-日志架构方案": "02-logging-arch",
    "04-系统日志开发文档": "04-system-logging",
    "01-优化方案": "01-optimization-plan",
    "02-文件存储开发文档": "02-file-storage-guide",
    "02-文件存储路径规范化 & OSS 切换改造": "02-oss-path-standardization",
    "03-OSS直传功能设计文档": "03-oss-direct-upload",
    "01-后端多语言集成方案": "01-backend-localization",
    "02-前端多语言方案": "02-frontend-localization",
    "02-异常处理机制文档": "02-exception-handling-mechanism",
    "01-安全加密模块开发文档": "01-security-encryption-module",
    "01-开发文档": "01-dev-guide",
    "01-分布式雪花ID集成规范": "01-snowflake-id-specs",
    "01-百炼接口重构定义": "01-bailian-api-refactor",
    "02-通用AI接口开发指南": "02-generic-ai-api-guide",

    # Architecture
    "01-架构设计优化方案": "01-arch-optimization",
    "02-数据访问层开发文档": "02-dal-dev-guide",
    "04-模型层重构优化方案": "04-model-refactoring",
    "00-数据权限架构总览": "00-data-permission-overview",
    "01-数据种子与演示数据管理方案": "01-seed-data-management",
    "02-种子数据开发指南": "02-seed-data-guide",
    "01-读写分离优化方案": "01-read-write-splitting",
    "02-多库与异构数据库支持": "02-multi-db-support",
    
    # Modules & Changes
    "03-model层目录规范和命名空间迁移": "03-model-namespace-migration",
    "01-控制器和服务层优化建议方案": "01-controller-service-optimization",
    "01-service层重构建议": "01-service-refactoring",
    "03-移除dt开头前端组件": "03-remove-dt-components",
    "01-枚举使用方案设计": "01-enum-usage-design",
    "02-枚举使用方案设计-V2": "02-enum-usage-design-v2",
    "03-枚举开发使用指南": "03-enum-dev-guide",
    "01-数据库命名方案": "01-db-naming-convention",
    "01-重名名清单": "01-rename-list",
    "01-项目重命名空间操作指南": "01-namespace-rename-guide",
    "01-前端工程化重构方案": "01-frontend-engineering-refactor",
    "04-阿里云ACR个人版使用指南": "04-aliyun-acr-guide",
    
    # Common / Recursive
    "需求": "requirements",
    "需求文档": "requirements-doc",
    "01-需求文档": "01-requirements-doc",
    "01-需求分析": "01-requirements-analysis",
    "01-需求描述": "01-requirements-desc",
    "01-功能实现规划": "01-feature-planning",
    "01-优化建议": "01-optimization-suggestions",
    "02-优化建议": "02-optimization-suggestions",
    "02-功能优化": "02-feature-optimization",
    "03-功能优化": "03-feature-optimization",
    "测试题目": "test-questions",
    "主题配色说明": "theme-color-scheme",
    "警告错误": "warnings-and-errors",
    "错误": "errors",
    
    # Directories (目录名也需要映射)
    "01-model层目录重构": "01-model-refactoring",
    "重构脚本": "refactor-scripts",
    "02-service层重构": "02-service-refactoring",
    "04-枚举使用方案设计": "04-enum-design",
    "05-数据库引入scheme方案": "05-db-scheme",
    "05-项目重命名": "05-project-rename",
    "06-前端路由模块化和列表提取优化": "06-frontend-routing",
    "01-课程分类优化": "01-course-category-optimization",
    "03-章节内容管理优化": "03-chapter-content-optimization",
    "01-菜单权限": "01-menu-permission",
    "02-请求日志优化": "02-request-logging",
    "03-主题样式替换": "03-theme-replacement",
    "04-任务中心": "04-task-center",
    "05-api接口设计重构": "05-api-design-refactor",
    "06-logo设计": "06-logo-design",
    "01-题库整理工具": "01-question-bank-tool",
    "v1.0-mvp版本实现": "v1.0-mvp",
    "v1.1-准确率与体验": "v1.1-accuracy",
    "02-智能精炼整理": "02-smart-refine",
    "01_mvp基础功能": "01-mvp-features",
    "01_需求文档": "01-requirements",
    "后端接口开发": "backend-api-dev",
    "用户端开发": "client-side-dev",
    "02_问题缺陷": "02-issues",
    "03_测试文件": "03-test-files",
    "01_模块架构规划": "01-module-arch",
    "02_多格式支持": "02-multi-format",
    "测试问题": "test-issues",
    "07_代码重构": "07-code-refactor",
    "08_移动端样式适配": "08-mobile-adaptation",
    "09_拓展功能": "09-extensions",
}

def get_git_mv_command(old_path, new_path):
    return ['git', 'mv', old_path, new_path]

def replace_links_in_file(file_path, replacements):
    try:
        with open(file_path, 'r', encoding='utf-8') as f:
            content = f.read()
        
        new_content = content
        for old_name, new_name in replacements.items():
            # 简单的字符串替换，可能会误伤，但在文档链接上下文中通常可以接受
            # 优化：只替换 (path/to/old_name.md) 或 (old_name.md)
            # 正则匹配 markdown 链接： ]( ... old_name.md ...)
            
            # 1. 替换 URL 编码的中文
            # old_name_encoded = urllib.parse.quote(old_name)
            # new_content = new_content.replace(old_name_encoded, new_name)
            
            # 2. 替换直接中文
            new_content = new_content.replace(old_name, new_name)
            
        if new_content != content:
            with open(file_path, 'w', encoding='utf-8') as f:
                f.write(new_content)
            # print(f"Updated links in: {file_path}")
    except Exception as e:
        print(f"Error updating links in {file_path}: {e}")

def main():
    # 1. 收集所有需要重命名的项 (按路径深度排序，先重命名文件，再重命名目录)
    # 或者：os.walk 是自顶向下，如果重命名了父目录，子目录路径就变了。
    # 策略：先重命名文件，再重命名目录（os.walk topdown=False 可以自底向上）
    
    rename_ops = [] # list of (old_abs_path, new_abs_path, old_name, new_name)
    
    for root, dirs, files in os.walk(DOCS_DIR, topdown=False):
        # 处理文件
        for name in files:
            name_no_ext, ext = os.path.splitext(name)
            if name_no_ext in NAME_MAP:
                new_name = NAME_MAP[name_no_ext] + ext
                rename_ops.append((os.path.join(root, name), os.path.join(root, new_name), name, new_name))
            elif re.search(r'[\u4e00-\u9fa5]', name):
                print(f"Warning: No mapping for file: {name}")

        # 处理目录
        for name in dirs:
            if name in NAME_MAP:
                new_name = NAME_MAP[name]
                rename_ops.append((os.path.join(root, name), os.path.join(root, new_name), name, new_name))
            elif re.search(r'[\u4e00-\u9fa5]', name):
                 print(f"Warning: No mapping for dir: {name}")

    # 2. 构建替换字典 (Old Name -> New Name) 用于内容替换
    # 注意：这里只记录文件名的映射，路径的映射比较复杂，暂只替换文件名引用
    link_replacements = {}
    for op in rename_ops:
        link_replacements[op[2]] = op[3] # name -> new_name
        # 也要支持无扩展名的引用（VitePress支持）
        name_no_ext = os.path.splitext(op[2])[0]
        new_name_no_ext = os.path.splitext(op[3])[0]
        link_replacements[name_no_ext] = new_name_no_ext

    print(f"Found {len(rename_ops)} items to rename.")
    
    # 3. 执行重命名
    for old_path, new_path, old_name, new_name in rename_ops:
        try:
            # print(f"Renaming: {old_name} -> {new_name}")
            # 使用 git mv
            # 注意：git mv 需要相对路径或在仓库根目录下执行
            # 这里简单起见，使用 subprocess 调用
            subprocess.run(['git', 'mv', old_path, new_path], check=True, shell=True)
        except subprocess.CalledProcessError as e:
            print(f"Git mv failed for {old_name}, trying os.rename: {e}")
            try:
                os.rename(old_path, new_path)
            except Exception as ex:
                print(f"Rename failed: {ex}")

    # 4. 更新文件内容链接
    # 重新遍历 docs (因为路径已经变了，需要重新 walk，或者只遍历已知的文件列表？)
    # 简单起见，重新 walk
    print("Updating file links...")
    for root, dirs, files in os.walk(DOCS_DIR):
        for file in files:
            if file.endswith('.md'):
                replace_links_in_file(os.path.join(root, file), link_replacements)

if __name__ == "__main__":
    main()
