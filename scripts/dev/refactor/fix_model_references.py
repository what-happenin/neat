import os
import re

SERVER_DIR = r"c:\Users\hongj\source\my-projects\neat\server"

REPLACEMENTS = [
    # Model -> Domain replacements (Using plain strings for replace())
    ("namespace Model", "namespace Domain"),
    ("using Model;", "using Domain;"),
    ("using Model.", "using Domain."),
    ("Model.Enums", "Domain.Enums"),
    ("Model.Entities", "Domain.Entities"),
    ("Model.Dtos", "Domain.Dtos"),
]

def replace_in_files():
    print("--- Replacing Model References ---")
    for root, dirs, files in os.walk(SERVER_DIR):
        for file in files:
            if file.endswith(".cs") or file.endswith(".cshtml"):
                file_path = os.path.join(root, file)
                try:
                    with open(file_path, "r", encoding="utf-8") as f:
                        content = f.read()
                    
                    new_content = content
                    for pattern, replacement in REPLACEMENTS:
                        # Direct string replacement
                        new_content = new_content.replace(pattern, replacement)
                    
                    if new_content != content:
                        print(f"Updating {file}")
                        with open(file_path, "w", encoding="utf-8") as f:
                            f.write(new_content)
                except Exception as e:
                    print(f"Failed to read/write {file_path}: {e}")

if __name__ == "__main__":
    replace_in_files()
