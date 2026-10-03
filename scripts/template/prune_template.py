# -*- coding: utf-8 -*-
# =============================================================================
# Neat 模板裁剪脚本 · V5.0（白名单 · 保留式 · 自建迁移基线 · 产物边界校验 · 结构自检）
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
#   - 【路径配置区】：所有路径常量集中在脚本顶部单一配置区（v5.0），目录结构变化只改这一区；
#     配 verify_layout() 做结构锚点硬校验，锚点缺失立即报错退出——绝不允许"静默跳过"，
#     否则会出现"跑完了但什么都没删、本该退出的代码悄悄进模板"的静默失效。
#   - 【剪裁产物边界】：ARTIFACT_EXCLUDE_DIRS 定义"无论是否被别的规则命中，都不属于公开模板"
#     的目录（当前为用户端 clients/web）。产物口径以"实际内容"为准，不采信文档声明；
#     verify 由 report_artifact() 执行，clients/ 出现允许清单外的目录即判定失败并中止。
#
# 历史：本体承自 V2.0（黑名单），V2.0 曾因 scripts/dev/ 被删而丢失、后从 git 恢复归档；
#       V3.0 改为白名单驱动并修正旧版误删 Jobs/Content 的 bug；
#       V4.0 收敛边界口径（保留域不去实体）、新增剪裁产出迁移基线重建；
#       V5.0 收敛发布出口：用户端出模板 + 路径配置区集中化 + 结构自检 + 产物边界校验。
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

# =============================================================================
# 【路径配置区】—— 目录结构变化时只改本区，下面的所有清单都由本区派生
# -----------------------------------------------------------------------------
# 1003「服务端目录结构重构」已落地：SERVER_DIR = "server/src"，业务模块收口 Services/Modules/。
# 1007「控制器分域调整」已落地：控制器归位到 Areas/{Admin,Client,OpenApi,Callback}/Controllers。
# 改完务必先跑 --dry-run：verify_layout() 会明确指出还有哪些结构锚点对不上。
# =============================================================================
SERVER_DIR = "server/src"                          # 1003 已落地：server/* -> server/src/*
CLIENTS_DIR = "clients"
ADMIN_DIR = f"{CLIENTS_DIR}/admin"                 # 管理端：公开模板保留
WEB_CLIENT_DIR = f"{CLIENTS_DIR}/web"              # 用户端：公开模板必须排除（见 ARTIFACT_EXCLUDE_DIRS）

CORE_PROJ = f"{SERVER_DIR}/Core"
DOMAIN_PROJ = f"{SERVER_DIR}/Domain"
DATAACCESS_PROJ = f"{SERVER_DIR}/DataAccess"
CONTRACTS_PROJ = f"{SERVER_DIR}/Contracts"
SERVICES_PROJ = f"{SERVER_DIR}/Services"
SERVICES_MODULES_DIR = f"{SERVICES_PROJ}/Modules"  # 1003 后业务模块收口到 Services/Modules/
SERVICES_SHARED_DIR = f"{SERVICES_PROJ}/Shared"    # 1003 后共享能力收口到 Services/Shared/
WEB_PROJ = f"{SERVER_DIR}/Web"
CONTROLLERS_DIR = f"{WEB_PROJ}/Areas/Admin/Controllers"  # 1007 已落地：非底座域控制器收口到 Admin
CLIENT_CONTROLLERS_DIR = f"{WEB_PROJ}/Areas/Client/Controllers"
ENTITIES_DIR = f"{DOMAIN_PROJ}/Entities"
DTOS_DIR = f"{DOMAIN_PROJ}/Dtos"
PROFILES_DIR = f"{DOMAIN_PROJ}/Profiles"
MIGRATIONS_DIR = f"{DATAACCESS_PROJ}/Migrations"
SOLUTION = f"{SERVER_DIR}/Neat.sln"

