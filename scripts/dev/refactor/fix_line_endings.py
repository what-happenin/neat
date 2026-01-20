import os
import sys

SERVER_DIR = r"c:\Users\hongj\source\my-projects\neat\server"
EXTENSIONS = {'.cs', '.csproj', '.sln', '.json', '.md', '.xml', '.js', '.ts', '.vue', '.html', '.css', '.editorconfig', '.gitignore'}

def convert_to_lf(file_path):
    try:
        with open(file_path, 'rb') as f:
            content = f.read()
        
        # Check if it has CRLF
        if b'\r\n' in content:
            new_content = content.replace(b'\r\n', b'\n')
            with open(file_path, 'wb') as f:
                f.write(new_content)
            # print(f"Fixed: {file_path}")
            return True
        return False
    except Exception as e:
        print(f"Error processing {file_path}: {e}")
        return False

def main():
    print(f"Scanning {SERVER_DIR} for CRLF line endings...", flush=True)
    if not os.path.exists(SERVER_DIR):
        print(f"Error: Directory {SERVER_DIR} does not exist!", flush=True)
        return

    count = 0
    fixed_count = 0
    for root, dirs, files in os.walk(SERVER_DIR):
        # Skip .git and bin/obj directories
        if '.git' in root or os.sep + 'bin' in root or os.sep + 'obj' in root:
            continue
            
        for file in files:
            ext = os.path.splitext(file)[1].lower()
            if ext in EXTENSIONS:
                file_path = os.path.join(root, file)
                count += 1
                if convert_to_lf(file_path):
                    fixed_count += 1
                    if fixed_count % 100 == 0:
                        print(f"Fixed {fixed_count} files...", flush=True)
    
    print(f"Scan complete. Scanned {count} files. Fixed {fixed_count} files.", flush=True)

if __name__ == "__main__":
    main()
