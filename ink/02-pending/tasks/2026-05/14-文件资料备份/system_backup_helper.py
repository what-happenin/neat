import os
import shutil
import datetime
import winreg
import json
import subprocess
from pathlib import Path

# ==============================================================================
# é…ç½®
# ==============================================================================

# è·å–å½“å‰ç”¨æˆ·ä¸»ç›®å½• (e.g. C:\Users\hongj)
USER_HOME = Path(os.path.expanduser("~"))
APP_DATA = USER_HOME / "AppData" / "Roaming"
LOCAL_APP_DATA = USER_HOME / "AppData" / "Local"
DOCUMENTS = USER_HOME / "Documents"

# å¤‡ä»½è¾“å‡ºç›®å½• (å½“å‰è„šæœ¬æ‰€åœ¨ç›®å½•ä¸‹çš„ backup_data)
# ä¾‹å¦‚: c:\Users\hongj\source\lab\neat\ink\02-pending\tasks\2026-05\14-æ–‡ä»¶èµ„æ–™å¤‡ä»½\backup_data_20260520_100000
BACKUP_ROOT = Path(__file__).parent / f"backup_data_{datetime.datetime.now().strftime('%Y%m%d_%H%M%S')}"

# ==============================================================================
# 1. è‡ªåŠ¨å¤‡ä»½æ¸…å• (å°æ–‡ä»¶/é…ç½®)
# ==============================================================================
# æ ¼å¼: ("æºè·¯å¾„(ç›¸å¯¹äºUSER_HOME)", "ç›®æ ‡å­ç›®å½•", "è¯´æ˜")
AUTO_BACKUP_TARGETS = [
    # --- Git & SSH ---
    (".ssh", "ssh", "SSHå¯†é’¥ (GitHub/Giteeè®¿é—®ä»¤ç‰Œ)"),
    (".gitconfig", "git", "Gitå…¨å±€é…ç½®"),
    
    # --- å¼€å‘ç¯å¢ƒ ---
    (".npmrc", "dev_env", "NPMé…ç½®"),
    (".yarnrc", "dev_env", "Yarné…ç½®"),
    (".m2/settings.xml", "dev_env/maven", "Mavené…ç½®"),
    (".docker/config.json", "dev_env/docker", "Dockeré…ç½®"),
    (".rdm/connections.json", "dev_env/redis", "Redisæ¡Œé¢ç®¡ç†è¿æ¥"),
    (".android/adbkey", "dev_env/android", "Android Debug Bridge Key"),
    (".android/adbkey.pub", "dev_env/android", "Android Debug Bridge PubKey"),
    
    # --- å·¥å…·è½¯ä»¶é…ç½® ---
    ("AppData/Roaming/npm/etc", "dev_env/npm_global", "NPMå…¨å±€é…ç½®"),
    ("AppData/Roaming/picgo/data.json", "tools/picgo", "PicGoå›¾åºŠé…ç½® (å«Key)"),
    ("AppData/Roaming/FTPRush/RushCfg.xml", "tools/ftprush", "FTPRushé…ç½®"),
    ("AppData/Roaming/FTPRush/RushSite.xml", "tools/ftprush", "FTPRushç«™ç‚¹"), # å‡è®¾æ–‡ä»¶åï¼Œæ ¹æ®ä¹‹å‰LSå¯èƒ½æ˜¯ RushCmd.xml æˆ–å…¶ä»–ï¼Œè¿™é‡Œå¤‡ä»½æ•´ä¸ªç›®å½•æ›´ç¨³å¦¥ï¼Œå¦‚ä¸‹æ–¹é€»è¾‘
    
    # --- ç¼–è¾‘å™¨/IDE (ä»…å¤‡ä»½å…³é”®é…ç½®) ---
    ("AppData/Roaming/Code/User/settings.json", "editors/vscode", "VSCodeè®¾ç½®"),
    ("AppData/Roaming/Code/User/keybindings.json", "editors/vscode", "VSCodeå¿«æ·é”®"),
    ("AppData/Roaming/Code/User/snippets", "editors/vscode/snippets", "VSCodeä»£ç ç‰‡æ®µ"),
    
    ("AppData/Roaming/Trae/User/settings.json", "editors/trae", "Traeè®¾ç½®"),
    ("AppData/Roaming/Trae/User/keybindings.json", "editors/trae", "Traeå¿«æ·é”®"),
    ("AppData/Roaming/Trae/User/config.json", "editors/trae", "TraeåŸºç¡€é…ç½®"),
    
    # Cursor è¿˜æ˜¯ä¿ç•™ä¸€ä¸‹ï¼Œä»¥é˜²ä¸‡ä¸€
    ("AppData/Roaming/Cursor/User/settings.json", "editors/cursor", "Cursorè®¾ç½®"),
    ("AppData/Roaming/Cursor/User/keybindings.json", "editors/cursor", "Cursorå¿«æ·é”®"),
    
    ("AppData/Roaming/HBuilder X/user", "editors/hbuilder", "HBuilderç”¨æˆ·é…ç½®"),
    ("AppData/Roaming/Notepad++/config.xml", "editors/notepad++", "Notepad++é…ç½®"),
    
    # --- ç¬”è®°ä¸æ–‡æ¡£å·¥å…· ---
    ("AppData/Roaming/Typora/conf", "tools/typora", "Typoraé…ç½®"),
    ("AppData/Roaming/Typora/themes", "tools/typora/themes", "Typoraä¸»é¢˜"),
    ("AppData/Roaming/Anki2/prefs21.db", "tools/anki", "Ankiåå¥½"),
    
    # --- æ•°æ®åº“å®¢æˆ·ç«¯è¿æ¥ ---
    ("Documents/Navicat/Premium/profiles", "tools/navicat_profiles", "Navicatè¿æ¥é…ç½®"),

    # --- APIè°ƒè¯•å·¥å…· ---
    ("AppData/Roaming/Postman", "tools/postman", "Postmanæ•°æ®"),
]