# 结构锚点：这些路径是脚本全部假设的基础。缺失 = 目录结构已变动，必须立即报错退出
# （绝不能静默跳过：静默跳过会让"本该被删的代码"悄悄进模板）
LAYOUT_ANCHORS = [
    SERVER_DIR,
    CLIENTS_DIR,
    DOMAIN_PROJ,
    DATAACCESS_PROJ,
    CONTRACTS_PROJ,
    SERVICES_PROJ,
    WEB_PROJ,
]

# ---------------------------------------------------------------------------
# 白名单：底座保留域（改这里 = 改底座边界）。删除集 = 扫描到的域 − KEEP。
# ---------------------------------------------------------------------------
KEEP_DOMAINS = {
    # 系统/权限内核
    "System", "Manager", "OAuth", "Notification", "OpenApi",
}

# 删除时要清扫的所有“按域”目录（其下 {D} 子目录/文件随域删除）
DOMAIN_ROOTS = [
    f"{DOMAIN_PROJ}/Entities",
    f"{DOMAIN_PROJ}/Dtos",
    f"{DOMAIN_PROJ}/Enums",
    f"{DOMAIN_PROJ}/Profiles",
    CONTRACTS_PROJ,
    SERVICES_MODULES_DIR,
    CONTROLLERS_DIR,
]

# 域的权威判定源：一个业务域必有实体，故以 Domain/Entities 的直接子目录为准
# （避免 Dtos/Login、Profiles/Resolvers 这类非域的辅助子目录被误判为域而误删）
DISCOVER_ROOT = f"{DOMAIN_PROJ}/Entities"

# DISCOVER_ROOT 是域发现的唯一权威：它一旦对不上，discover_domains() 会返回空集，
# 表现为“无按域删除项”然后脚本正常退出——这是最危险的静默失效，必须升级为致命检查。
LAYOUT_ANCHORS.append(DISCOVER_ROOT)

# 这些不是业务域，永远跳过（基础设施/构建产物）
NON_DOMAIN = {
    "Foundation", "Abstractions", "Common", "Config", "Dev", "Areas",
    "BackgroundJobs", "Jobs", "bin", "obj",
}

# 每个被删域还要顺带清理的“次级位置”（{D} 为域名）
SECONDARY_DIR_PATTERNS = [
    f"{SERVICES_SHARED_DIR}/BackgroundJobs/Jobs/{{D}}",
]

# 某些共享目录名与域名不一致，需要额外显式清理
DOMAIN_EXTRA_DROP_DIRS = {
    "Article": [f"{SERVICES_SHARED_DIR}/BackgroundJobs/Jobs/Content"],
    "Member": [f"{SERVICES_SHARED_DIR}/BackgroundJobs/Jobs/Member"],
}
DOMAIN_EXTRA_DROP_FILES = {
    "Article": [f"{DATAACCESS_PROJ}/Seeders/System/MenuSeeder.Content.cs"],
}
# 前端：{kebab}=DataOrg->data-org, {lower}=DataOrg->dataorg
ADMIN_DIR_PATTERNS = [
    f"{ADMIN_DIR}/src/pages/{{kebab}}",
]
ADMIN_FILE_PATTERNS = [
    f"{ADMIN_DIR}/src/api/{{lower}}.js",
    f"{ADMIN_DIR}/src/api/{{kebab}}.js",
    f"{ADMIN_DIR}/src/router/modules/{{kebab}}.js",
    f"{ADMIN_DIR}/src/router/modules/{{lower}}.js",
]

# 中央文件（相对根）
APPDBCTX = f"{DATAACCESS_PROJ}/Database/AppDbContext.cs"
GLOBALUSINGS = [f"{SERVICES_PROJ}/GlobalUsings.cs", f"{WEB_PROJ}/GlobalUsings.cs"]
PROGRAM = f"{WEB_PROJ}/Program.cs"
EXTENSIONS_DIR = f"{WEB_PROJ}/Extensions"

