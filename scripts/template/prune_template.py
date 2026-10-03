# -*- coding: utf-8 -*-
# =============================================================================
# Neat 模板裁剪脚本 · V4.0（白名单 · 保留式 · 自建迁移基线）
# =============================================================================
# 用法（在项目根或脚本目录均可）：
#     python scripts/template/prune_template.py --dry-run     # 预览：只打印将删/将改，不落盘
#     python scripts/template/prune_template.py               # 正式执行（需当前分支为 template-prune）
#     python scripts/template/prune_template.py --no-build    # 跳过末尾的编译校验与迁移重建
#
# 设计（详见 clients/docs/architecture/{standards/domain-module-convention,template/project-template-sop}.md）：
#   - 白名单：只定义 KEEP_DOMAINS，删除集 = 扫描到的域 − KEEP（新增业务默认被裁，fail-safe）。
#   - 扫描“规范根目录”的按域子文件夹发现域；Foundation/Abstractions/BackgroundJobs 等基础设施不参与。
#   - 删域文件夹 + 按 #region({D}) / // Module: {D} / Add{D}Module() 标记清理 5 类中央残留。
#   - 保留域内部的文件级剔除：孤儿实体（Platform/PlatformAddress）与站点内容整条链路
#     （Sites/SiteDomains/SiteChannels/SiteChannelFields/SiteMenus/SitePayments 及其
#     DTO/契约/服务/控制器/种子/管理端页面）不进入公开模板，见 EXTRA_DROP_FILES / EXTRA_DROP_DIRS。
#   - 保留域里承载"多站点语义"的引用用 `#region (Site)` 标注，由 EXTRA_SCRUB_REGIONS 清扫。
#   - 剪裁产出必须自建迁移基线：删掉主项目历史迁移，按剪裁后的模型重建 InitialCreate，
#     否则剪裁后的迁移文件仍会引用已剪掉的实体。
#   - 分支护栏（非 template-prune 需 --force）、幂等、UTF-8、末尾自动 dotnet build + pnpm build 校验。
#
# 历史：本体承自 V2.0（黑名单），V2.0 曾因 scripts/dev/ 被删而丢失、后从 git 恢复归档；
#       V3.0 改为白名单驱动并修正旧版误删 Jobs/Content 的 bug；
#       V4.0 收敛边界口径（保留域不去实体）、新增剪裁产出迁移基线重建。
# =============================================================================
"""Neat Template Pruning Script (whitelist / keep-only-core)."""

import argparse
import os
import re
import shutil
import subprocess
import sys

# --- Windows GBK 控制台兼容（打印 emoji/中文不炸） ---
try:
    sys.stdout.reconfigure(encoding="utf-8")
    sys.stderr.reconfigure(encoding="utf-8")
except Exception:
    pass

# ---------------------------------------------------------------------------
# 白名单：底座保留域（改这里 = 改底座边界）。删除集 = 扫描到的域 − KEEP。
# ---------------------------------------------------------------------------
KEEP_DOMAINS = {
    # 系统/权限内核
    "System", "Manager", "OAuth", "Notification", "OpenApi",
}

# 删除时要清扫的所有“按域”目录（其下 {D} 子目录/文件随域删除）
DOMAIN_ROOTS = [
    "server/Domain/Entities",
    "server/Domain/Dtos",
    "server/Domain/Enums",
    "server/Domain/Profiles",
    "server/Contracts",
    "server/Services",
    "server/Web/Controllers",
]

# 域的权威判定源：一个业务域必有实体，故以 Domain/Entities 的直接子目录为准
# （避免 Dtos/Login、Profiles/Resolvers 这类非域的辅助子目录被误判为域而误删）
DISCOVER_ROOT = "server/Domain/Entities"

# 这些不是业务域，永远跳过（基础设施/构建产物）
NON_DOMAIN = {
    "Foundation", "Abstractions", "Common", "Config", "Dev", "Areas",
    "BackgroundJobs", "Jobs", "bin", "obj",
}