# é¢å¤–å¤„ç†æ•´ä¸ªç›®å½•çš„å¤‡ä»½ï¼ˆå¦‚æœä¸Šé¢æ— æ³•ç²¾ç¡®æŒ‡å®šæ–‡ä»¶ï¼‰
# æ ¼å¼: ("æºè·¯å¾„(ç›¸å¯¹äºUSER_HOME)", "ç›®æ ‡å­ç›®å½•")
DIR_BACKUP_TARGETS = [
    ("AppData/Roaming/FTPRush", "tools/ftprush_full"), # å¤‡ä»½ FTPRush å®Œæ•´é…ç½®
]

# ==============================================================================
# 2. æ‰‹åŠ¨æ£€æŸ¥æ¸…å• (å¤§æ–‡ä»¶/å¤æ‚ç›®å½•)
# ==============================================================================
MANUAL_CHECK_TARGETS = [
    (DOCUMENTS / "WeChat Files", "å¾®ä¿¡èŠå¤©è®°å½• (å»ºè®®æ‰‹åŠ¨å¤åˆ¶åˆ°ç§»åŠ¨ç¡¬ç›˜)"),
    (USER_HOME / "JoplinBackup", "Joplin å¤‡ä»½ç›®å½• (å¦‚æœä½¿ç”¨Joplin)"),
]

# ==============================================================================
# å·¥å…·å‡½æ•°
# ==============================================================================

def log(msg):
    print(f"[Backup] {msg}")

def copy_item(src, dest):
    """å¤åˆ¶æ–‡ä»¶æˆ–ç›®å½•"""
    try:
        if src.is_file():
            dest.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(src, dest)
            log(f"âœ… å·²å¤‡ä»½æ–‡ä»¶: {src.name}")
        elif src.is_dir():
            if dest.exists():
                shutil.rmtree(dest)
            shutil.copytree(src, dest)
            log(f"âœ… å·²å¤‡ä»½ç›®å½•: {src.name}")
    except Exception as e:
        log(f"âŒ å¤‡ä»½å¤±è´¥ {src}: {e}")