# 额外整体丢弃的目录
#   - Seeders/Demo：demo 种子数据不属于干净底座模板（DemoDataSeeder 未被 DI 注册）
#   - Payment 三件套：支付执行链路（支付宝/微信/余额）与会员、订单强耦合，属业务闭环，
#     不作为公开内核能力发布；支付方式字典（Services/System/PaymentService）随内核保留。
EXTRA_DROP_DIRS = [
    f"{DATAACCESS_PROJ}/Seeders/Demo",
    f"{SERVICES_MODULES_DIR}/Payment",
    f"{CONTRACTS_PROJ}/Payment",
    f"{CLIENT_CONTROLLERS_DIR}/Payment",
    # 支付业务闭环的 DTO 包（支付宝/微信/余额），随支付执行链路一起退出；保留域中已无引用
    f"{DOMAIN_PROJ}/Payment",
    # 保留域内的站点内容退出（阶段2）：站点 / 频道 / 前台菜单页面不进入公开模板
    f"{ADMIN_DIR}/src/pages/setting/site",
    f"{ADMIN_DIR}/src/pages/setting/channel",
    f"{ADMIN_DIR}/src/pages/setting/menu",
    # 接入配置（原 SitePayment）：后端 SitePaymentController 已随站点内容退出，
    # 页面只剩 /admin/site/payment 与 /admin/site/view 两个死接口，属"整条链路不留半截"范围。
    # 注：支付方式字典页面（setting/payment）调 /admin/payment，由内核 System/PaymentController 提供，保留。
    f"{ADMIN_DIR}/src/pages/setting/payee",
]

# =============================================================================
# 【剪裁产物边界】（阶段3）：以下目录不属于公开模板，无论是否被别的规则命中。
# 单独成表的理由：「发布范围以产物实际内容为准」，本表就是该口径的代码表达。
# =============================================================================
ARTIFACT_EXCLUDE_DIRS = [
    # 用户端（阶段3 裁决：方案 A —— 剪裁排除，主项目保留）。
    # 该端未做净室重写，其中 80 个文件与 DTcms 同源、6 个逐行同源（99.5%）；
    # 只要它随产物发布，「100% 自研 MIT 模板」在事实层面就不成立。
    # 注意：此处**刻意不提供"保留用户端"的开关**——用户端出模板是默认行为。
    WEB_CLIENT_DIR,
]

# 产物基线：clients/ 下只允许出现这些子目录（由 verify_artifact() 强制校验）
ARTIFACT_CLIENTS_ALLOWED = ["admin", "docs"]

# 仅产物丢弃的文件：主项目里仍有用，但产物中已无消费方（留着就是死代码）
ARTIFACT_DROP_FILES = [
    # 工作台在产物中换成内核版本（见 ARTIFACT_VARIANTS），以下三个不再被任何页面引用；
    # UserChart 还硬编码了会员域接口 /admin/member/view/report。
    f"{ADMIN_DIR}/src/components/certer/SiteCount.vue",
    f"{ADMIN_DIR}/src/components/certer/SiteNeed.vue",
    f"{ADMIN_DIR}/src/components/certer/UserChart.vue",
    # 会员选择器：全仓零引用（主项目亦然），且硬编码了 /admin/member 接口。
    # 产物里留着它就是留一个指向已退出域的死引用。
    f"{ADMIN_DIR}/src/components/control/MemberSelect.vue",
]

# 交付形态不同的文件：主项目路径 -> 变体文件（相对根）。
# 适用场景：同一文件在主项目与产物中职责不同（README 描述的对象不同、工作台展示的入口不同）。
# 口径：行级清扫（EXTRA_SCRUB_LINES）只适合"删整行"；需要改变内容结构的一律用变体文件表达。
VARIANTS_DIR = "scripts/template/variants"
ARTIFACT_VARIANTS = {
    # 主项目 README 描述"内核 + 业务外壳 + 用户端"；产物 README 只描述内核
    "README.md": f"{VARIANTS_DIR}/README.md",
    # 主项目工作台含站点/会员统计；产物工作台只列内核功能入口
    f"{ADMIN_DIR}/src/pages/home/center.vue": f"{VARIANTS_DIR}/admin-home-center.vue",
}