# 每个被删域还要顺带清理的“次级位置”（{D} 为域名）
SECONDARY_DIR_PATTERNS = [
    "server/Services/BackgroundJobs/Jobs/{D}",
]

# 某些共享目录名与域名不一致，需要额外显式清理
DOMAIN_EXTRA_DROP_DIRS = {
    "Article": ["server/Services/BackgroundJobs/Jobs/Content"],
    "Member": ["server/Services/BackgroundJobs/Jobs/Member"],
}
DOMAIN_EXTRA_DROP_FILES = {
    "Article": ["server/DataAccess/Seeders/System/MenuSeeder.Content.cs"],
}
# 前端：{kebab}=DataOrg->data-org, {lower}=DataOrg->dataorg
ADMIN_DIR_PATTERNS = [
    "clients/admin/src/pages/{kebab}",
]
ADMIN_FILE_PATTERNS = [
    "clients/admin/src/api/{lower}.js",
    "clients/admin/src/api/{kebab}.js",
    "clients/admin/src/router/modules/{kebab}.js",
    "clients/admin/src/router/modules/{lower}.js",
]

# 中央文件（相对根）
APPDBCTX = "server/DataAccess/Database/AppDbContext.cs"
GLOBALUSINGS = ["server/Services/GlobalUsings.cs", "server/Web/GlobalUsings.cs"]
PROGRAM = "server/Web/Program.cs"
EXTENSIONS_DIR = "server/Web/Extensions"

# 额外整体丢弃的目录
#   - Seeders/Demo：demo 种子数据不属于干净底座模板（DemoDataSeeder 未被 DI 注册）
#   - Payment 三件套：支付执行链路（支付宝/微信/余额）与会员、订单强耦合，属业务闭环，
#     不作为公开内核能力发布；支付方式字典（Services/System/PaymentService）随内核保留。
EXTRA_DROP_DIRS = [
    "server/DataAccess/Seeders/Demo",
    "server/Services/Payment",
    "server/Contracts/Payment",
    "server/Web/Controllers/Payment",
    # 支付业务闭环的 DTO 包（支付宝/微信/余额），随支付执行链路一起退出；保留域中已无引用
    "server/Domain/Payment",
    # 保留域内的站点内容退出（阶段2）：站点 / 频道 / 前台菜单页面不进入公开模板
    "clients/admin/src/pages/setting/site",
    "clients/admin/src/pages/setting/channel",
    "clients/admin/src/pages/setting/menu",
]

