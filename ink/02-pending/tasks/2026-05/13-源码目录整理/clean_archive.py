#!/usr/bin/env python3
# -*- coding: utf-8 -*-

"""
================================================================================
归档目录清理工具 - 源码备份辅助脚本
================================================================================

功能说明：
    扫描指定目录，清理各种编程语言的编译生成目录、依赖包目录和IDE缓存目录。
    用于在打包备份源码前，减小文件体积，去除无用的中间文件。

清理目标：
    1. .NET/C#: bin, obj
    2. Node.js/Frontend: node_modules, dist, build, .nuxt, .output
    3. Java: target
    4. IDE/Editor: .vs, .idea, .vscode
    5. Python: __pycache__, venv
    6. System: .DS_Store, Thumbs.db

使用方法：
    1. 模拟运行 (只列出不删除):
       python clean_archive.py

    2. 实际运行 (删除文件):
       python clean_archive.py --run

    3. 指定目录:
       python clean_archive.py "C:\Path\To\Archive"

作者: AI Assistant
日期: 2026-01-27
================================================================================
"""

import os
import shutil
import sys
import argparse
from pathlib import Path

# ==============================================================================
# 配置区域
# ==============================================================================

# 要删除的目录名称 (完全匹配)
DIRS_TO_DELETE = {
    # .NET / C#
    'bin', 'obj', 'packages',
    
    # Node.js / Frontend
    'node_modules', 'bower_components', 
    '.nuxt', '.output', # Nuxt.js
    # 'dist', 'build',    # [安全策略] 保留构建产物，防止源码无法重新编译时丢失唯一运行版本
    '.npm', '.yarn',
    
    # Java
    'target',
    
    # Python
    '__pycache__', 'venv', '.venv',
    
    # IDE / Editor
    '.vs', '.idea', '.vscode', '.settings',
    
    # Other
    '.sass-cache'
}

# 要删除的文件名称 (完全匹配)
FILES_TO_DELETE = {
    '.DS_Store', 'Thumbs.db',
    'npm-debug.log', 'yarn-error.log',
    # 'package-lock.json', 'yarn.lock', 'pnpm-lock.yaml' # [安全策略] 保留锁定文件，确保依赖版本一致性
}

# 默认目标目录
DEFAULT_TARGET_DIR = r"c:\Users\hongj\source\archive"

# ==============================================================================
# 工具函数
# ==============================================================================

def get_size(path):
    """计算目录或文件的大小 (字节)"""
    total_size = 0
    try:
        path = Path(path)
        if path.is_file():
            return path.stat().st_size
        for dirpath, _, filenames in os.walk(path):
            for f in filenames:
                fp = os.path.join(dirpath, f)
                try:
                    total_size += os.path.getsize(fp)
                except OSError:
                    pass
    except Exception:
        pass
    return total_size

def format_size(size):
    """格式化文件大小"""
    for unit in ['B', 'KB', 'MB', 'GB']:
        if size < 1024:
            return f"{size:.2f} {unit}"
        size /= 1024
    return f"{size:.2f} TB"

def is_safe_to_delete(path):
    """
    安全检查：防止误删重要系统目录
    虽然脚本只删特定名称的子目录，但增加一层检查更安全
    """
    path_str = str(path).lower()
    # 防止删除根目录或极其重要的系统目录 (虽然递归逻辑通常不会触及，但防患未然)
    if path_str in [r'c:\windows', r'c:\program files', r'c:\users']:
        return False
    return True

# ==============================================================================
# 主逻辑
# ==============================================================================

def scan_and_clean(target_dir, dry_run=True, args=None):
    target_path = Path(target_dir)
    if not target_path.exists():
        print(f"❌ 错误: 目录不存在 - {target_dir}")
        return

    print(f"\n🔍 正在扫描: {target_dir}")
    print(f"   模式: {'👀 模拟运行 (不删除)' if dry_run else '🗑️  实际清理模式'}")
    print("-" * 60)

    found_dirs = []
    found_files = []
    total_freed_space = 0

    # 遍历目录
    # 使用 os.walk 并自下而上 (topdown=False) 并不适用，因为我们需要剪枝
    # 这里使用 os.walk(topdown=True) 以便修改 dirs 列表进行剪枝
    for root, dirs, files in os.walk(target_path, topdown=True):
        root_path = Path(root)

        # 1. 检查并标记要删除的目录
        # 使用切片副本遍历，以便在循环中安全地修改 dirs
        for d in dirs[:]:
            if d in DIRS_TO_DELETE:
                full_path = root_path / d
                if is_safe_to_delete(full_path):
                    size = get_size(full_path)
                    found_dirs.append((full_path, size))
                    total_freed_space += size
                    # 从 os.walk 的遍历列表中移除，避免进入已删除的目录
                    dirs.remove(d)
        
        # 2. 检查要删除的文件
        for f in files:
            if f in FILES_TO_DELETE:
                full_path = root_path / f
                size = get_size(full_path)
                found_files.append((full_path, size))
                total_freed_space += size

    # 输出结果
    if not found_dirs and not found_files:
        print("✅ 未发现需要清理的文件或目录。")
        return

    # 打印列表
    print(f"📦 发现可清理项:")
    for p, s in found_dirs:
        print(f"   [DIR]  {p} ({format_size(s)})")
    for p, s in found_files:
        print(f"   [FILE] {p} ({format_size(s)})")

    print("-" * 60)
    print(f"📊 统计: 目录 {len(found_dirs)} 个, 文件 {len(found_files)} 个")
    print(f"💾 预计释放空间: {format_size(total_freed_space)}")
    print("-" * 60)

    # 执行删除
    if not dry_run:
        if args.yes:
            confirm = 'y'
        else:
            confirm = input("⚠️  确认要删除以上所有项目吗？(y/n): ").strip().lower()
        
        if confirm == 'y':
            print("\n🚀 开始清理...")
            deleted_count = 0
            
            # 删除目录
            for p, _ in found_dirs:
                try:
                    if p.exists():
                        shutil.rmtree(p)
                        print(f"   ✅ 已删除: {p}")
                        deleted_count += 1
                except Exception as e:
                    print(f"   ❌ 删除失败 {p}: {e}")

            # 删除文件
            for p, _ in found_files:
                try:
                    if p.exists():
                        os.remove(p)
                        print(f"   ✅ 已删除: {p}")
                        deleted_count += 1
                except Exception as e:
                    print(f"   ❌ 删除失败 {p}: {e}")
            
            print(f"\n✨ 清理完成！共删除 {deleted_count} 个项目。")
        else:
            print("\n🚫 操作已取消。")
    else:
        print("\n💡 提示: 当前为模拟模式。")
        print("   要执行实际删除，请运行: python clean_archive.py --run")
        print("   或者在 VS Code 中直接修改脚本中的默认参数。")

if __name__ == "__main__":
    parser = argparse.ArgumentParser(description="源码目录清理工具")
    parser.add_argument("path", nargs="?", default=DEFAULT_TARGET_DIR, help="要清理的目录路径")
    parser.add_argument("--run", action="store_true", help="执行实际删除操作")
    parser.add_argument("-y", "--yes", action="store_true", help="自动确认删除 (非交互模式)")
    
    args = parser.parse_args()
    
    scan_and_clean(args.path, dry_run=not args.run, args=args)
