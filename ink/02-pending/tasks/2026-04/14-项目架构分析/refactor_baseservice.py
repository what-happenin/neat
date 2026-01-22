import os
import re

PROJECT_ROOT = r"C:\Users\hongj\source\my-projects\neat\server"

def detect_encoding(file_path):
    with open(file_path, 'rb') as f:
        raw = f.read(3)
    if raw == b'\xef\xbb\xbf':
        return 'utf-8-sig'
    return 'utf-8'

def process_file(file_path):
    try:
        encoding = detect_encoding(file_path)
        with open(file_path, 'r', encoding=encoding) as f:
            content = f.read()
        
        original_content = content
        
        # 1. Remove WriteRoRead parameter from definitions
        # Pattern A: Preceded by comma (e.g., ", WriteRoRead w = ...")
        content = re.sub(r',\s*WriteRoRead\s+\w+(\s*=\s*WriteRoRead\.(Read|Write))?', '', content)
        # Pattern B: Single parameter in parentheses (e.g., "(WriteRoRead w = ...)") -> "()"
        content = re.sub(r'\(\s*WriteRoRead\s+\w+(\s*=\s*WriteRoRead\.(Read|Write))?\s*\)', '()', content)
        
        # 2. Remove WriteRoRead argument from calls
        # Pattern A: Preceded by comma (e.g., ", WriteRoRead.Read")
        content = re.sub(r',\s*(writeAndRead\s*:\s*)?WriteRoRead\.(Read|Write)', '', content)
        # Pattern B: Single argument in parentheses (e.g., "(WriteRoRead.Read)") -> "()"
        content = re.sub(r'\(\s*(writeAndRead\s*:\s*)?WriteRoRead\.(Read|Write)\s*\)', '()', content)
        
        # 3. Special handling for BaseService.cs
        if file_path.endswith("BaseService.cs"):
            # Remove ExecuteReadAsync method
            content = re.sub(r'\s*/// <summary>\s*\n\s*/// 封装一个执行器.*?protected async Task<TResult> ExecuteReadAsync.*?\{.*?\n\s*\}\n', '', content, flags=re.DOTALL)
            # Remove ExecuteWriteAsync method
            content = re.sub(r'\s*/// <summary>\s*\n\s*/// 封装一个执行器.*?protected async Task<TResult> ExecuteWriteAsync.*?\{.*?\n\s*\}\n', '', content, flags=re.DOTALL)
            
        if content != original_content:
            print(f"Modifying: {file_path}")
            with open(file_path, 'w', encoding=encoding) as f:
                f.write(content)
                
    except Exception as e:
        print(f"Error processing {file_path}: {e}")

def main():
    if not os.path.exists(PROJECT_ROOT):
        print(f"Path not found: {PROJECT_ROOT}")
        return

    for root, dirs, files in os.walk(PROJECT_ROOT):
        for file in files:
            if file.endswith(".cs"):
                process_file(os.path.join(root, file))

if __name__ == "__main__":
    main()
