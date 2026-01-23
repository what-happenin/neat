import os
import codecs

# 配置
PROJECT_ROOT = r"c:\Users\hongj\source\my-projects\neat\server"
TARGET_FILES = [
    "PaginationList.cs",
    "ResponseMessage.cs"
]
OLD_NAMESPACE = "Core.Helpers"
NEW_NAMESPACE = "Core.Models"

# 属于 Core.Helpers 的其他类（用于判断是否保留 using）
# 如果文件包含这些词，说明还需要 Core.Helpers
OTHER_HELPERS = [
    "EnumHelper", "FileHelper", "HtmlHelper", "ImageHelper", 
    "IpUtils", "JsonHelper", "QRCodeHelper", "TreeHelper", 
    "UtilConvert", "UtilHelper", "VerifyCodeHelper", "FileUtils"
]

def detect_encoding(file_path):
    """检测文件是否带有 BOM，返回对应的 Python encoding 名称"""
    with open(file_path, 'rb') as f:
        raw = f.read(3)
    if raw.startswith(codecs.BOM_UTF8):
        return 'utf-8-sig'
    return 'utf-8'

def update_definition(file_path):
    """修改定义文件中的命名空间"""
    encoding = detect_encoding(file_path)
    with open(file_path, 'r', encoding=encoding) as f:
        content = f.read()
    
    if f"namespace {OLD_NAMESPACE}" in content:
        new_content = content.replace(f"namespace {OLD_NAMESPACE}", f"namespace {NEW_NAMESPACE}")
        with open(file_path, 'w', encoding=encoding) as f:
            f.write(new_content)
        print(f"Updated definition: {file_path} (encoding: {encoding})")
        return True
    return False

def process_file(file_path):
    """处理引用文件"""
    encoding = detect_encoding(file_path)
    with open(file_path, 'r', encoding=encoding) as f:
        content = f.read()
    
    # 检查是否使用了目标类
    uses_target = "PaginationList" in content or "ResponseMessage" in content
    
    if not uses_target:
        return

    lines = content.splitlines()
    has_old_using = False
    has_new_using = False
    old_using_index = -1
    last_using_index = -1
    stop_scanning = False
    
    for i, line in enumerate(lines):
        stripped = line.strip()
        
        # 遇到类/接口定义等结构，停止扫描 using 区域，防止误判方法内的 using 语句
        if (stripped.startswith("public ") or 
            stripped.startswith("internal ") or 
            stripped.startswith("private ") or 
            stripped.startswith("protected ") or 
            stripped.startswith("class ") or 
            stripped.startswith("interface ") or 
            stripped.startswith("record ") or 
            stripped.startswith("struct ") or
            stripped.startswith("enum ")):
            stop_scanning = True

        # 如果已经进入代码主体，且不是 using 语句（或者即使是using但也可能是语句），则不再更新 last_using_index
        # 但我们需要继续检查是否已存在目标 using（以防它在很下面？）
        # 不，通常 using 都在上面。如果上面没有，就在上面插入。
        
        if stop_scanning:
            # 即使停止扫描插入点，我们也确认一下是否已经存在（防止重复添加）
            # 但如果它在代码块里，那不是我们想要的引用。
            # 所以停止扫描后，我们假设后面不会有有效的命名空间引用。
            continue

        if stripped.startswith("using "):
            # 过滤掉 using var ... 和 using (...)
            if "var " in stripped or "(" in stripped:
                continue
                
            last_using_index = i
            if stripped == f"using {OLD_NAMESPACE};":
                has_old_using = True
                old_using_index = i
            if stripped == f"using {NEW_NAMESPACE};":
                has_new_using = True
    
    modified = False
    new_lines = list(lines)
    
    # 策略：如果使用了目标类，必须确保有 NEW_NAMESPACE
    if not has_new_using:
        # 插入新的 using
        insert_pos = last_using_index + 1 if last_using_index >= 0 else 0
        new_lines.insert(insert_pos, f"using {NEW_NAMESPACE};")
        modified = True
        print(f"Added {NEW_NAMESPACE} to {file_path} (encoding: {encoding})")

    # 策略：检查是否可以移除 OLD_NAMESPACE
    # 只有当 (有旧using) 且 (不包含其他 Helper) 时才移除
    if has_old_using:
        needs_helper = False
        for helper in OTHER_HELPERS:
            if helper in content:
                needs_helper = True
                break
        
        if not needs_helper:
            # 移除旧 using
            # 注意：如果刚才插入了行，索引可能偏移，这里简单处理重新读写或者基于内容替换
            # 为简单起见，这里再次处理 content 字符串
            pass 
            # 实际上，精确移除比较麻烦，建议由 IDE 处理 "Remove Unused Usings"
            # 这里我们只负责 "确保代码能跑通"，即添加缺失的引用
            
    if modified:
        with open(file_path, 'w', encoding=encoding) as f:
            f.write("\n".join(new_lines))

def main():
    print("Starting refactoring...")
    
    # 1. 修改定义文件
    for root, dirs, files in os.walk(PROJECT_ROOT):
        for file in files:
            if file in TARGET_FILES:
                file_path = os.path.join(root, file)
                # 确认路径在 Core/Models 下
                if "Core\\Models" in file_path or "Core/Models" in file_path:
                    update_definition(file_path)

    # 2. 扫描并修改所有 .cs 文件
    count = 0
    for root, dirs, files in os.walk(PROJECT_ROOT):
        for file in files:
            if file.endswith(".cs") and file not in TARGET_FILES:
                file_path = os.path.join(root, file)
                try:
                    process_file(file_path)
                    count += 1
                except Exception as e:
                    print(f"Error processing {file_path}: {e}")
    
    print(f"Scanned {count} files.")
    print("Done. Please run 'dotnet build' to verify.")

if __name__ == "__main__":
    main()