# 额外丢弃的孤儿实体文件 + 保留域内的站点内容文件。
# 站点层（Sites/SiteDomains/SiteChannels/SiteChannelFields/SiteMenus/SitePayments）虽落在保留域
# System 内部，但不属于系统/权限内核，整条链路退出公开范围。
EXTRA_DROP_FILES = [
    "server/Domain/Entities/System/Platform.cs",
    "server/Domain/Entities/System/PlatformAddress.cs",
    # 实体目录根下遗留的业务模块说明（团队小组/比赛/活动报名/证书），不属于系统内核
    "server/Domain/Entities/团队小组.md",
    "server/Domain/Entities/比赛模块.md",
    "server/Domain/Entities/活动报名模块.md",
    "server/Domain/Entities/证书模块.md",
    # ---- 站点内容退出（阶段2）：实体 ----
    "server/Domain/Entities/System/Sites.cs",
    "server/Domain/Entities/System/SiteDomains.cs",
    "server/Domain/Entities/System/SiteChannels.cs",
    "server/Domain/Entities/System/SiteChannelFields.cs",
    "server/Domain/Entities/System/SiteMenus.cs",
    "server/Domain/Entities/System/SitePayments.cs",
    # ---- 站点内容退出：DTO ----
    "server/Domain/Dtos/System/SitesDto.cs",
    "server/Domain/Dtos/System/SiteDomainsDto.cs",
    "server/Domain/Dtos/System/SiteChannelsDto.cs",
    "server/Domain/Dtos/System/SiteChannelFieldsDto.cs",
    "server/Domain/Dtos/System/SiteMenusDto.cs",
    "server/Domain/Dtos/System/SitePaymentsDto.cs",
    # 注：SiteBaseConfig（平台基础配置：网站名称/LOGO/域名）不在此列。
    # 它是单租户底座必需的平台身份配置，被系统设置页、验证码模板、忘记密码链接三处保留域代码依赖；
    # 命名上的"Site"痕迹归入净室重写批次规范，不作为站点内容退出。
    # ---- 站点内容退出：契约 / 服务 / Profile ----
    "server/Contracts/System/ISiteService.cs",
    "server/Contracts/System/ISiteChannelService.cs",
    "server/Contracts/System/ISiteMenuService.cs",
    "server/Contracts/System/ISitePaymentService.cs",
    "server/Contracts/System/IChannelMenuProvisioner.cs",
    "server/Services/System/SiteService.cs",
    "server/Services/System/SiteChannelService.cs",
    "server/Services/System/SiteMenuService.cs",
    "server/Services/System/SitePaymentService.cs",
    "server/Domain/Profiles/System/SiteProfile.cs",
    # ---- 站点内容退出：控制器 ----
    "server/Web/Controllers/System/SiteController.cs",
    "server/Web/Controllers/System/SiteChannelController.cs",
    "server/Web/Controllers/System/SiteMenuController.cs",
    "server/Web/Controllers/System/SitePaymentController.cs",
    # ---- 站点内容退出：种子 ----
    "server/DataAccess/Seeders/Config/SitesSeeder.cs",
    "server/DataAccess/Seeders/Config/SiteChannelsSeeder.cs",
    "server/DataAccess/Seeders/Config/SiteMenusSeeder.cs",
    # ---- 站点内容退出：管理端 API 客户端 ----
    "clients/admin/src/api/siteMenu.js",
    "clients/admin/src/api/generated/system/api/site-api.ts",
    "clients/admin/src/api/generated/system/api/site-channel-api.ts",
    "clients/admin/src/api/generated/system/api/site-menu-api.ts",
    "clients/admin/src/api/generated/system/api/site-payment-api.ts",
    "clients/admin/src/api/generated/system/model/site-base-config.ts",
    "clients/admin/src/api/generated/system/model/site-channel-fields-dto.ts",
    "clients/admin/src/api/generated/system/model/site-channels-edit-dto.ts",
    "clients/admin/src/api/generated/system/model/site-domains-dto.ts",
    "clients/admin/src/api/generated/system/model/site-menus-edit-dto.ts",
    "clients/admin/src/api/generated/system/model/site-payments-edit-dto.ts",
    "clients/admin/src/api/generated/system/model/sites-edit-dto.ts",
]

# 保留域内需要额外清扫的 `#region (标签)` 块。
# 说明：默认只清扫"被删除的域"对应的 region 标签；`Site` 不是扫描到的域（站点内容落在 System
# 域内部），因此需要在这里显式登记，才能把保留域里承载多站点语义的引用一并清掉。
EXTRA_SCRUB_REGIONS = ["Site"]

# 额外按行清扫：文件 -> 需要删除的整行子串清单。
# 场景：管理端生成式 API 客户端的 barrel（api.ts / model/index.ts）仍导出已被删除的站点模块，
# 不清理会导致前端构建直接失败。
EXTRA_SCRUB_LINES = {
    "clients/admin/src/api/generated/system/api.ts": [
        "export * from './api/site-api';",
        "export * from './api/site-channel-api';",
        "export * from './api/site-menu-api';",
        "export * from './api/site-payment-api';",
    ],
    "clients/admin/src/api/generated/system/model/index.ts": [
        "export * from './site-base-config';",
        "export * from './site-channel-fields-dto';",
        "export * from './site-channels-edit-dto';",
        "export * from './site-domains-dto';",
        "export * from './site-menus-edit-dto';",
        "export * from './site-payments-edit-dto';",
        "export * from './sites-edit-dto';",
    ],
}


