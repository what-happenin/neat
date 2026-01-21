# -*- coding: utf-8 -*-
"""
Neat Project Template Pruning Script
====================================
Version: 2.2 (Updated with auto-cleaning and additional paths)
Python Required: 3.6+

Description:
    This script automates the removal of specific business modules from the Neat project
    to create a clean "template" version. It deletes directories and files defined in
    the PATHS_TO_DELETE constant.
    It also proactively cleans up source code (using directives, DbContext).

Usage:
    python scripts/dev/prune_template.py

    (Run this from the project root or the script directory)

Author: Allen Hong
"""

import os
import shutil
import sys
import re

# Configuration: Paths to delete (relative to project root)
# Modules to DELETE: DataOrg, Learning, Testing
# Modules to KEEP: Apply, Article, Order, Payment, System, Manager, Member, OAuth, Notification

PATHS_TO_DELETE = [
    # --- Server Side ---
    # API Controllers
    r"server/Web/Controllers/DataOrg",
    r"server/Web/Controllers/Learning",
    r"server/Web/Controllers/Testing",
    
    # Domain Entities
    r"server/Domain/Entities/DataOrg",
    r"server/Domain/Entities/Learning",
    r"server/Domain/Entities/Testing",

    # Domain Dtos
    r"server/Domain/Dtos/DataOrg",
    r"server/Domain/Dtos/Learning",
    r"server/Domain/Dtos/Testing",

    # Domain Enums
    r"server/Domain/Enums/Learning",
    r"server/Domain/Enums/Testing",

    # Domain Profiles
    r"server/Domain/Profiles/DataOrg",
    r"server/Domain/Profiles/Learning",
    r"server/Domain/Profiles/Testing",
    
    # Services
    r"server/Services/DataOrg",
    r"server/Services/Learning",
    r"server/Services/Testing",
    
    # Contracts (Interfaces)
    r"server/Contracts/DataOrg",
    r"server/Contracts/Learning",
    r"server/Contracts/Testing",
    
    # Background Jobs (Related to deleted modules)
    r"server/Services/BackgroundJobs/Jobs/DataOrg",
    r"server/Services/BackgroundJobs/Jobs/Content", # Related to Learning (Content/Course)
    r"server/Services/BackgroundJobs/Jobs/Testing",
    
    # Core Constants (Permissions)
    r"server/Core/Constants/Permissions.DataOrg.cs",
    r"server/Core/Constants/Permissions.Learning.cs",
    r"server/Core/Constants/Permissions.Testing.cs",
    r"server/Core/Constants/Permissions.Content.cs", # Related to Learning

    # Localization Resources
    r"server/Core/Infrastructure/Localization/Resources/zh-CN/DataOrg.json",
    r"server/Core/Infrastructure/Localization/Resources/zh-CN/Learning.json",
    r"server/Core/Infrastructure/Localization/Resources/zh-CN/Testing.json",
    r"server/Core/Infrastructure/Localization/Resources/en-US/Testing.json",

    # DataAccess Configurations & Extensions
    r"server/DataAccess/Configurations/LearningModuleConfiguration.cs",
    r"server/DataAccess/Configurations/TestingModuleConfiguration.cs",
    r"server/DataAccess/Extensions/DataOrgExtensions.cs",
    r"server/DataAccess/Extensions/LearningExtensions.cs",
    r"server/DataAccess/Extensions/TestingModuleExtensions.cs",

    # --- Client Side (Admin) ---
    # Pages/Views
    r"admin/src/pages/data-org",
    r"admin/src/pages/learning",
    r"admin/src/pages/testing",
    
    # API Definitions
    r"admin/src/api/testing.js",
    # Note: learning.js and data-org.js might not exist or be named differently
]

# Patterns to remove from ALL .cs files
PATTERNS_TO_REMOVE = [
    r"^\s*using\s+Domain\.Entities\.(Learning|Testing|DataOrg);\s*$",
    r"^\s*using\s+Domain\.Dtos\.(Learning|Testing|DataOrg);\s*$",
    r"^\s*using\s+Domain\.Enums\.(Learning|Testing|DataOrg);\s*$",
    r"^\s*using\s+Domain\.Profiles\.(Learning|Testing|DataOrg);\s*$",
    # For GlobalUsings with comments
    r"^\s*//\s*global\s+using\s+Domain\.Entities\.(Learning|Testing|DataOrg);\s*$",
    r"^\s*//\s*global\s+using\s+Domain\.Dtos\.(Learning|Testing|DataOrg);\s*$",
]

def get_project_root():
    """
    Determine the project root. 
    Assumes this script is located in scripts/dev/
    """
    script_path = os.path.dirname(os.path.abspath(__file__))
    root = os.path.abspath(os.path.join(script_path, "../../"))
    return root

