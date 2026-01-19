import os

# 定义目录路径
directory = r"c:\Users\hongj\source\my-projects\neat\docs\standards"

# 定义文件名映射关系
mapping = {
    "01-core-principles.md": "core-principles.md",
    "02-api-design-specs.md": "api-design-specs.md",
    "02-coding-standards.md": "coding-standards.md",
    "02-configuration-spec.md": "configuration-spec.md",
    "02-git-workflow-guide.md": "git-workflow-guide.md",
    "04-dev-guidelines.md": "development-guidelines.md",
    "06-container-management-guide.md": "container-management-guide.md",
    "07-directory-structure-and-scripts.md": "directory-structure-scripts.md",
    "08-documentation-guidelines.md": "documentation-guidelines.md"
}

def rename_files():
    print(f"Checking directory: {directory}")
    if not os.path.exists(directory):
        print("Directory does not exist.")
        return

    files = os.listdir(directory)
    print(f"Found {len(files)} files.")

    for filename in files:
        if filename in mapping:
            old_path = os.path.join(directory, filename)
            new_path = os.path.join(directory, mapping[filename])
            try:
                os.rename(old_path, new_path)
                print(f"Renamed: {filename} -> {mapping[filename]}")
            except Exception as e:
                print(f"Error renaming {filename}: {e}")
        else:
            if filename.endswith(".md") and filename != "index.md":
                print(f"Skipping (not in mapping): {filename}")

if __name__ == "__main__":
    rename_files()