def scrub_extra_lines(root, dry):
    """删除指定文件里含指定子串的整行（剪裁产出里的残留导出/引用）。"""
    for rel, needles in EXTRA_SCRUB_LINES.items():
        p = os.path.join(root, rel.replace("/", os.sep))
        if not os.path.exists(p):
            continue
        with open(p, "r", encoding="utf-8-sig") as f:
            lines = f.readlines()
        kept = [ln for ln in lines if not any(n in ln for n in needles)]
        if len(kept) == len(lines):
            continue
        if dry:
            print(f"  \u2736 将清理残留行: {rel}")
            continue
        with open(p, "w", encoding="utf-8", newline="") as f:
            f.writelines(kept)
        print(f"  \u2713 已清理残留行: {rel}")

# 迁移基线与启动工程（剪裁产出重建 InitialCreate 用）
MIGRATIONS_DIR = "server/DataAccess/Migrations"
MIGRATIONS_ARGS = [
    "--project", "server/DataAccess",
    "--startup-project", "server/Web",
    "--context", "AppDbContext",
]


def rebuild_migrations(root, dry):
    """剪裁产出的数据库基线必须自建：删掉主项目历史迁移，按剪裁后的模型重建 InitialCreate。
    主项目的历史迁移保持不变（剪裁是单向快照，不回头影响主干）。"""
    if not os.path.isdir(os.path.join(root, MIGRATIONS_DIR.replace("/", os.sep))):
        print(f"  \u2139\ufe0f 未找到迁移目录 {MIGRATIONS_DIR}，跳过迁移重建。")
        return True
    if dry:
        print(f"  \u2736 将清空迁移目录并重建 InitialCreate: {MIGRATIONS_DIR}")
        return True
    shutil.rmtree(os.path.join(root, MIGRATIONS_DIR.replace("/", os.sep)))
    print(f"  \u2713 已清空迁移目录: {MIGRATIONS_DIR}")
    cmd = ["dotnet", "ef", "migrations", "add", "InitialCreate"] + MIGRATIONS_ARGS
    print(f"  \u2026 重建迁移基线: {' '.join(cmd)}")
    try:
        rc = subprocess.call(cmd, cwd=root, shell=(os.name == "nt"))
    except Exception as e:
        print(f"  \u2717 迁移重建无法执行: {e}")
        return False
    if rc != 0:
        print("  \u2717 InitialCreate 重建失败。请确认已安装 dotnet-ef（dotnet tool install -g dotnet-ef）。")
        return False
    print("  \u2713 迁移基线已重建为单个 InitialCreate")
    return True


def get_project_root():
    script_dir = os.path.dirname(os.path.abspath(__file__))
    # <repo>/scripts/template  ->  上两级到 repo 根
    return os.path.abspath(os.path.join(script_dir, "..", ".."))


def to_kebab(name):
    return re.sub(r"(?<!^)(?=[A-Z])", "-", name).lower()


def discover_domains(root):
    found = set()
    base = os.path.join(root, DISCOVER_ROOT.replace("/", os.sep))
    if os.path.isdir(base):
        for entry in os.listdir(base):
            full = os.path.join(base, entry)
            if os.path.isdir(full) and entry not in NON_DOMAIN and not entry.startswith("."):
                found.add(entry)
    return found


def current_branch(root):
    try:
        out = subprocess.run(["git", "-C", root, "rev-parse", "--abbrev-ref", "HEAD"],
                             capture_output=True, text=True, timeout=10)
        return out.stdout.strip()
    except Exception:
        return "unknown"


def delete_dir(root, rel, dry):
    full = os.path.join(root, rel.replace("/", os.sep))
    if not os.path.exists(full):
        return False
    if dry:
        print(f"  \u2736 将删除目录: {rel}")
        return True
    shutil.rmtree(full)
    print(f"  \u2713 已删除目录: {rel}")
    return True


def delete_file(root, rel, dry):
    full = os.path.join(root, rel.replace("/", os.sep))
    if not os.path.isfile(full):
        return False
    if dry:
        print(f"  \u2736 将删除文件: {rel}")
        return True
    os.remove(full)
    print(f"  \u2713 已删除文件: {rel}")
    return True