# 额外丢弃的孤儿实体文件 + 保留域内的站点内容文件。
# 站点层（Sites/SiteDomains/SiteChannels/SiteChannelFields/SiteMenus/SitePayments）虽落在保留域
# System 内部，但不属于系统/权限内核，整条链路退出公开范围。
EXTRA_DROP_FILES = [
    f"{ENTITIES_DIR}/System/Platform.cs",
    f"{ENTITIES_DIR}/System/PlatformAddress.cs",
    # 实体目录根下遗留的业务模块说明（团队小组/比赛/活动报名/证书），不属于系统内核
    f"{ENTITIES_DIR}/团队小组.md",
    f"{ENTITIES_DIR}/比赛模块.md",
    f"{ENTITIES_DIR}/活动报名模块.md",
    f"{ENTITIES_DIR}/证书模块.md",
    # ---- 站点内容退出（阶段2）：实体 ----
    f"{ENTITIES_DIR}/System/Sites.cs",
    f"{ENTITIES_DIR}/System/SiteDomains.cs",
    f"{ENTITIES_DIR}/System/SiteChannels.cs",
    f"{ENTITIES_DIR}/System/SiteChannelFields.cs",
    f"{ENTITIES_DIR}/System/SiteMenus.cs",
    f"{ENTITIES_DIR}/System/SitePayments.cs",
    # ---- 站点内容退出：DTO ----
    f"{DTOS_DIR}/System/SitesDto.cs",
    f"{DTOS_DIR}/System/SiteDomainsDto.cs",
    f"{DTOS_DIR}/System/SiteChannelsDto.cs",
    f"{DTOS_DIR}/System/SiteChannelFieldsDto.cs",
    f"{DTOS_DIR}/System/SiteMenusDto.cs",
    f"{DTOS_DIR}/System/SitePaymentsDto.cs",
    # 注：SiteBaseConfig（平台基础配置：网站名称/LOGO/域名）不在此列。
    # 它是单租户底座必需的平台身份配置，被系统设置页、验证码模板、忘记密码链接三处保留域代码依赖；
    # 命名上的"Site"痕迹归入净室重写批次规范，不作为站点内容退出。
    # ---- 站点内容退出：契约 / 服务 / Profile ----
    f"{CONTRACTS_PROJ}/System/ISiteService.cs",
    f"{CONTRACTS_PROJ}/System/ISiteChannelService.cs",
    f"{CONTRACTS_PROJ}/System/ISiteMenuService.cs",
    f"{CONTRACTS_PROJ}/System/ISitePaymentService.cs",
    f"{CONTRACTS_PROJ}/System/IChannelMenuProvisioner.cs",
    f"{SERVICES_MODULES_DIR}/System/SiteService.cs",
    f"{SERVICES_MODULES_DIR}/System/SiteChannelService.cs",
    f"{SERVICES_MODULES_DIR}/System/SiteMenuService.cs",
    f"{SERVICES_MODULES_DIR}/System/SitePaymentService.cs",
    f"{PROFILES_DIR}/System/SiteProfile.cs",
    # ---- 站点内容退出：控制器 ----
    f"{CONTROLLERS_DIR}/System/SiteController.cs",
    f"{CONTROLLERS_DIR}/System/SiteChannelController.cs",
    f"{CONTROLLERS_DIR}/System/SiteMenuController.cs",
    f"{CONTROLLERS_DIR}/System/SitePaymentController.cs",
    # ---- 站点内容退出：种子 ----
    f"{DATAACCESS_PROJ}/Seeders/Config/SitesSeeder.cs",
    f"{DATAACCESS_PROJ}/Seeders/Config/SiteChannelsSeeder.cs",
    f"{DATAACCESS_PROJ}/Seeders/Config/SiteMenusSeeder.cs",
    # ---- 站点内容退出：管理端 API 客户端 ----
    f"{ADMIN_DIR}/src/api/siteMenu.js",
    f"{ADMIN_DIR}/src/api/generated/system/api/site-api.ts",
    f"{ADMIN_DIR}/src/api/generated/system/api/site-channel-api.ts",
    f"{ADMIN_DIR}/src/api/generated/system/api/site-menu-api.ts",
    f"{ADMIN_DIR}/src/api/generated/system/api/site-payment-api.ts",
    f"{ADMIN_DIR}/src/api/generated/system/model/site-base-config.ts",
    f"{ADMIN_DIR}/src/api/generated/system/model/site-channel-fields-dto.ts",
    f"{ADMIN_DIR}/src/api/generated/system/model/site-channels-edit-dto.ts",
    f"{ADMIN_DIR}/src/api/generated/system/model/site-domains-dto.ts",
    f"{ADMIN_DIR}/src/api/generated/system/model/site-menus-edit-dto.ts",
    f"{ADMIN_DIR}/src/api/generated/system/model/site-payments-edit-dto.ts",
    f"{ADMIN_DIR}/src/api/generated/system/model/sites-edit-dto.ts",
]

