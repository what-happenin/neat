# DevOps Documentation Reorganization Plan

## 1. Overview

This plan aims to optimize the `dev-ops` documentation directory by:
1.  **Simplifying the Structure**: Using clear, simple English directory names.
2.  **Removing Duplicates**: Consolidating redundant troubleshooting and deployment guides.
3.  **Standardizing Naming**: Ensuring all documentation uses the `neat-` prefix for project resources (containers, services, etc.).
4.  **Archiving**: Moving non-final, temporary, or outdated documents to `01-pending` or `02-temp`.

## 2. Target Directory Structure (`03-organized/dev-ops`)

We will flatten and rename the directories to be more intuitive.

```text
dev-ops/
├── 01-deployment/           # Core deployment guides (Build, Manual, Auto)
│   ├── 01-docker-build.md   # Optimized from 02-build/01-asp-net-docker构建指南.md
│   ├── 02-manual-deploy.md  # Optimized from 03-deploy-guide/01-手动通用部署指南.md
│   └── 03-auto-update.md    # Optimized from 03-deploy-guide/02-自动部署与更新指南.md
├── 02-https/                # HTTPS & SSL Configuration
│   ├── 01-hub-access.md     # Optimized from 04-https-ssl/01-接入hub-https配置指南.md
│   └── 02-standalone.md     # Optimized from 04-https-ssl/02-独立部署-https配置指南.md
├── 03-maintenance/          # System maintenance (if distinct from app updates)
│   └── 01-system-update.md  # (Optional) If strictly about OS updates
└── 04-troubleshooting/      # Single authoritative troubleshooting guide
    └── 01-guide.md          # Optimized from 06-troubleshooting/04-项目故障排查指南.md
```

## 3. Action Items

### 3.1. Files to Move to `02-temp` (Temporary/Task Context)
These files are "prompts" or "task descriptions" and not permanent documentation.
- `01-requirements/01-部署发布需求.md`
- `01-requirements/02-自动化部署需求.md`
- `01-requirements/03-部署配置增加项目前缀.md`

### 3.2. Files to Move to `01-pending` (Drafts/Duplicates for Review)
These files contain useful info but are duplicates or need heavy editing before merging.
- `06-troubleshooting/01-常见问题排查指南.md` (Duplicate content, older version)
- `06-troubleshooting/02-docker部署运维常见问题.md` (Duplicate content)
- `06-troubleshooting/03-项目部署问题总结.md` (Draft status)
- `05-maintenance/01-ubuntu系统更新指南.md` (Heavily overlaps with Auto Deployment)

### 3.3. Content Refinement Tasks
- **Update Prefixes**: Ensure `neat-api`, `neat-gateway`, `neat-sqlserver` are used consistently in all retained docs.
- **Consolidate Troubleshooting**: Merge any unique tips from the moved troubleshooting docs into `04-troubleshooting/01-guide.md`.
- **Standardize Deployment**: Ensure the "Auto Update" guide is the single source of truth for application updates.

## 4. Execution Steps

1.  Move `01-requirements` files to `../../02-temp/dev-ops-reqs/`.
2.  Move redundant troubleshooting files to `../../01-pending/dev-ops-drafts/`.
3.  Rename/Restructure `03-organized/dev-ops` directories.
4.  (Future) Edit the files in the new structure to apply the `neat-` prefix standardization.