def edit_file(root, rel, transform, dry):
    full = os.path.join(root, rel.replace("/", os.sep))
    if not os.path.isfile(full):
        return False
    with open(full, "r", encoding="utf-8") as f:
        original = f.read()
    updated, changed = transform(original)
    if not changed:
        return False
    if dry:
        print(f"  \u2736 将修改文件: {rel}")
    else:
        with open(full, "w", encoding="utf-8") as f:
            f.write(updated)
        print(f"  \u2713 已修改文件: {rel}")
    return True


def make_appdbctx_transform(domains):
    def transform(text):
        lines = text.splitlines(keepends=True)
        out = []
        skip_until_endregion = False
        changed = False
        # 需要删除的 using（各分类 + 域）
        drop_usings = set()
        for d in domains:
            for cat in ("Entities", "Dtos", "Enums", "Profiles"):
                drop_usings.add(f"using Domain.{cat}.{d};")
        for line in lines:
            stripped = line.strip()
            if skip_until_endregion:
                if stripped == "#endregion":
                    skip_until_endregion = False
                changed = True
                continue
            # #region 头命中待删域 -> 跳过整块到 #endregion
            hit = any(f"({d})" in stripped for d in domains)
            if stripped.startswith("#region") and hit:
                skip_until_endregion = True
                changed = True
                continue
            if stripped in drop_usings:
                changed = True
                continue
            out.append(line)
        return "".join(out), changed
    return transform


def make_globalusings_transform(domains):
    def transform(text):
        out = []
        changed = False
        for line in text.splitlines(keepends=True):
            stripped = line.strip()
            if stripped.startswith("// Module:") and any(stripped.endswith(d) for d in domains):
                changed = True
                continue
            if stripped.startswith("global using") and any(f".{d};" in stripped for d in domains):
                changed = True
                continue
            out.append(line)
        return "".join(out), changed
    return transform


def make_program_transform(domains):
    def transform(text):
        out = []
        changed = False
        for line in text.splitlines(keepends=True):
            if any(f"Add{d}Module()" in line for d in domains):
                changed = True
                continue
            out.append(line)
        return "".join(out), changed
    return transform


def prune_domain(root, d, dry):
    """删一个域的所有位置（各层 + 次级 + 前端）。路径去重，返回是否有动作。"""
    dirs = {f"{rel}/{d}" for rel in DOMAIN_ROOTS}
    dirs |= {p.format(D=d, kebab=to_kebab(d), lower=d.lower()) for p in SECONDARY_DIR_PATTERNS}
    dirs |= {p.format(D=d, kebab=to_kebab(d), lower=d.lower()) for p in ADMIN_DIR_PATTERNS}
    dirs |= set(DOMAIN_EXTRA_DROP_DIRS.get(d, []))
    files = {p.format(D=d, kebab=to_kebab(d), lower=d.lower()) for p in ADMIN_FILE_PATTERNS}
    files |= set(DOMAIN_EXTRA_DROP_FILES.get(d, []))
    acted = False
    for rel in sorted(dirs):
        acted |= delete_dir(root, rel, dry)
    for rel in sorted(files):
        acted |= delete_file(root, rel, dry)
    return acted


def _is_pruned_path(path, domains):
    p = path.replace("\\", "/")
    return any(f"/{d}/" in p for d in domains)


def _strip_usings(text, domains):
    """删掉引用了被裁域命名空间的 plain using/global using 行（未使用的陈旧导入）。"""
    out = []
    changed = False
    for line in text.splitlines(keepends=True):
        s = line.strip()
        if s.startswith("global "):
            s = s[len("global "):].strip()
        if s.startswith("using ") and s.endswith(";"):
            ns = s[len("using "):].strip()[:-1].strip()
            if (" " not in ns and "=" not in ns
                    and ns.split(".")[0] in ("Domain", "Services", "Contracts")
                    and any(part in domains for part in ns.split("."))):
                changed = True
                continue
        out.append(line)
    return "".join(out), changed


