import os
import re

SERVER_DIR = r"c:\Users\hongj\source\my-projects\neat\server"

REPLACEMENTS = [
    (r"namespace Contractss", "namespace Contracts"),
    (r"using Contractss", "using Contracts"),
    (r"namespace IServices", "namespace Contracts"),
    (r"using IServices", "using Contracts"),
    # API -> Web, carefully
    (r"namespace API", "namespace Web"),
    (r"using API;", "using Web;"),
    (r"using API\.", "using Web."),
]

def replace_in_files():
    print("--- Replacing Text in Files ---")
    for root, dirs, files in os.walk(SERVER_DIR):
        for file in files:
            if file.endswith(".cs"):
                file_path = os.path.join(root, file)
                try:
                    with open(file_path, "r", encoding="utf-8") as f:
                        content = f.read()
                    
                    new_content = content
                    for pattern, replacement in REPLACEMENTS:
                        # Simple string replace for now, or regex if needed
                        # Using string replace is safer for explicit strings
                        # But for "using API" we need to be careful.
                        # The list above uses regex-like strings but I will use replace if strict match, 
                        # or regex if needed.
                        
                        # Let's use regex for safety
                        if "API" in pattern:
                             # \b ensures word boundary
                             regex_pattern = r"\b" + re.escape(pattern.replace("namespace ", "").replace("using ", "").replace(";", "").replace(".", "")) + r"\b"
                             # Actually, let's just stick to the specific patterns I defined
                             pass

                    # Direct replacements
                    new_content = re.sub(r"\bnamespace Contractss\b", "namespace Contracts", new_content)
                    new_content = re.sub(r"\busing Contractss\b", "using Contracts", new_content)
                    
                    new_content = re.sub(r"\bnamespace IServices\b", "namespace Contracts", new_content)
                    new_content = re.sub(r"\busing IServices\b", "using Contracts", new_content)
                    
                    # API -> Web
                    # namespace API { -> namespace Web {
                    new_content = re.sub(r"\bnamespace API\b", "namespace Web", new_content)
                    # using API; -> using Web;
                    new_content = re.sub(r"\busing API\b", "using Web", new_content)
                    
                    if new_content != content:
                        print(f"Updating {file}")
                        with open(file_path, "w", encoding="utf-8") as f:
                            f.write(new_content)
                except Exception as e:
                    print(f"Failed to read/write {file_path}: {e}")

if __name__ == "__main__":
    replace_in_files()
