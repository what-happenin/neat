import os
import shutil
import re
import subprocess

# 配置重构映射
MAPPING = {
    "server/Common": "server/Core",
    "server/Model": "server/Domain",
    "server/DBFactory": "server/DataAccess",
    "server/IService": "server/Contracts",
    "server/Service": "server/Services",
    "server/API": "server/Web"
}

# 命名空间和引用替换
# 注意顺序：先替换特殊的，再替换通用的。
# 特别注意：Service -> Services 可能会误伤，所以需要更精确的匹配
CONTENT_REPLACEMENTS = [
    # 移除 Neat. 前缀
    (r'namespace Neat\.', 'namespace '),
    (r'using Neat\.', 'using '),

    # 替换具体项目名称
    (r'namespace Common', 'namespace Core'),
    (r'using Common', 'using Core'),
    
    (r'namespace Model', 'namespace Domain'),
    (r'using Model', 'using Domain'),
    
    (r'namespace DBFactory', 'namespace DataAccess'),
    (r'using DBFactory', 'using DataAccess'),
    
    (r'namespace IService', 'namespace Contracts'),
    (r'using IService', 'using Contracts'),
    
    # Service -> Services 需要小心，避免替换 UserService -> UserServices
    # 匹配 namespace Service (行尾或点)
    (r'namespace Service([\.\s;])', r'namespace Services\1'),
    (r'using Service([\.\s;])', r'using Services\1'),
    
    (r'namespace API', 'namespace Web'),
    (r'using API', 'using Web'),
]

# 项目文件引用替换
PROJECT_REF_REPLACEMENTS = [
    (r'\\Common\\Common\.csproj', r'\\Core\\Core.csproj'),
    (r'\\Model\\Model\.csproj', r'\\Domain\\Domain.csproj'),
    (r'\\DBFactory\\DBFactory\.csproj', r'\\DataAccess\\DataAccess.csproj'),
    (r'\\IService\\IService\.csproj', r'\\Contracts\\Contracts.csproj'),
    (r'\\Service\\Service\.csproj', r'\\Services\\Services.csproj'),
    (r'\\API\\API\.csproj', r'\\Web\\Web.csproj'),
]

ROOT_DIR = r"c:\Users\hongj\source\my-projects\neat"

def run_command(command):
    print(f"Executing: {command}")
    subprocess.run(command, shell=True, check=True)

def replace_in_file(file_path):
    try:
        with open(file_path, 'r', encoding='utf-8') as f:
            content = f.read()
    except UnicodeDecodeError:
        print(f"Skipping binary or non-utf8 file: {file_path}")
        return

    original_content = content
    
    # 1. 命名空间和Using替换
    for pattern, replacement in CONTENT_REPLACEMENTS:
        content = re.sub(pattern, replacement, content)
        
    # 2. csproj/sln 特殊替换
    if file_path.endswith('.csproj') or file_path.endswith('.sln'):
        for pattern, replacement in PROJECT_REF_REPLACEMENTS:
            content = re.sub(pattern, replacement, content)
        
        # 还要处理项目文件名本身的引用，比如 <ProjectReference Include="..\Model\Model.csproj" />
        # 上面的正则已经覆盖了反斜杠的情况，可能还需要覆盖正斜杠
        content = content.replace("Common.csproj", "Core.csproj")
        content = content.replace("Model.csproj", "Domain.csproj")
        content = content.replace("DBFactory.csproj", "DataAccess.csproj")
        content = content.replace("IService.csproj", "Contracts.csproj")
        content = content.replace("Service.csproj", "Services.csproj")
        content = content.replace("API.csproj", "Web.csproj")

    if content != original_content:
        print(f"Updating content: {file_path}")
        with open(file_path, 'w', encoding='utf-8') as f:
            f.write(content)

def rename_directories():
    for old_rel, new_rel in MAPPING.items():
        old_path = os.path.join(ROOT_DIR, old_rel)
        new_path = os.path.join(ROOT_DIR, new_rel)
        
        if os.path.exists(new_path):
            print(f"Target directory already exists: {new_path}, skipping rename.")
            continue

        if os.path.exists(old_path):
            print(f"Renaming directory: {old_path} -> {new_path}")
            try:
                # Try git mv first
                subprocess.run(f'git mv "{old_path}" "{new_path}"', shell=True, check=True)
            except subprocess.CalledProcessError:
                print("git mv failed, falling back to os.rename")
                try:
                    os.rename(old_path, new_path)
                except OSError as e:
                    print(f"os.rename failed: {e}")
        else:
            print(f"Source directory not found: {old_path}")

def rename_project_files():
    # Mapping of new_dir_name -> (old_proj_name, new_proj_name)
    proj_map = {
        "server/Core": ("Common.csproj", "Core.csproj"),
        "server/Domain": ("Model.csproj", "Domain.csproj"),
        "server/DataAccess": ("DBFactory.csproj", "DataAccess.csproj"),
        "server/Contracts": ("IService.csproj", "Contracts.csproj"),
        "server/Services": ("Service.csproj", "Services.csproj"),
        "server/Web": ("API.csproj", "Web.csproj"),
    }

    for rel_dir, (old_name, new_name) in proj_map.items():
        # Check both old and new directory paths
        # If directory rename failed, the file might still be in the old directory
        # If directory rename succeeded, it's in the new directory
        
        # We need to find where the file is
        # Infer directory from MAPPING reverse lookup or checking existence
        
        # Simple approach: Check new dir first (ideal state), then old dir
        dir_path = os.path.join(ROOT_DIR, rel_dir)
        if not os.path.exists(dir_path):
             # Try to find the old directory for this mapping
             for old_r, new_r in MAPPING.items():
                 if new_r == rel_dir:
                     dir_path = os.path.join(ROOT_DIR, old_r)
                     break
        
        if not os.path.exists(dir_path):
            print(f"Directory for project {new_name} not found.")
            continue

        old_file = os.path.join(dir_path, old_name)
        new_file = os.path.join(dir_path, new_name)
        
        if os.path.exists(new_file):
             print(f"Project file already renamed: {new_file}")
             continue

        if os.path.exists(old_file):
            print(f"Renaming project file: {old_file} -> {new_file}")
            try:
                subprocess.run(f'git mv "{old_file}" "{new_file}"', shell=True, check=True)
            except:
                 try:
                    os.rename(old_file, new_file)
                 except OSError as e:
                    print(f"Failed to rename project file {old_file}: {e}")

def process_files():
    # 遍历 server 目录下的所有文件进行内容替换
    server_dir = os.path.join(ROOT_DIR, "server")
    for root, dirs, files in os.walk(server_dir):
        for file in files:
            if file.endswith(('.cs', '.cshtml', '.json', '.csproj', '.sln', '.xml')):
                file_path = os.path.join(root, file)
                try:
                    replace_in_file(file_path)
                except Exception as e:
                    print(f"Failed to process file {file_path}: {e}")
    
    # 也要处理 .sln 文件，通常在 server 根目录
    sln_files = [f for f in os.listdir(server_dir) if f.endswith('.sln')]
    for sln in sln_files:
        try:
            replace_in_file(os.path.join(server_dir, sln))
        except Exception as e:
            print(f"Failed to process sln {sln}: {e}")

def main():
    print("Starting refactoring...")
    
    # 1. 重命名目录
    rename_directories()
    
    # 2. 重命名项目文件
    rename_project_files()
    
    # 3. 替换文件内容
    process_files()
    
    print("Refactoring complete. Please check compilation.")

if __name__ == "__main__":
    main()