def get_installed_software_registry():
    """ä»æ³¨å†Œè¡¨è·å–å·²å®‰è£…è½¯ä»¶åˆ—è¡¨ (å¢å¼ºç‰ˆï¼Œæ”¯æŒ32/64ä½è§†å›¾)"""
    software_list = set()
    
    # éœ€è¦éå†çš„æ³¨å†Œè¡¨è·¯å¾„
    sub_key = r"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"
    
    # ç»„åˆ: (æ ¹é”®, è§†å›¾æ ‡å¿—)
    # Windows 64ä½ç³»ç»Ÿä¸‹ï¼Œ32ä½ç¨‹åºæ³¨å†Œè¡¨åœ¨ WOW6432Nodeï¼Œä½†é€šè¿‡ KEY_WOW64_32KEY æ ‡å¿—è®¿é—®
    access_modes = [0, winreg.KEY_WOW64_64KEY, winreg.KEY_WOW64_32KEY]
    hkeys = [winreg.HKEY_LOCAL_MACHINE, winreg.HKEY_CURRENT_USER]

    for root in hkeys:
        for mode in access_modes:
            try:
                # OpenKey å¯èƒ½éœ€è¦ç‰¹å®šçš„ access æƒé™ï¼Œè¿™é‡Œä½¿ç”¨ KEY_READ | mode
                with winreg.OpenKey(root, sub_key, 0, winreg.KEY_READ | mode) as key:
                    for i in range(0, winreg.QueryInfoKey(key)[0]):
                        try:
                            sub_key_name = winreg.EnumKey(key, i)
                            with winreg.OpenKey(key, sub_key_name) as sub:
                                try:
                                    display_name = winreg.QueryValueEx(sub, "DisplayName")[0]
                                    if display_name:
                                        software_list.add(display_name.strip())
                                except FileNotFoundError:
                                    pass
                        except OSError:
                            continue
            except OSError:
                continue
    
    return sorted(list(software_list))

def get_installed_software_powershell():
    """å°è¯•ä½¿ç”¨ PowerShell è·å–è½¯ä»¶åˆ—è¡¨ (ä½œä¸ºè¡¥å……)"""
    try:
        # ä½¿ç”¨ Get-ItemProperty æ‰«æå¸¸è§çš„ Uninstall è·¯å¾„
        # æ³¨æ„: ä½¿ç”¨ Select-Object -ExpandProperty DisplayName ç›´æ¥è·å–å­—ç¬¦ä¸²åˆ—è¡¨ï¼Œé¿å… Format-Table çš„æ ¼å¼é—®é¢˜
        cmd = r'Get-ItemProperty HKLM:\Software\Wow6432Node\Microsoft\Windows\CurrentVersion\Uninstall\*, HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\*, HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\* -ErrorAction SilentlyContinue | Select-Object -ExpandProperty DisplayName -ErrorAction SilentlyContinue'
        
        # å°è¯• GBK (ä¸­æ–‡Windowsé»˜è®¤)
        result = subprocess.run(["powershell", "-Command", cmd], capture_output=True, text=True, encoding='gbk', errors='ignore')
        
        if result.returncode != 0 or not result.stdout.strip():
             # å†æ¬¡å°è¯• utf-8
            result = subprocess.run(["powershell", "-Command", cmd], capture_output=True, text=True, encoding='utf-8', errors='ignore')
            
        lines = result.stdout.strip().split('\n')
        apps = [line.strip() for line in lines if line.strip()]
        log(f"â„¹ï¸ PowerShell æ‰«æåˆ° {len(apps)} ä¸ªåº”ç”¨")
        return apps
    except Exception as e:
        log(f"âš ï¸ PowerShell è·å–è½¯ä»¶åˆ—è¡¨å¤±è´¥: {e}")
        return []

# ==============================================================================
# ä¸»é€»è¾‘
# ==============================================================================

