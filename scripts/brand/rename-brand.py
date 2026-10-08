#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
NEAT 一键修改产品身份元数据脚本（dry-run 安全版）
============================================================
运行环境：Win11 / Linux 物理机或服务器均可（纯 Python3，无第三方依赖）
位置：neat/scripts/brand/rename-brand.py —— 与 ci/docs/template/test 并列，按用途分目录统一维护。
用途：为 NEAT 框架的 .csproj 项目统一替换「产品身份元数据」——
      <Company> / <Product> / <Authors> / <Copyright>。
     方便按客户/品牌快速切换身份，避免逐个文件手工修改。

范围红线（重要）：
    1. 只改 .csproj 内的这四个产品身份 XML 节点，绝不触碰
       namespace / AssemblyName / RootNamespace / 运行时品牌常量。
    2. 默认只处理 server/src 下的 csproj（已含品牌元数据的项目）；
       server/tests 下的测试项目默认不含品牌元数据，用 --include-tests 才纳入。
    3. 默认 dry-run（预览变更预估清单），加 --apply 才真正写入磁盘。

用法示例（可在仓库任意目录运行，脚本会自动定位 server/）：
    # 预览：仅看会把哪些字段改成什么
    python scripts/brand/rename-brand.py --company "Acme Corp" --authors "ACME Team"

    # 应用：真正写入（建议先跑上面预览确认）
    python scripts/brand/rename-brand.py --company "Acme Corp" --authors "ACME Team" --apply

    # 带版权、产品前缀，并纳入 tests 项目
    python scripts/brand/rename-brand.py --copyright "Copyright 2026 Acme" --product-prefix "Acme" --include-tests --apply