# 保留域内需要额外清扫的 `#region (标签)` 块。
# 说明：默认只清扫"被删除的域"对应的 region 标签；`Site` 不是扫描到的域（站点内容落在 System
# 域内部），因此需要在这里显式登记，才能把保留域里承载多站点语义的引用一并清掉。
EXTRA_SCRUB_REGIONS = ["Site"]

# 额外按行清扫：文件 -> 需要删除的整行子串清单。
# 场景：管理端生成式 API 客户端的 barrel（api.ts / model/index.ts）仍导出已被删除的站点模块，
# 不清理会导致前端构建直接失败。
EXTRA_SCRUB_LINES = {
    f"{ADMIN_DIR}/src/api/generated/system/api.ts": [
        "export * from './api/site-api';",
        "export * from './api/site-channel-api';",
        "export * from './api/site-menu-api';",
        "export * from './api/site-payment-api';",
    ],
    f"{ADMIN_DIR}/src/api/generated/system/model/index.ts": [
        "export * from './site-base-config';",
        "export * from './site-channel-fields-dto';",
        "export * from './site-channels-edit-dto';",
        "export * from './site-domains-dto';",
        "export * from './site-menus-edit-dto';",
        "export * from './site-payments-edit-dto';",
        "export * from './sites-edit-dto';",
    ],
    # ---- 剪裁产物口径清扫（阶段3）：产物里不能留下指向"已退出内容"的入口与说明 ----
    # 用户端退出后，根脚本里指向它的入口必须一起去掉，否则 `pnpm dev:web` 会指向不存在的包。
    "package.json": [
        '"dev:web"',
    ],
}

# 迁移重建参数（剪裁产出重建 InitialCreate 用）。路径同样由【路径配置区】派生，
# 1003 改动 SERVER_DIR 后此处自动跟随。
# 显式指定 Release：与末尾的 dotnet build 口径一致，且不会与本地正在运行的 Debug 实例互相占用输出目录。
MIGRATIONS_ARGS = [
    "--project", DATAACCESS_PROJ,
    "--startup-project", WEB_PROJ,
    "--context", "AppDbContext",
    "--configuration", "Release",
]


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

# 迁移重建的实现在下方；相关路径与参数统一在【路径配置区】定义。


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