def main():
    print("ğŸš€ å¼€å§‹æ‰§è¡Œç³»ç»Ÿç²¾ç®€å¤‡ä»½æ£€æŸ¥...")
    print(f"ğŸ“‚ å¤‡ä»½ç›®å½•ä½ç½®: {BACKUP_ROOT}")
    print(f"â„¹ï¸  è¯¥ç›®å½•ä½äºè„šæœ¬åŒä¸€çº§æ–‡ä»¶å¤¹ä¸‹")
    print("-" * 60)
    
    if not BACKUP_ROOT.exists():
        BACKUP_ROOT.mkdir(parents=True)

    # 1. æ‰§è¡Œè‡ªåŠ¨å¤‡ä»½ (æ–‡ä»¶/å°ç›®å½•)
    print("\n--- æ­£åœ¨æ‰§è¡Œè‡ªåŠ¨å¤‡ä»½ (æ ¸å¿ƒé…ç½®) ---")
    for src_rel, dest_rel, desc in AUTO_BACKUP_TARGETS:
        src_path = USER_HOME / src_rel
        dest_path = BACKUP_ROOT / dest_rel
        
        # å¦‚æœç›®æ ‡æ˜¯æ–‡ä»¶ï¼Œdest_path åº”è¯¥åŒ…å«æ–‡ä»¶å
        if src_path.is_file():
            dest_path = dest_path / src_path.name
            
        if src_path.exists():
            copy_item(src_path, dest_path)
        else:
            pass # é™é»˜è·³è¿‡ä¸å­˜åœ¨çš„æ–‡ä»¶

    # 2. æ‰§è¡Œç›®å½•å¤‡ä»½
    for src_rel, dest_rel in DIR_BACKUP_TARGETS:
        src_path = USER_HOME / src_rel
        dest_path = BACKUP_ROOT / dest_rel
        if src_path.exists():
            copy_item(src_path, dest_path)

    # 3. å¯¼å‡ºè½¯ä»¶åˆ—è¡¨ (æ··åˆæ¨¡å¼)
    print("\n--- æ­£åœ¨å¯¼å‡ºå·²å®‰è£…è½¯ä»¶åˆ—è¡¨ ---")
    try:
        reg_softwares = get_installed_software_registry()
        ps_softwares = get_installed_software_powershell()
        
        # åˆå¹¶å¹¶å»é‡
        all_softwares = sorted(list(set(reg_softwares + ps_softwares)))
        
        with open(BACKUP_ROOT / "installed_software_list.txt", "w", encoding="utf-8") as f:
            f.write("=== å·²å®‰è£…è½¯ä»¶æ¸…å• (æ³¨å†Œè¡¨ + PowerShell) ===\n")
            f.write(f"å¯¼å‡ºæ—¶é—´: {datetime.datetime.now()}\n")
            f.write(f"ç»Ÿè®¡æ•°é‡: {len(all_softwares)}\n\n")
            for sw in all_softwares:
                f.write(f"- {sw}\n")
        log(f"âœ… å·²ç”Ÿæˆè½¯ä»¶æ¸…å•: installed_software_list.txt ({len(all_softwares)} ä¸ªåº”ç”¨)")
    except Exception as e:
        log(f"âŒ è½¯ä»¶åˆ—è¡¨å¯¼å‡ºå¤±è´¥: {e}")

    # 4. æé†’æ‰‹åŠ¨å¤‡ä»½
    print("\n" + "="*60)
    print("âš ï¸  ã€æ‰‹åŠ¨æ£€æŸ¥æç¤ºã€‘ âš ï¸")
    print("="*60)
    
    found_manual = False
    for path, desc in MANUAL_CHECK_TARGETS:
        if path.exists():
            size_mb = 0
            try:
                # ç®€å•ä¼°ç®—å¤§å°
                size_bytes = sum(f.stat().st_size for f in path.glob('**/*') if f.is_file())
                size_mb = size_bytes / (1024 * 1024)
            except:
                pass
            
            print(f"ğŸ‘‰ [{desc}]")
            print(f"   è·¯å¾„: {path}")
            print(f"   çŠ¶æ€: å­˜åœ¨ (çº¦ {size_mb:.2f} MB)")
            print("-" * 40)
            found_manual = True
            
    if not found_manual:
        print("âœ… å¾®ä¿¡ç­‰å¤§æ–‡ä»¶ç›®å½•æœªæ£€æµ‹åˆ°ï¼Œæˆ–æ— éœ€å¤„ç†ã€‚")

    print(f"\nâœ¨ å¤‡ä»½è„šæœ¬æ‰§è¡Œå®Œæˆï¼")
    print(f"ğŸ“‚ æ‚¨çš„å¤‡ä»½æ–‡ä»¶å·²ä¿å­˜åœ¨: \n   {BACKUP_ROOT}")

if __name__ == "__main__":
    main()