"""

from __future__ import annotations

import argparse
import re
import sys
from pathlib import Path

# 本次支持替换的产品身份字段：键 = csproj 中的 XML 标签名
# product 比较特殊：默认它是各项目自己的名字（如 Core/Domain/Web），
# 若传入 --product-prefix，则替换为「前缀+原值」（如 Acme.Core），不清空原有语义。
FIELDS = {
    "company":   "Company",
    "authors":   "Authors",
    "copyright": "Copyright",
    "product":   "Product",
}

# 单个标签的匹配：同一行内 <Tag>value</Tag>，保留行首缩进与标签本身
# 用 [^<]* 确保不跨标签、不贪婪
_TAG_RE = {
    tag: re.compile(rf"<{tag}>[^<]*</{tag}>")
    for tag in FIELDS.values()
}


def collect_csproj(root: Path, include_tests: bool) -> list[Path]:
    """收集待处理的 .csproj 文件清单。默认 src；include_tests 时追加 tests。"""
    files: list[Path] = []
    src = root / "src"
    if src.is_dir():
        files.extend(src.rglob("*.csproj"))
    if include_tests:
        tests = root / "tests"
        if tests.is_dir():
            files.extend(tests.rglob("*.csproj"))
    # 去重并稳定排序，保证预览顺序固定
    return sorted(set(files))


def build_replacements(args) -> dict[str, str]:
    """把命令行参数转成 {标签名: 新值}。只收集显式传入的字段。"""
    repl: dict[str, str] = {}
    if args.company:
        repl["Company"] = args.company
    if args.authors:
        repl["Authors"] = args.authors
    if args.copyright:
        repl["Copyright"] = args.copyright
    # product 前缀：传入后按「前缀+原值」语义处理，见 _replace_config
    return repl


def _replace_config(content: str, repl: dict[str, str], product_prefix: str | None) -> tuple[str, list[str]]:
    """对单个 csproj 文本执行替换。

    返回 (新的文本, 变更日志列表)。日志形如 "Company: soft -> Acme"。
    product 特殊：有 -product-prefix 时会附加在原值（项目名）前后。
    采用「逐字段改动」而非整体重写，最大限度保留原格式与无关行。
    """
    changes: list[str] = []
    new_content = content

    # Company / Authors / Copyright：直接替换整行 value
    for tag in ("Company", "Authors", "Copyright"):
        if tag not in repl:
            continue
        matcher = _TAG_RE[tag]
        m = matcher.search(new_content)
        if not m:
            changes.append(f"{tag}: <缺失/未找到，跳过>")
            continue
        old = m.group(0)
        new_val = repl[tag]
        new_el = f"<{tag}>{new_val}</{tag}>"
        changes.append(f"{tag}: {old} -> {new_el}")
        new_content = matcher.sub(lambda _: new_el, new_content, count=1)

    # Product：仅当提供了 product 前缀才改，按 [前缀][原值] 组合
    if product_prefix:
        matcher = _TAG_RE["Product"]
        m = matcher.search(new_content)
        if m:
            old_el = m.group(0)
            old_val = re.sub(r"</?Product>", "", old_el)
            new_val = f"{product_prefix}{old_val}"
            new_el = f"<Product>{new_val}</Product>"
            changes.append(f"Product: {old_el} -> {new_el}")
            new_content = matcher.sub(lambda _: new_el, new_content, count=1)

    return new_content, changes


def main() -> int:
    parser = argparse.ArgumentParser(
        description="NEAT 一键修改产品身份元数据（公司/作者/版权/产品前缀）",
        formatter_class=argparse.RawDescriptionHelpFormatter,
    )
    parser.add_argument("--company", help="新公司名 <Company>（如 'Acme Corp'），缺省不改该项")
    parser.add_argument("--authors", help="新作者名 <Authors>（如 'ACME Team'），缺省不改该项")
    parser.add_argument("--copyright", help="新版权声明 <Copyright>，缺省不改该项")
    parser.add_argument("--product-prefix", help="产品前缀 <Product>：按『前缀+原项目名』组合，缺省不改该项")
    parser.add_argument(
        "--root",
        default=None,
        help="NEAT server 根目录（含 src/、tests/）。缺省由脚本自动定位：脚本位于 <仓库>/scripts/brand/，"
             "自动取 <仓库>/server。也可传绝对路径。",
    )
    parser.add_argument("--include-tests", action="store_true", help="同时处理 src 下的测试项目（默认不含品牌元数据）")
    parser.add_argument("--apply", action="store_true", help="真正写入磁盘；缺省为 dry-run 预览模式")

    args = parser.parse_args()

    # 至少要有一个替换项才有意义
    if not (args.company or args.authors or args.copyright or args.product_prefix):
        print("[错误] 未提供任何待替换字段。请至少传入 --company/--authors/--copyright/--product-prefix 之一。")
        return 2

    # 定位 NEAT server 根目录：
    # 本脚本位于 <仓库>/scripts/brand/rename-brand.py，仓库根 = 脚本位置向上 2 级，
    # 因此缺省取 <仓库>/server；也允许显式传 --root 覆盖。
    if args.root:
        root = Path(args.root).resolve()
    else:
        # parents[0]=brand, parents[1]=scripts, parents[2]=<仓库根>
        repo_root = Path(__file__).resolve().parents[2]
        root = repo_root / "server"
    if not root.is_dir():
        print(f"[错误] 目录不存在：{root}")
        return 2

    repl = build_replacements(args)
    csproj_files = collect_csproj(root, args.include_tests)

    if not csproj_files:
        print(f"[警告] 在 {root} 下未找到任何 .csproj 文件。")
        return 2

    total_change_lines = 0
    print("=" * 60)
    print(f"模式：{'应用写入' if args.apply else 'dry-run 预览'}")
    print(f"目录：{root}")
    print(f"待替换标签：{', '.join(repl.keys()) + (f' + Product(前缀 {args.product_prefix})' if args.product_prefix else '')}")
    print("=" * 60)

    for f in csproj_files:
        try:
            content = f.read_text(encoding="utf-8")
        except Exception as exc:  # noqa: BLE001 - 文件读取失败不应中断整批
            print(f"[跳过] 读取失败：{f.name} ({exc})")
            continue

        new_content, changes = _replace_config(content, repl, args.product_prefix)

        # 无任何改动则简短提示，避免噪音
        if not changes:
            print(f"\n[f] {f.relative_to(root)}（无匹配项，跳过）")
            continue

        print(f"\n[f] {f.relative_to(root)}（{len(changes)} 项）")
        for line in changes:
            print(f"    - {line}")
            total_change_lines += 1

        # dry-run 不落盘；apply 才写入
        if args.apply and new_content != content:
            f.write_text(new_content, encoding="utf-8")

    print("\n" + "=" * 60)
    if args.apply:
        print(f"完成：共 {len(csproj_files)} 个文件，{total_change_lines} 处变更已写入磁盘。")
    else:
        print(f"dry-run 结束：共 {len(csproj_files)} 个文件，{total_change_lines} 处变更待确认（未写盘）。")
        print("确认无误后用同样参数加 --apply 执行落地。")
    return 0


if __name__ == "__main__":
    sys.exit(main())