def delete_domain_named_files(root, domains, dry):
    """删掉 server/ 下以被裁域命名的散落 .cs 文件（如 Configurations/LearningModuleConfiguration.cs、
    DataAccess/Extensions/TestingModuleExtensions.cs）——这些层不按域建文件夹，故按文件名匹配。"""
    import glob as _glob
    base = os.path.join(root, "server")
    count = 0
    for path in _glob.glob(os.path.join(base, "**", "*.cs"), recursive=True):
        p = path.replace("\\", "/")
        if "/obj/" in p or "/bin/" in p:
            continue
        if any(d in os.path.basename(path) for d in domains):
            count += 1
            rel = os.path.relpath(path, root).replace("\\", "/")
            if dry:
                print(f"  \u2736 将删除按域命名文件: {rel}")
            else:
                try:
                    os.remove(path)
                    print(f"  \u2713 已删除按域命名文件: {rel}")
                except OSError as e:
                    print(f"  \u2717 删除失败 {rel}: {e}")
    return count


def sweep_stray_usings(root, domains, dry):
    """全仓清扫：删掉保留文件里散落的 `using <被裁域命名空间>;`（会断编译的陈旧导入）。
    跳过被裁域自身文件与构建产物。"""
    import glob as _glob
    base = os.path.join(root, "server")
    count = 0
    for path in _glob.glob(os.path.join(base, "**", "*.cs"), recursive=True):
        p = path.replace("\\", "/")
        if "/obj/" in p or "/bin/" in p or _is_pruned_path(path, domains):
            continue
        try:
            with open(path, "r", encoding="utf-8") as f:
                content = f.read()
        except (UnicodeDecodeError, OSError):
            continue
        new, changed = _strip_usings(content, domains)
        if changed:
            count += 1
            rel = os.path.relpath(path, root).replace("\\", "/")
            if dry:
                print(f"  \u2736 将清理散落 using: {rel}")
            else:
                with open(path, "w", encoding="utf-8") as f:
                    f.write(new)
                print(f"  \u2713 已清理散落 using: {rel}")
    if dry and count == 0:
        print("  \uff08无散落 using 残留\uff09")
    return count


def _strip_region_blocks(text, domains):
    out = []
    skipping = False
    changed = False
    for line in text.splitlines(keepends=True):
        s = line.strip()
        if skipping:
            changed = True
            if s.startswith("#endregion"):
                skipping = False
            continue
        if s.startswith("#region") and any(f"({d})" in s for d in domains):
            skipping = True
            changed = True
            continue
        out.append(line)
    return "".join(out), changed


def scrub_region_blocks(root, domains, dry):
    """在所有保留 .cs 文件里删除 `#region …({D})…#endregion` 按域标注的代码块
    （如共享 QueryableExtensions 里的课程/题目方法）。跳过被裁域自身文件与构建产物。"""
    import glob as _glob
    base = os.path.join(root, "server")
    count = 0
    for path in _glob.glob(os.path.join(base, "**", "*.cs"), recursive=True):
        p = path.replace("\\", "/")
        if "/obj/" in p or "/bin/" in p or _is_pruned_path(path, domains):
            continue
        try:
            with open(path, "r", encoding="utf-8") as f:
                text = f.read()
        except (UnicodeDecodeError, OSError):
            continue
        new, changed = _strip_region_blocks(text, domains)
        if changed:
            count += 1
            rel = os.path.relpath(path, root).replace("\\", "/")
            if dry:
                print(f"  \u2736 将清理按域 region: {rel}")
            else:
                with open(path, "w", encoding="utf-8") as f:
                    f.write(new)
                print(f"  \u2713 已清理按域 region: {rel}")
    return count


