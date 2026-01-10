import os
import shutil
import sys

# Configuration: Paths to delete (relative to project root)
# Modules to DELETE: DataOrg, Learning, Testing
# Modules to KEEP: Apply, Article, Order, Payment, System, Manager, Member, OAuth

PATHS_TO_DELETE = [
    # --- Server Side ---
    # API Controllers
    r"server/API/Controllers/DataOrg",
    r"server/API/Controllers/Learning",
    r"server/API/Controllers/Testing",
    
    # Model Entities
    r"server/Model/Entities/DataOrg",
    r"server/Model/Entities/Learning",
    r"server/Model/Entities/Testing",
    
    # Services
    r"server/Services/DataOrg",
    r"server/Services/Learning",
    r"server/Services/Testing",
    
    # Background Jobs (Related to deleted modules)
    r"server/Services/BackgroundJobs/Jobs/DataOrg",
    r"server/Services/BackgroundJobs/Jobs/Content", # Related to Learning (Content/Course)
    r"server/Services/BackgroundJobs/Jobs/Testing",
    
    # --- Client Side (Admin) ---
    # Pages/Views
    r"admin/src/pages/data-org",
    r"admin/src/pages/learning",
    r"admin/src/pages/testing",
    
    # API Definitions
    # Note: Check if these exist as files or folders
    r"admin/src/api/learning.js",
    r"admin/src/api/testing.js",
    # admin/src/api/data-org.js might not exist or named differently, check imports if needed.
    
    # Router Modules
    r"admin/src/router/modules/data-org.js",
    r"admin/src/router/modules/learning.js",
    r"admin/src/router/modules/testing.js",
]

def get_project_root():
    """
    Determine the project root. 
    Assumes this script is located in docs/02-pending/tasks/05-项目模版化方案/
    """
    script_path = os.path.dirname(os.path.abspath(__file__))
    # Go up 5 levels to reach project root (docs -> 02-pending -> tasks -> 05... -> script)
    # path: c:\Users\hongj\source\my-projects\neat\docs\02-pending\tasks\05-项目模版化方案
    # Level 1: 05-项目模版化方案
    # Level 2: tasks
    # Level 3: 02-pending
    # Level 4: docs
    # Level 5: neat (root)
    root = os.path.abspath(os.path.join(script_path, "../../../../../"))
    return root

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
            print(f"⚪ Not Found   : {rel_path}")
            not_found_count += 1

    print("-" * 50)
    print(f"📊 Summary: {deleted_count} deleted, {not_found_count} not found, {len(errors)} errors.")
    
    if errors:
        print("\n⚠️  Please manually check the following paths:")
        for err in errors:
            print(f"  - {err}")

    print("\n📝 NEXT STEPS (Manual Fixes Required):")
    print("1. [Server] Open 'server/Model/AppDbContext.cs' and remove DbSet<T> properties for deleted entities.")
    print("2. [Server] Open 'server/API/Program.cs' (or Startup.cs) and remove service registrations (AddScoped/AddTransient).")
    print("3. [Server] Check 'server/Model/Profiles/AutoMapperProfile.cs' and remove related maps.")
    print("4. [Client] Open 'admin/src/router/index.js' or 'admin/src/router/config.js' to ensure no broken imports.")
    print("5. [Client] Run 'npm run build' (client) and 'dotnet build' (server) to identify remaining broken references.")

if __name__ == "__main__":
    root_dir = get_project_root()
    
    # Simple safety check: look for specific file to ensure we are in neat root
    if not os.path.exists(os.path.join(root_dir, "Neat.sln")) and not os.path.exists(os.path.join(root_dir, "server")):
         print(f"❌ Error: Could not verify project root at {root_dir}.")
         print("   Please ensure the script is in 'docs/02-pending/tasks/05-项目模版化方案/'")
         sys.exit(1)

    confirm = input(f"⚠️  WARNING: This will PERMANENTLY DELETE business modules from:\n   {root_dir}\n   Are you sure? (Type 'yes' to confirm): ")
    if confirm.lower() == "yes":
        prune_project(root_dir)
    else:
        print("❌ Operation cancelled.")
