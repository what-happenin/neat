#!/usr/bin/env python3
# -*- coding: utf-8 -*-

"""
================================================================================
å½’æ¡£ç›®å½•æ¸…ç†å·¥å…· - æºç å¤‡ä»½è¾…åŠ©è„šæœ¬
================================================================================

åŠŸèƒ½è¯´æ˜ï¼š
    æ‰«ææŒ‡å®šç›®å½•ï¼Œæ¸…ç†å„ç§ç¼–ç¨‹è¯­è¨€çš„ç¼–è¯‘ç”Ÿæˆç›®å½•ã€ä¾èµ–åŒ…ç›®å½•å’ŒIDEç¼“å­˜ç›®å½•ã€‚
    ç”¨äºåœ¨æ‰“åŒ…å¤‡ä»½æºç å‰ï¼Œå‡å°æ–‡ä»¶ä½“ç§¯ï¼Œå»é™¤æ— ç”¨çš„ä¸­é—´æ–‡ä»¶ã€‚

æ¸…ç†ç›®æ ‡ï¼š
    1. .NET/C#: bin, obj
    2. Node.js/Frontend: node_modules, dist, build, .nuxt, .output
    3. Java: target
    4. IDE/Editor: .vs, .idea, .vscode
    5. Python: __pycache__, venv
    6. System: .DS_Store, Thumbs.db

ä½¿ç”¨æ–¹æ³•ï¼š
    1. æ¨¡æ‹Ÿè¿è¡Œ (åªåˆ—å‡ºä¸åˆ é™¤):
       python clean_archive.py

    2. å®é™…è¿è¡Œ (åˆ é™¤æ–‡ä»¶):
       python clean_archive.py --run

    3. æŒ‡å®šç›®å½•:
       python clean_archive.py "C:\Path\To\Archive"

ä½œè€…: AI Assistant
æ—¥æœŸ: 2026-01-27
================================================================================
"""

import os
import shutil
import sys
import argparse
from pathlib import Path

# ==============================================================================
# é…ç½®åŒºåŸŸ
# ==============================================================================