def scrub_module_markers(root, domains, dry):
    """清理 `// Module: {D}` 模块标记行，以及标记后紧跟的 using 行。

    标记行是给剪裁用的“待清扫”信号：有些位置（如 HangfireJobRegistrar 里
    `// Module: Article` + `using Services.BackgroundJobs.Jobs.Content;`）的命名空间段
    与域名并不一致（Content vs Article），纯 using 规则扫不到，必须靠标记清扫。
    标记自身也不该留在公开产物里。"""
    import glob as _glob
    markers = {f"// Module: {d}" for d in domains}
    count = 0
    for path in _glob.glob(os.path.join(root, "**", "*.cs"), recursive=True):
        p = path.replace("\\", "/")
        if "/obj/" in p or "/bin/" in p or _is_pruned_path(path, domains):
            continue
        try:
            with open(path, "r", encoding="utf-8") as f:
                lines = f.read().splitlines(keepends=True)
        except (UnicodeDecodeError, OSError):
            continue
        out = []
        changed = False
        skip_next_using = False
        for line in lines:
            s = line.strip()
            if s in markers:
                changed = True
                skip_next_using = True
                continue
            if skip_next_using:
                if s == "":
                    out.append(line)
                    continue
                skip_next_using = False
                if s.startswith("using ") and s.endswith(";"):
                    changed = True
                    continue
            out.append(line)
        if changed:
            count += 1
            rel = os.path.relpath(path, root).replace("\\", "/")
            if dry:
                print(f"  \u2736 将清理模块标记: {rel}")
            else:
                with open(path, "w", encoding="utf-8") as f:
                    f.write("".join(out))
                print(f"  \u2713 已清理模块标记: {rel}")
    return count


def scrub_demo_references(root, dry):
    """删除对已丢弃 Demo 种子的残留引用行：`using ...Seeders.Demo;` 与 `AddScoped<...DemoDataSeeder>()`。
    仅当 EXTRA_DROP_DIRS 包含 Seeders/Demo 时有意义；按 token 精确删行。"""
    import glob as _glob
    tokens = ("DemoDataSeeder", "Seeders.Demo")
    base = os.path.join(root, "server")
    count = 0
    for path in _glob.glob(os.path.join(base, "**", "*.cs"), recursive=True):
        p = path.replace("\\", "/")
        if "/obj/" in p or "/bin/" in p:
            continue
        try:
            with open(path, "r", encoding="utf-8") as f:
                text = f.read()
        except (UnicodeDecodeError, OSError):
            continue
        lines = text.splitlines(keepends=True)

        def _is_demo_ref(ln):
            s = ln.strip()
            return (s.startswith("using ") and "Seeders.Demo" in s) or ("AddScoped" in s and "DemoDataSeeder" in s)

        kept = [ln for ln in lines if not _is_demo_ref(ln)]
        if len(kept) != len(lines):
            count += 1
            rel = os.path.relpath(path, root).replace("\\", "/")
            if dry:
                print(f"  \u2736 将清理 Demo 引用行: {rel}")
            else:
                with open(path, "w", encoding="utf-8") as f:
                    f.write("".join(kept))
                print(f"  \u2713 已清理 Demo 引用行: {rel}")
    return count


def run_build_check(root):
    cmds = [
        ("dotnet build", ["dotnet", "build", "server/Neat.sln", "-c", "Release", "--nologo"]),
        ("pnpm build", ["pnpm", "build"]),
    ]
    for name, cmd in cmds:
        print(f"\n[\u6821\u9a8c] {name} ...")
        try:
            rc = subprocess.call(cmd, cwd=root, shell=(os.name == "nt"))
        except Exception as e:
            print(f"  \u2717 无法执行 {name}: {e}")
            rc = 1
        if rc != 0:
            print(f"  \u2717 {name} 失败（非零退出）。请按报错处理残留后重跑（脚本幂等）。")
            return False
        print(f"  \u2713 {name} 通过")
    return True