def clean_file_content(file_path, patterns):
    """
    Reads a file, removes lines matching any of the regex patterns, and writes it back if changed.
    """
    try:
        with open(file_path, 'r', encoding='utf-8') as f:
            lines = f.readlines()
        
        new_lines = []
        modified = False
        
        for line in lines:
            should_remove = False
            for pattern in patterns:
                if re.match(pattern, line):
                    should_remove = True
                    break
            
            if not should_remove:
                new_lines.append(line)
            else:
                modified = True
        
        if modified:
            with open(file_path, 'w', encoding='utf-8') as f:
                f.writelines(new_lines)
            # print(f"✨ Cleaned content in: {os.path.basename(file_path)}")
            return True
            
    except Exception as e:
        print(f"❌ Error cleaning {file_path}: {e}")
    
    return False

def clean_app_dbcontext(root_path):
    """
    Specifically cleans AppDbContext.cs to remove DbSets and module regions.
    """
    db_context_path = os.path.join(root_path, "server/DataAccess/Database/AppDbContext.cs")
    if not os.path.exists(db_context_path):
        return

    print("🧹 Cleaning AppDbContext.cs ...")
    
    try:
        with open(db_context_path, 'r', encoding='utf-8') as f:
            content = f.read()
        
        # Remove using directives specific to deleted modules (if not caught by general cleaner)
        # Using regex sub for multiline blocks if needed, but line-by-line cleaner handles standard usings.
        # Here we target regions.
        
        # Regex to remove #region ... #endregion blocks for specific modules
        # Pattern: #region 教学模块 (Learning) ... #endregion
        # We need to be careful not to delete nested regions if any (unlikely here)
        
        modules = ["教学模块", "测评模块", "数据组织", "Learning", "Testing", "DataOrg"]
        
        new_lines = []
        skip = False
        lines = content.splitlines(keepends=True)
        
        for line in lines:
            # Simple state machine to skip regions
            if any(m in line for m in modules) and "#region" in line:
                skip = True
                continue
            
            if skip and "#endregion" in line:
                skip = False
                continue
                
            if not skip:
                new_lines.append(line)
        
        # Write back
        with open(db_context_path, 'w', encoding='utf-8') as f:
            f.writelines(new_lines)
            
    except Exception as e:
        print(f"❌ Error cleaning AppDbContext.cs: {e}")

def perform_source_code_cleanup(root_path):
    print("🧹 Starting Source Code Cleanup (removing residual references)...")
    server_path = os.path.join(root_path, "server")
    
    count = 0
    # Walk through all files in server directory
    for root, dirs, files in os.walk(server_path):
        for file in files:
            if file.endswith(".cs"):
                full_path = os.path.join(root, file)
                if clean_file_content(full_path, PATTERNS_TO_REMOVE):
                    count += 1
    
    print(f"✨ Cleaned {count} files.")
    
    # Special handling for AppDbContext
    clean_app_dbcontext(root_path)

def prune_project(root_path):
    print(f"✂️  Starting project pruning from root: {root_path}")
    print(f"⚠️  Modules to DELETE: DataOrg, Learning, Testing")
    print("-" * 50)
    
    deleted_count = 0
    not_found_count = 0
    errors = []

    for rel_path in PATHS_TO_DELETE:
        full_path = os.path.join(root_path, rel_path)
        
        if os.path.exists(full_path):
            try:
                if os.path.isfile(full_path):
                    os.remove(full_path)
                    print(f"✅ Deleted File: {rel_path}")
                elif os.path.isdir(full_path):
                    shutil.rmtree(full_path)
                    print(f"✅ Deleted Dir : {rel_path}")
                deleted_count += 1
            except Exception as e:
                print(f"❌ Error deleting {rel_path}: {e}")
                errors.append(rel_path)
        else:
            # print(f"⚪ Not Found   : {rel_path}")
            not_found_count += 1

    print("-" * 50)
    print(f"📊 Deletion Summary: {deleted_count} deleted, {not_found_count} not found, {len(errors)} errors.")
    
    # Run content cleanup
    perform_source_code_cleanup(root_path)

    print("-" * 50)
    
    if errors:
        print("\n⚠️  Please manually check the following paths:")
        for err in errors:
            print(f"  - {err}")

    print("\n📝 NEXT STEPS (Manual Fixes Required):")
    print("1. [Server] Open 'server/Web/Program.cs' and remove service registrations (AddScoped/AddTransient) for deleted services.")
    print("2. [Client] Open 'admin/src/router/config.js' (or index.js) to remove routes for data-org, learning, testing.")
    print("3. [Client] Run 'npm run build' (client) and 'dotnet build' (server) to identify remaining broken references.")

if __name__ == "__main__":
    root_dir = get_project_root()
    
    # Simple safety check
    if not os.path.exists(os.path.join(root_dir, "Neat.sln")) and not os.path.exists(os.path.join(root_dir, "server")):
         print(f"❌ Error: Could not verify project root at {root_dir}.")
         sys.exit(1)
    
    # Check if we are passing "yes" as an argument (for automation)
    if len(sys.argv) > 1 and sys.argv[1] == "--force":
        confirm = "yes"
    else:
        confirm = input(f"⚠️  WARNING: This will PERMANENTLY DELETE business modules from:\n   {root_dir}\n   Are you sure? (Type 'yes' to confirm): ")
    
    if confirm.lower() == "yes":
        prune_project(root_dir)
    else:
        print("❌ Operation cancelled.")
