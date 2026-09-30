# -*- coding: utf-8 -*-
# =============================================================================
# 模板裁剪脚本 · 【已归档，当前不可直接运行】
#
# 来源：从 git 历史抢救恢复。原路径 scripts/dev/prune_template.py，
#       在 2026-02-14 的提交 65b9ddb 中随整个 scripts/dev/ 目录被删除。
#       恢复命令：git show 65b9ddb~1:scripts/dev/prune_template.py
#
# ⚠️ 为什么现在不能用：下面 PATHS_TO_DELETE 里全是【旧目录布局】，直接运行会
#    逐条命中 "Not Found"，等于什么都没删。启用前必须按下表重映射：
#
#       server/API/                   ->  server/Web/
#       server/Model/{Entities,Dtos,Enums,Profiles}/
#                                     ->  server/Domain/…
#       server/Model/AppDbContext.cs  ->  server/DataAccess/Database/AppDbContext.cs
#       server/IServices/             ->  server/Contracts/
#       admin/src/                    ->  clients/admin/src/
#
# 🔧 后置原因：项目目录结构还计划再重构一轮，现在改路径会白改一遍。
#    等结构稳定后再启用；届时除重映射外还需补上：
#      1. --dry-run 预览（只打印将删清单，不实际删除）
#      2. 幂等执行（重复运行不报错）
#      3. 分支护栏：当前分支不是 template-prune 时拒绝执行
#      4. 删除后自动调 dotnet build 验证，避免删完才发现编译不过
#      5. Windows GBK 控制台打印下方 emoji 会抛 UnicodeEncodeError，
#         需先 sys.stdout.reconfigure(encoding='utf-8')
#
# ✅ 可沿用的部分：PATHS_TO_DELETE 对 DataOrg / Learning / Testing 三域的划分与
#    SOP §2.1 一致，这三域的重映射只是改前缀。
#
# ⚠️ 但裁剪范围本身需要重议：SOP §2.1 写于 v0.0.5 时期，只覆盖了 11 个业务域，
#    而现行 server/Web/Controllers 下已有 13 个：
#       SOP 保留（8）：System, Manager, OAuth, Member, Payment, Article, Order, Apply
#       SOP 删除（3）：DataOrg, Learning, Testing
#       ❗ SOP 未表态（2）：Notification, OpenApi
#    Notification 是 v0.0.6 的事件总线/通知中心新增域，晚于 v0.0.5-template 快照，
#    所以 SOP 里根本没提到它。启用本脚本前必须先定这两个域归底座还是归壳，
#    否则裁剪结果会不确定（Notification 与权限/消息链路有耦合，误删会连带影响底座）。
#
# 📖 配套文档（注意：这两份里的路径同样是旧布局，启用时一并修正）
#    clients/docs/architecture/template/project-template-sop.md      快照裁剪法 SOP
#    clients/docs/architecture/template/manual-cleanup-checklist.md  六类手工清理残留点
# =============================================================================
"""
Neat Project Template Pruning Script
====================================
Version: 2.0
Python Required: 3.6+

Description:
    This script automates the removal of specific business modules from the Neat project
    to create a clean "template" version. It deletes directories and files defined in
    the PATHS_TO_DELETE constant.

Usage:
    python scripts/template/prune_template.py

    (Run this from the project root or the script directory)

Author: Allen Hong
"""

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

    # Model Dtos
    r"server/Model/Dtos/DataOrg",
    r"server/Model/Dtos/Learning",
    r"server/Model/Dtos/Testing",

    # Model Enums
    r"server/Model/Enums/Learning",
    r"server/Model/Enums/Testing",

    # Services
    r"server/Services/DataOrg",
    r"server/Services/Learning",
    r"server/Services/Testing",

    # IServices (Interfaces)
    r"server/IServices/DataOrg",
    r"server/IServices/Learning",
    r"server/IServices/Testing",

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
    Assumes this script is located in scripts/template/
    """
    script_path = os.path.dirname(os.path.abspath(__file__))
    # Go up 2 levels to reach project root
    # path: <repo>/scripts/template
    # Level 1: template
    # Level 2: scripts
    # Level 3: repo root
    root = os.path.abspath(os.path.join(script_path, "../../"))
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
         print("   Please ensure the script is in 'scripts/template/'")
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