def verify_layout(root):
    """结构自检：脚本的全部规则都建立在【路径配置区】之上。

    目录结构一旦变动（1003 把 server/* 挪到 server/src/*、1007 把控制器改成 Areas/*），
    不做检查的最坏结果是"跑完了但什么都没删"——本该退出的代码会悄悄进模板。
    因此对结构锚点做硬校验：缺失即报错退出，绝不静默跳过。
    """
    missing = [rel for rel in LAYOUT_ANCHORS
               if not os.path.exists(os.path.join(root, rel.replace("/", os.sep)))]
    if missing:
        print("\u2717 目录结构自检未通过：以下结构锚点不存在 ——")
        for rel in missing:
            print(f"    - {rel}")
        print("  说明：目录结构可能已变动（1003 目录重构 / 1007 控制器分域）。")
        print("  处置：改脚本顶部【路径配置区】的 SERVER_DIR / CONTROLLERS_DIR 等常量后重跑。")
        print("  已中止：静默跳过会让本该退出的代码进入公开模板。")
        return False
    print(f"\u2713 目录结构自检通过（{len(LAYOUT_ANCHORS)} 个锚点）")
    return True


def report_artifact(root, dry):
    """产物范围摘要 + 边界校验。

    阶段3 口径：「发布范围以产物实际内容为准」——不采信文档声明，只看产物里有什么。
    所以这里对 clients/ 做白名单校验，用户端等已退出目录若仍存在，直接判定失败。
    """
    if dry:
        for rel in ARTIFACT_EXCLUDE_DIRS:
            print(f"  \u2736 将移出公开模板: {rel}")
        print(f"  \u2139\ufe0f 产物基线（dry-run 不做校验）: {CLIENTS_DIR}/ 应只含 {ARTIFACT_CLIENTS_ALLOWED}")
        return True
    clients = os.path.join(root, CLIENTS_DIR)
    if not os.path.isdir(clients):
        print(f"  \u2717 未找到 {CLIENTS_DIR}/，无法校验产物边界。")
        return False
    present = sorted(e for e in os.listdir(clients)
                     if os.path.isdir(os.path.join(clients, e)) and not e.startswith("."))
    print(f"  \u2139\ufe0f 产物 {CLIENTS_DIR}/ 实际内容: {present}")
    bad = [e for e in present if e not in ARTIFACT_CLIENTS_ALLOWED]
    if bad:
        print(f"  \u2717 产物边界校验失败：{CLIENTS_DIR}/ 下存在不允许的目录 {bad}")
        print(f"     允许清单: {ARTIFACT_CLIENTS_ALLOWED}（见 ARTIFACT_CLIENTS_ALLOWED）")
        return False
    print(f"  \u2713 产物边界校验通过：{CLIENTS_DIR}/ 仅含 {ARTIFACT_CLIENTS_ALLOWED}")
    return True


def apply_variants(root, dry):
    """用变体文件替换主项目版本：产物形态与主项目不同时使用（见 ARTIFACT_VARIANTS）。

    变体文件缺失时视为失败——宁可中止，也不要把"主项目版本"当成产物发出去。
    """
    ok = True
    for rel, src in ARTIFACT_VARIANTS.items():
        src_path = os.path.join(root, src.replace("/", os.sep))
        dst_path = os.path.join(root, rel.replace("/", os.sep))
        if not os.path.isfile(src_path):
            print(f"  \u2717 变体文件缺失: {src}（无法替换 {rel}）")
            ok = False
            continue
        if dry:
            print(f"  \u2736 将替换为产物版本: {rel}  <= {src}")
            continue
        shutil.copyfile(src_path, dst_path)
        print(f"  \u2713 已替换为产物版本: {rel}")
    return ok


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


# 运行期收集删除失败项（如目录被开发服务器占用）。非空即中止：
# 绝不允许"删一半就继续"，否则产物会停在半剪裁状态，而外表看起来"脚本跑完了"。
DELETE_FAILURES = []


def delete_dir(root, rel, dry):
    """删除目录。失败时记录到 DELETE_FAILURES，由 main 统一中止。

    典型失败原因是开发服务器 / 编辑器 / 终端占用了该目录（Windows 表现为 WinError 32）。
    """
    full = os.path.join(root, rel.replace("/", os.sep))
    if not os.path.exists(full):
        return False
    if dry:
        print(f"  \u2736 将删除目录: {rel}")
        return True
    try:
        shutil.rmtree(full)
    except OSError as e:
        print(f"  \u2717 删除目录失败: {rel}  ({e.__class__.__name__}: {e})")
        DELETE_FAILURES.append(rel)
        return False
    print(f"  \u2713 已删除目录: {rel}")
    return True


