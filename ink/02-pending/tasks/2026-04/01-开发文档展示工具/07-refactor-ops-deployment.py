import os

# 定义目录路径
directory = r"c:\Users\hongj\source\my-projects\neat\docs\ops\01-deployment"

# 定义文件重命名和 Frontmatter 映射关系
# 格式: "旧文件名": {"new_name": "新文件名", "title": "新标题", "order": 排序号}
file_mapping = {
    "01-docker-build.md": {
        "new_name": "docker-build-guide.md",
        "title": "Docker 构建指南",
        "order": 10
    },
    "02-manual-deployment.md": {
        "new_name": "manual-deployment-guide.md",
        "title": "手动部署指南",
        "order": 20
    },
    "03-auto-deployment.md": {
        "new_name": "ubuntu-auto-deployment.md",
        "title": "Ubuntu 自动化部署",
        "order": 30
    },
    "04-aliyun-acr-guide.md": {
        "new_name": "aliyun-acr-guide.md",
        "title": "阿里云 ACR 使用指南",
        "order": 40
    },
    "05-migrate-to-neat.md": {
        "new_name": "project-migration-guide.md",
        "title": "项目迁移指南 (DataOrg -> Neat)",
        "order": 50
    },
    "06-ops-command-manual.md": {
        "new_name": "ops-command-reference.md",
        "title": "运维命令速查手册",
        "order": 60
    }
}

def process_files():
    print(f"Processing directory: {directory}")
    if not os.path.exists(directory):
        print("Directory does not exist.")
        return

    # 1. 重命名文件
    for old_name, meta in file_mapping.items():
        old_path = os.path.join(directory, old_name)
        new_path = os.path.join(directory, meta["new_name"])
        
        if os.path.exists(old_path):
            try:
                os.rename(old_path, new_path)
                print(f"Renamed: {old_name} -> {meta['new_name']}")
            except Exception as e:
                print(f"Error renaming {old_name}: {e}")
        elif os.path.exists(new_path):
             print(f"Skipping rename (already renamed): {old_name} -> {meta['new_name']}")
        else:
            print(f"Warning: File not found: {old_name}")

    # 2. 更新 Frontmatter 和 index.md
    index_content = "---\ntitle: 部署运维\norder: 10\nlastUpdated: true\n---\n\n# 部署运维\n\n## 目录\n\n"
    
    # 按照 order 排序处理
    sorted_files = sorted(file_mapping.items(), key=lambda x: x[1]["order"])
    
    for _, meta in sorted_files:
        file_path = os.path.join(directory, meta["new_name"])
        if os.path.exists(file_path):
            update_frontmatter(file_path, meta["title"], meta["order"])
            index_content += f"- [{meta['title']}]({meta['new_name']})\n"

    # 3. 写入 index.md
    index_path = os.path.join(directory, "index.md")
    try:
        with open(index_path, 'w', encoding='utf-8') as f:
            f.write(index_content)
        print("Updated index.md")
    except Exception as e:
        print(f"Error writing index.md: {e}")

def update_frontmatter(file_path, title, order):
    try:
        with open(file_path, 'r', encoding='utf-8') as f:
            lines = f.readlines()
        
        # 寻找 Frontmatter 边界
        start_idx = -1
        end_idx = -1
        if lines and lines[0].strip() == '---':
            start_idx = 0
            for i in range(1, len(lines)):
                if lines[i].strip() == '---':
                    end_idx = i
                    break
        
        new_frontmatter = f"---\ntitle: {title}\norder: {order}\nlastUpdated: true\n---\n"
        
        if start_idx != -1 and end_idx != -1:
            # 替换现有 Frontmatter
            new_content = new_frontmatter + "".join(lines[end_idx+1:])
        else:
            # 如果没有 Frontmatter，直接插入
            new_content = new_frontmatter + "\n" + "".join(lines)
            
        with open(file_path, 'w', encoding='utf-8') as f:
            f.write(new_content)
        print(f"Updated Frontmatter: {os.path.basename(file_path)}")
        
    except Exception as e:
        print(f"Error updating frontmatter for {file_path}: {e}")

if __name__ == "__main__":
    process_files()