def main():
    parser = argparse.ArgumentParser(description="Neat 模板裁剪（白名单·保留式）")
    parser.add_argument("--dry-run", action="store_true", help="只预览将删/将改，不落盘")
    parser.add_argument("--yes", action="store_true", help="跳过交互确认")
    parser.add_argument("--force", action="store_true", help="允许在非 template-prune 分支执行")
    parser.add_argument("--no-build", action="store_true", help="跳过末尾编译校验")
    args = parser.parse_args()

    root = get_project_root()
    if not os.path.isdir(os.path.join(root, "server")):
        print(f"\u2717 未定位到 neat 根：{root}")
        sys.exit(1)

    domains = discover_domains(root)
    delete = sorted(domains - KEEP_DOMAINS)
    print(f"\u2702\ufe0f  Neat 模板裁剪  root={root}")
    print(f"\u2753 扫描到的域({len(domains)}): {sorted(domains)}")
    print(f"\u2b50 保留 KEEP_DOMAINS: {sorted(KEEP_DOMAINS)}")
    print(f"\u2716\ufe0f 删除集 = 域 - 保留: {delete}")

    if not delete:
        print("\uff08无按域删除项；仍将执行额外丢弃与引用清扫）")

    # 分支护栏（dry-run 不拦）
    if not args.dry_run:
        br = current_branch(root)
        if br != "template-prune" and not args.force:
            print(f"\u2717 当前分支为 '{br}'，非 template-prune。禁止误删主干。加 --force 才继续。")
            sys.exit(1)
        if not args.yes:
            ans = input(f"\u26a0\ufe0f  确认在分支 '{br}' 永久删除 {delete} ？(输入 yes): ")
            if ans.strip().lower() != "yes":
                print("\u2717 已取消。")
                return

    print("-" * 60)
    # 删文件夹
    for d in delete:
        prune_domain(root, d, args.dry_run)
    # 清中央残留
    print("  \u2014\u2014 清理中央引用 ——")
    edit_file(root, APPDBCTX, make_appdbctx_transform(delete), args.dry_run)
    for gu in GLOBALUSINGS:
        edit_file(root, gu, make_globalusings_transform(delete), args.dry_run)
    edit_file(root, PROGRAM, make_program_transform(delete), args.dry_run)
    for d in delete:  # 有专属模块扩展的域
        delete_file(root, f"{EXTENSIONS_DIR}/{d}Extensions.cs", args.dry_run)
    # 额外整体丢弃（demo 种子数据，非干净底座内容）
    for rel in EXTRA_DROP_DIRS:
        delete_dir(root, rel, args.dry_run)
    # 额外丢弃孤儿实体文件（保留域内确认无引用的历史遗留）
    for rel in EXTRA_DROP_FILES:
        delete_file(root, rel, args.dry_run)
    # 清理对已丢弃 Demo 种子的残留引用行（DatabaseExtensions 的 using 与 AddScoped）
    scrub_demo_references(root, args.dry_run)
    # 按域命名文件清扫：删掉 Configurations/Extensions 等层里以域名命名的散落文件
    delete_domain_named_files(root, set(delete), args.dry_run)
    # 按域 region 清扫：删掉共享文件里以 `#region …({D})` 标注的代码块
    scrub_region_blocks(root, set(delete) | set(EXTRA_SCRUB_REGIONS), args.dry_run)

    # 按行清扫管理端生成物 barrel 里指向已删模块的导出
    scrub_extra_lines(root, args.dry_run)
    # 模块标记清扫：删掉 `// Module: {D}` 标记行与标记后紧跟的 using（命名空间段与域名不一致的位置）
    scrub_module_markers(root, set(delete), args.dry_run)
    # 全仓清扫：清掉保留文件里散落的 `using <被裁域>;`（会断编译的陈旧导入）
    sweep_stray_usings(root, set(delete), args.dry_run)
    print("-" * 60)

    if args.dry_run:
        rebuild_migrations(root, True)
        print("\u2139\ufe0f dry-run 完成：以上为将执行的动作，未改动任何文件。")
        return

    print("\u2705 删除与清理完成。")

    if args.no_build:
        print("\u2139\ufe0f 已跳过迁移重建与编译校验（--no-build）。请手动执行迁移重建 + dotnet build + pnpm build。")
        return

    # 剪裁产出必须自建数据库基线（主项目历史迁移保持不变）
    print("  \u2014\u2014 重建迁移基线 ——")
    if not rebuild_migrations(root, False):
        sys.exit(3)

    ok = run_build_check(root)
    if not ok:
        sys.exit(2)
    print("\n\u2705 编译双绿：可提交并 git push template template-prune:main --force，打 tag。")


if __name__ == "__main__":
    main()