def delete_file(root, rel, dry):
    """删除文件。失败处理同 delete_dir：记录并中止，绝不静默跳过。"""
    full = os.path.join(root, rel.replace("/", os.sep))
    if not os.path.isfile(full):
        return False
    if dry:
        print(f"  \u2736 将删除文件: {rel}")
        return True
    try:
        os.remove(full)
    except OSError as e:
        print(f"  \u2717 删除文件失败: {rel}  ({e.__class__.__name__}: {e})")
        DELETE_FAILURES.append(rel)
        return False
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
    base = os.path.join(root, SERVER_DIR)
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
    base = os.path.join(root, SERVER_DIR)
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
    base = os.path.join(root, SERVER_DIR)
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
    `// Module: Article` + `using Services.Shared.BackgroundJobs.Jobs.Content;`）的命名空间段
    与域名并不一致（Content vs Article），纯 using 规则扫不到，必须靠标记清扫。
    标记自身也不该留在公开产物里。"""
    import glob as _glob
    markers = {f"// Module: {d}" for d in domains}
    count = 0
    for path in _glob.glob(os.path.join(root, SERVER_DIR, "**", "*.cs"), recursive=True):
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
    base = os.path.join(root, SERVER_DIR)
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
        ("dotnet build", ["dotnet", "build", SOLUTION, "-c", "Release", "--nologo"]),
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
    if not os.path.isdir(os.path.join(root, SERVER_DIR)):
        print(f"\u2717 未定位到 neat 根：{root}")
        sys.exit(1)

    # 结构自检先行：锚点对不上就立刻停，避免"跑完了但什么也没删"的静默失效
    if not verify_layout(root):
        sys.exit(1)

    domains = discover_domains(root)
    if not domains:
        print(f"\u2717 域发现结果为空：{DISCOVER_ROOT} 下未找到任何域。")
        print("  至少应能发现保留域，空结果说明结构已变动。继续执行只会产出错误产物，已中止。")
        sys.exit(1)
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
    # 剪裁产物边界：不属于公开模板的目录（用户端）——这是默认行为，刻意不提供保留开关
    print("  \u2014\u2014 产物边界（不属于公开模板）——")
    for rel in ARTIFACT_EXCLUDE_DIRS:
        delete_dir(root, rel, args.dry_run)
    for rel in ARTIFACT_DROP_FILES:
        delete_file(root, rel, args.dry_run)
    # 形态与主项目不同的文件：换用产物版本（缺变体文件即中止，防止把主项目版本当产物发出去）
    if not apply_variants(root, args.dry_run):
        print("\u2717 产物变体文件不完整，已中止。")
        sys.exit(5)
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
        report_artifact(root, True)
        rebuild_migrations(root, True)
        print("\u2139\ufe0f dry-run 完成：以上为将执行的动作，未改动任何文件。")
        return

    print("\u2705 删除与清理完成。")

    # 删除失败 = 产物停在半剪裁状态，必须中止（不允许"看起来跑完了"）
    if DELETE_FAILURES:
        print("\u2717 以下路径删除失败，产物处于半剪裁状态，已中止：")
        for rel in DELETE_FAILURES:
            print(f"    - {rel}")
        print("  常见原因：开发服务器 / 编辑器 / 终端正占用这些目录。")
        print("  处置：停止相关进程后重跑本脚本（幂等）。")
        sys.exit(6)

    # 产物边界校验：不通过就不算完成（口径：发布范围以产物实际内容为准）
    print("  \u2014\u2014 产物边界校验 ——")
    if not report_artifact(root, False):
        sys.exit(4)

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