# è¦åˆ é™¤çš„ç›®å½•åç§° (å®Œå…¨åŒ¹é…)
DIRS_TO_DELETE = {
    # .NET / C#
    'bin', 'obj', 'packages',
    
    # Node.js / Frontend
    'node_modules', 'bower_components', 
    '.nuxt', '.output', # Nuxt.js
    # 'dist', 'build',    # [å®‰å…¨ç­–ç•¥] ä¿ç•™æ„å»ºäº§ç‰©ï¼Œé˜²æ­¢æºç æ— æ³•é‡æ–°ç¼–è¯‘æ—¶ä¸¢å¤±å”¯ä¸€è¿è¡Œç‰ˆæœ¬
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

# è¦åˆ é™¤çš„æ–‡ä»¶åç§° (å®Œå…¨åŒ¹é…)
FILES_TO_DELETE = {
    '.DS_Store', 'Thumbs.db',
    'npm-debug.log', 'yarn-error.log',
    # 'package-lock.json', 'yarn.lock', 'pnpm-lock.yaml' # [å®‰å…¨ç­–ç•¥] ä¿ç•™é”å®šæ–‡ä»¶ï¼Œç¡®ä¿ä¾èµ–ç‰ˆæœ¬ä¸€è‡´æ€§
}

# é»˜è®¤ç›®æ ‡ç›®å½•
DEFAULT_TARGET_DIR = r"c:\Users\hongj\source\archive"

# ==============================================================================
# å·¥å…·å‡½æ•°
# ==============================================================================

def get_size(path):
    """è®¡ç®—ç›®å½•æˆ–æ–‡ä»¶çš„å¤§å° (å­—èŠ‚)"""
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
    """æ ¼å¼åŒ–æ–‡ä»¶å¤§å°"""
    for unit in ['B', 'KB', 'MB', 'GB']:
        if size < 1024:
            return f"{size:.2f} {unit}"
        size /= 1024
    return f"{size:.2f} TB"

def is_safe_to_delete(path):
    """
    å®‰å…¨æ£€æŸ¥ï¼šé˜²æ­¢è¯¯åˆ é‡è¦ç³»ç»Ÿç›®å½•
    è™½ç„¶è„šæœ¬åªåˆ ç‰¹å®šåç§°çš„å­ç›®å½•ï¼Œä½†å¢åŠ ä¸€å±‚æ£€æŸ¥æ›´å®‰å…¨
    """
    path_str = str(path).lower()
    # é˜²æ­¢åˆ é™¤æ ¹ç›®å½•æˆ–æå…¶é‡è¦çš„ç³»ç»Ÿç›®å½• (è™½ç„¶é€’å½’é€»è¾‘é€šå¸¸ä¸ä¼šè§¦åŠï¼Œä½†é˜²æ‚£æœªç„¶)
    if path_str in [r'c:\windows', r'c:\program files', r'c:\users']:
        return False
    return True

# ==============================================================================
# ä¸»é€»è¾‘
# ==============================================================================

def scan_and_clean(target_dir, dry_run=True, args=None):
    target_path = Path(target_dir)
    if not target_path.exists():
        print(f"âŒ é”™è¯¯: ç›®å½•ä¸å­˜åœ¨ - {target_dir}")
        return

    print(f"\nğŸ” æ­£åœ¨æ‰«æ: {target_dir}")
    print(f"   æ¨¡å¼: {'ğŸ‘€ æ¨¡æ‹Ÿè¿è¡Œ (ä¸åˆ é™¤)' if dry_run else 'ğŸ—‘ï¸  å®é™…æ¸…ç†æ¨¡å¼'}")
    print("-" * 60)

    found_dirs = []
    found_files = []
    total_freed_space = 0

    # éå†ç›®å½•
    # ä½¿ç”¨ os.walk å¹¶è‡ªä¸‹è€Œä¸Š (topdown=False) å¹¶ä¸é€‚ç”¨ï¼Œå› ä¸ºæˆ‘ä»¬éœ€è¦å‰ªæ
    # è¿™é‡Œä½¿ç”¨ os.walk(topdown=True) ä»¥ä¾¿ä¿®æ”¹ dirs åˆ—è¡¨è¿›è¡Œå‰ªæ
    for root, dirs, files in os.walk(target_path, topdown=True):
        root_path = Path(root)

        # 1. æ£€æŸ¥å¹¶æ ‡è®°è¦åˆ é™¤çš„ç›®å½•
        # ä½¿ç”¨åˆ‡ç‰‡å‰¯æœ¬éå†ï¼Œä»¥ä¾¿åœ¨å¾ªç¯ä¸­å®‰å…¨åœ°ä¿®æ”¹ dirs
        for d in dirs[:]:
            if d in DIRS_TO_DELETE:
                full_path = root_path / d
                if is_safe_to_delete(full_path):
                    size = get_size(full_path)
                    found_dirs.append((full_path, size))
                    total_freed_space += size
                    # ä» os.walk çš„éå†åˆ—è¡¨ä¸­ç§»é™¤ï¼Œé¿å…è¿›å…¥å·²åˆ é™¤çš„ç›®å½•
                    dirs.remove(d)
        
        # 2. æ£€æŸ¥è¦åˆ é™¤çš„æ–‡ä»¶
        for f in files:
            if f in FILES_TO_DELETE:
                full_path = root_path / f
                size = get_size(full_path)
                found_files.append((full_path, size))
                total_freed_space += size

    # è¾“å‡ºç»“æœ
    if not found_dirs and not found_files:
        print("âœ… æœªå‘ç°éœ€è¦æ¸…ç†çš„æ–‡ä»¶æˆ–ç›®å½•ã€‚")
        return

    # æ‰“å°åˆ—è¡¨
    print(f"ğŸ“¦ å‘ç°å¯æ¸…ç†é¡¹:")
    for p, s in found_dirs:
        print(f"   [DIR]  {p} ({format_size(s)})")
    for p, s in found_files:
        print(f"   [FILE] {p} ({format_size(s)})")

    print("-" * 60)
    print(f"ğŸ“Š ç»Ÿè®¡: ç›®å½• {len(found_dirs)} ä¸ª, æ–‡ä»¶ {len(found_files)} ä¸ª")
    print(f"ğŸ’¾ é¢„è®¡é‡Šæ”¾ç©ºé—´: {format_size(total_freed_space)}")
    print("-" * 60)

    # æ‰§è¡Œåˆ é™¤
    if not dry_run:
        if args.yes:
            confirm = 'y'
        else:
            confirm = input("âš ï¸  ç¡®è®¤è¦åˆ é™¤ä»¥ä¸Šæ‰€æœ‰é¡¹ç›®å—ï¼Ÿ(y/n): ").strip().lower()
        
        if confirm == 'y':
            print("\nğŸš€ å¼€å§‹æ¸…ç†...")
            deleted_count = 0
            
            # åˆ é™¤ç›®å½•
            for p, _ in found_dirs:
                try:
                    if p.exists():
                        shutil.rmtree(p)
                        print(f"   âœ… å·²åˆ é™¤: {p}")
                        deleted_count += 1
                except Exception as e:
                    print(f"   âŒ åˆ é™¤å¤±è´¥ {p}: {e}")

            # åˆ é™¤æ–‡ä»¶
            for p, _ in found_files:
                try:
                    if p.exists():
                        os.remove(p)
                        print(f"   âœ… å·²åˆ é™¤: {p}")
                        deleted_count += 1
                except Exception as e:
                    print(f"   âŒ åˆ é™¤å¤±è´¥ {p}: {e}")
            
            print(f"\nâœ¨ æ¸…ç†å®Œæˆï¼å…±åˆ é™¤ {deleted_count} ä¸ªé¡¹ç›®ã€‚")
        else:
            print("\nğŸš« æ“ä½œå·²å–æ¶ˆã€‚")
    else:
        print("\nğŸ’¡ æç¤º: å½“å‰ä¸ºæ¨¡æ‹Ÿæ¨¡å¼ã€‚")
        print("   è¦æ‰§è¡Œå®é™…åˆ é™¤ï¼Œè¯·è¿è¡Œ: python clean_archive.py --run")
        print("   æˆ–è€…åœ¨ VS Code ä¸­ç›´æ¥ä¿®æ”¹è„šæœ¬ä¸­çš„é»˜è®¤å‚æ•°ã€‚")

if __name__ == "__main__":
    parser = argparse.ArgumentParser(description="æºç ç›®å½•æ¸…ç†å·¥å…·")
    parser.add_argument("path", nargs="?", default=DEFAULT_TARGET_DIR, help="è¦æ¸…ç†çš„ç›®å½•è·¯å¾„")
    parser.add_argument("--run", action="store_true", help="æ‰§è¡Œå®é™…åˆ é™¤æ“ä½œ")
    parser.add_argument("-y", "--yes", action="store_true", help="è‡ªåŠ¨ç¡®è®¤åˆ é™¤ (éäº¤äº’æ¨¡å¼)")
    
    args = parser.parse_args()
    
    scan_and_clean(args.path, dry_run=not args.run, args=args)
