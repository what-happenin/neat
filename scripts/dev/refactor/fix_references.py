import os
import re

SERVER_DIR = r"c:\Users\hongj\source\my-projects\neat\server"

REPLACEMENTS = [
    # Model -> Domain
    ("Model.Abstractions", "Domain.Abstractions"),
    ("Model.Enums", "Domain.Enums"),
    ("Model.Entities", "Domain.Entities"),
    ("Model.Dtos", "Domain.Dtos"),
    
    # Common -> Core
    ("namespace Common", "namespace Core"),
    ("using Common;", "using Core;"),
    ("using Common.", "using Core."),
    ("Common.Enums", "Core.Enums"),
    ("Common.Helpers", "Core.Helpers"),
    ("Common.Extensions", "Core.Extensions"),
    ("Common.Constants", "Core.Constants"),
    ("Common.Exceptions", "Core.Exceptions"),
    ("Common.Infrastructure", "Core.Infrastructure"),
    ("Common.Options", "Core.Options"),
    ("DBFactory", "DataAccess"),
    ("using API.", "using Web."),
    ("namespace API.", "namespace Web."),
    ("Model.OAuth", "Domain.OAuth"),
    ("DBFactory.Seeders", "DataAccess.Seeders"),
    ("IServices", "Contracts"),
    ("using Model;", "using Domain;"),
    ("namespace Model", "namespace Domain"),
]

def replace_in_files():
    print("--- Replacing References (Model->Domain, Common->Core) ---")
    count = 0
    for root, dirs, files in os.walk(SERVER_DIR):
        for file in files:
            if file.endswith(".cs") or file.endswith(".cshtml"):
                file_path = os.path.join(root, file)
                count += 1
                try:
                    with open(file_path, "r", encoding="utf-8") as f:
                        content = f.read()
                    
                    new_content = content
                    for pattern, replacement in REPLACEMENTS:
                        if pattern in new_content:
                            # print(f"Found {pattern} in {file}")
                            new_content = new_content.replace(pattern, replacement)
                    
                    if new_content != content:
                        print(f"Updating {file}")
                        with open(file_path, "w", encoding="utf-8") as f:
                            f.write(new_content)
                except Exception as e:
                    print(f"Failed to read/write {file_path}: {e}")
    print(f"Scanned {count} files.")

if __name__ == "__main__":
    replace_in_files()
