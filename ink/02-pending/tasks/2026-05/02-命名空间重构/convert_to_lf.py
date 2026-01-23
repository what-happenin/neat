import os

PROJECT_ROOT = r"c:\Users\hongj\source\my-projects\neat\server"

def convert_to_lf(file_path):
    with open(file_path, 'rb') as f:
        content = f.read()
    
    # 替换 CRLF 为 LF
    if b'\r\n' in content:
        new_content = content.replace(b'\r\n', b'\n')
        with open(file_path, 'wb') as f:
            f.write(new_content)
        return True
    return False

def main():
    print("Starting CRLF to LF conversion...")
    count = 0
    for root, dirs, files in os.walk(PROJECT_ROOT):
        for file in files:
            if file.endswith(".cs"):
                file_path = os.path.join(root, file)
                if convert_to_lf(file_path):
                    # print(f"Converted: {file}")
                    count += 1
    
    print(f"Conversion complete. {count} files converted to LF.")

if __name__ == "__main__":
    main()
