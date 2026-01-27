import os
import shutil
import datetime
import winreg
import json
import subprocess
from pathlib import Path

# ==============================================================================
# 配置
# ==============================================================================

# 获取当前用户主目录 (e.g. C:\Users\hongj)
USER_HOME = Path(os.path.expanduser("~"))
APP_DATA = USER_HOME / "AppData" / "Roaming"
LOCAL_APP_DATA = USER_HOME / "AppData" / "Local"
DOCUMENTS = USER_HOME / "Documents"

# 备份输出目录 (当前脚本所在目录下的 backup_data)
# 例如: c:\Users\hongj\source\lab\neat\ink\02-pending\tasks\2026-05\14-文件资料备份\backup_data_20260520_100000
BACKUP_ROOT = Path(__file__).parent / f"backup_data_{datetime.datetime.now().strftime('%Y%m%d_%H%M%S')}"

# ==============================================================================
# 1. 自动备份清单 (小文件/配置)
# ==============================================================================
# 格式: ("源路径(相对于USER_HOME)", "目标子目录", "说明")
AUTO_BACKUP_TARGETS = [
    # --- Git & SSH ---
    (".ssh", "ssh", "SSH密钥 (GitHub/Gitee访问令牌)"),
    (".gitconfig", "git", "Git全局配置"),
    
    # --- 开发环境 ---
    (".npmrc", "dev_env", "NPM配置"),
    (".yarnrc", "dev_env", "Yarn配置"),
    (".m2/settings.xml", "dev_env/maven", "Maven配置"),
    (".docker/config.json", "dev_env/docker", "Docker配置"),
    (".rdm/connections.json", "dev_env/redis", "Redis桌面管理连接"),
    (".android/adbkey", "dev_env/android", "Android Debug Bridge Key"),
    (".android/adbkey.pub", "dev_env/android", "Android Debug Bridge PubKey"),
    
    # --- 工具软件配置 ---
    ("AppData/Roaming/npm/etc", "dev_env/npm_global", "NPM全局配置"),
    ("AppData/Roaming/picgo/data.json", "tools/picgo", "PicGo图床配置 (含Key)"),
    ("AppData/Roaming/FTPRush/RushCfg.xml", "tools/ftprush", "FTPRush配置"),
    ("AppData/Roaming/FTPRush/RushSite.xml", "tools/ftprush", "FTPRush站点"), # 假设文件名，根据之前LS可能是 RushCmd.xml 或其他，这里备份整个目录更稳妥，如下方逻辑
    
    # --- 编辑器/IDE (仅备份关键配置) ---
    ("AppData/Roaming/Code/User/settings.json", "editors/vscode", "VSCode设置"),
    ("AppData/Roaming/Code/User/keybindings.json", "editors/vscode", "VSCode快捷键"),
    ("AppData/Roaming/Code/User/snippets", "editors/vscode/snippets", "VSCode代码片段"),
    
    ("AppData/Roaming/Trae/User/settings.json", "editors/trae", "Trae设置"),
    ("AppData/Roaming/Trae/User/keybindings.json", "editors/trae", "Trae快捷键"),
    ("AppData/Roaming/Trae/User/config.json", "editors/trae", "Trae基础配置"),
    
    # Cursor 还是保留一下，以防万一
    ("AppData/Roaming/Cursor/User/settings.json", "editors/cursor", "Cursor设置"),
    ("AppData/Roaming/Cursor/User/keybindings.json", "editors/cursor", "Cursor快捷键"),
    
    ("AppData/Roaming/HBuilder X/user", "editors/hbuilder", "HBuilder用户配置"),
    ("AppData/Roaming/Notepad++/config.xml", "editors/notepad++", "Notepad++配置"),
    
    # --- 笔记与文档工具 ---
    ("AppData/Roaming/Typora/conf", "tools/typora", "Typora配置"),
    ("AppData/Roaming/Typora/themes", "tools/typora/themes", "Typora主题"),
    ("AppData/Roaming/Anki2/prefs21.db", "tools/anki", "Anki偏好"),
    
    # --- 数据库客户端连接 ---
    ("Documents/Navicat/Premium/profiles", "tools/navicat_profiles", "Navicat连接配置"),

    # --- API调试工具 ---
    ("AppData/Roaming/Postman", "tools/postman", "Postman数据"),
]

# 额外处理整个目录的备份（如果上面无法精确指定文件）
# 格式: ("源路径(相对于USER_HOME)", "目标子目录")
DIR_BACKUP_TARGETS = [
    ("AppData/Roaming/FTPRush", "tools/ftprush_full"), # 备份 FTPRush 完整配置
]

# ==============================================================================
# 2. 手动检查清单 (大文件/复杂目录)
# ==============================================================================
MANUAL_CHECK_TARGETS = [
    (DOCUMENTS / "WeChat Files", "微信聊天记录 (建议手动复制到移动硬盘)"),
    (USER_HOME / "JoplinBackup", "Joplin 备份目录 (如果使用Joplin)"),
]

# ==============================================================================
# 工具函数
# ==============================================================================

def log(msg):
    print(f"[Backup] {msg}")

def copy_item(src, dest):
    """复制文件或目录"""
    try:
        if src.is_file():
            dest.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(src, dest)
            log(f"✅ 已备份文件: {src.name}")
        elif src.is_dir():
            if dest.exists():
                shutil.rmtree(dest)
            shutil.copytree(src, dest)
            log(f"✅ 已备份目录: {src.name}")
    except Exception as e:
        log(f"❌ 备份失败 {src}: {e}")

def get_installed_software_registry():
    """从注册表获取已安装软件列表 (增强版，支持32/64位视图)"""
    software_list = set()
    
    # 需要遍历的注册表路径
    sub_key = r"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"
    
    # 组合: (根键, 视图标志)
    # Windows 64位系统下，32位程序注册表在 WOW6432Node，但通过 KEY_WOW64_32KEY 标志访问
    access_modes = [0, winreg.KEY_WOW64_64KEY, winreg.KEY_WOW64_32KEY]
    hkeys = [winreg.HKEY_LOCAL_MACHINE, winreg.HKEY_CURRENT_USER]

    for root in hkeys:
        for mode in access_modes:
            try:
                # OpenKey 可能需要特定的 access 权限，这里使用 KEY_READ | mode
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
    """尝试使用 PowerShell 获取软件列表 (作为补充)"""
    try:
        # 使用 Get-ItemProperty 扫描常见的 Uninstall 路径
        # 注意: 使用 Select-Object -ExpandProperty DisplayName 直接获取字符串列表，避免 Format-Table 的格式问题
        cmd = r'Get-ItemProperty HKLM:\Software\Wow6432Node\Microsoft\Windows\CurrentVersion\Uninstall\*, HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\*, HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\* -ErrorAction SilentlyContinue | Select-Object -ExpandProperty DisplayName -ErrorAction SilentlyContinue'
        
        # 尝试 GBK (中文Windows默认)
        result = subprocess.run(["powershell", "-Command", cmd], capture_output=True, text=True, encoding='gbk', errors='ignore')
        
        if result.returncode != 0 or not result.stdout.strip():
             # 再次尝试 utf-8
            result = subprocess.run(["powershell", "-Command", cmd], capture_output=True, text=True, encoding='utf-8', errors='ignore')
            
        lines = result.stdout.strip().split('\n')
        apps = [line.strip() for line in lines if line.strip()]
        log(f"ℹ️ PowerShell 扫描到 {len(apps)} 个应用")
        return apps
    except Exception as e:
        log(f"⚠️ PowerShell 获取软件列表失败: {e}")
        return []

# ==============================================================================
# 主逻辑
# ==============================================================================

def main():
    print("🚀 开始执行系统精简备份检查...")
    print(f"📂 备份目录位置: {BACKUP_ROOT}")
    print(f"ℹ️  该目录位于脚本同一级文件夹下")
    print("-" * 60)
    
    if not BACKUP_ROOT.exists():
        BACKUP_ROOT.mkdir(parents=True)

    # 1. 执行自动备份 (文件/小目录)
    print("\n--- 正在执行自动备份 (核心配置) ---")
    for src_rel, dest_rel, desc in AUTO_BACKUP_TARGETS:
        src_path = USER_HOME / src_rel
        dest_path = BACKUP_ROOT / dest_rel
        
        # 如果目标是文件，dest_path 应该包含文件名
        if src_path.is_file():
            dest_path = dest_path / src_path.name
            
        if src_path.exists():
            copy_item(src_path, dest_path)
        else:
            pass # 静默跳过不存在的文件

    # 2. 执行目录备份
    for src_rel, dest_rel in DIR_BACKUP_TARGETS:
        src_path = USER_HOME / src_rel
        dest_path = BACKUP_ROOT / dest_rel
        if src_path.exists():
            copy_item(src_path, dest_path)

    # 3. 导出软件列表 (混合模式)
    print("\n--- 正在导出已安装软件列表 ---")
    try:
        reg_softwares = get_installed_software_registry()
        ps_softwares = get_installed_software_powershell()
        
        # 合并并去重
        all_softwares = sorted(list(set(reg_softwares + ps_softwares)))
        
        with open(BACKUP_ROOT / "installed_software_list.txt", "w", encoding="utf-8") as f:
            f.write("=== 已安装软件清单 (注册表 + PowerShell) ===\n")
            f.write(f"导出时间: {datetime.datetime.now()}\n")
            f.write(f"统计数量: {len(all_softwares)}\n\n")
            for sw in all_softwares:
                f.write(f"- {sw}\n")
        log(f"✅ 已生成软件清单: installed_software_list.txt ({len(all_softwares)} 个应用)")
    except Exception as e:
        log(f"❌ 软件列表导出失败: {e}")

    # 4. 提醒手动备份
    print("\n" + "="*60)
    print("⚠️  【手动检查提示】 ⚠️")
    print("="*60)
    
    found_manual = False
    for path, desc in MANUAL_CHECK_TARGETS:
        if path.exists():
            size_mb = 0
            try:
                # 简单估算大小
                size_bytes = sum(f.stat().st_size for f in path.glob('**/*') if f.is_file())
                size_mb = size_bytes / (1024 * 1024)
            except:
                pass
            
            print(f"👉 [{desc}]")
            print(f"   路径: {path}")
            print(f"   状态: 存在 (约 {size_mb:.2f} MB)")
            print("-" * 40)
            found_manual = True
            
    if not found_manual:
        print("✅ 微信等大文件目录未检测到，或无需处理。")

    print(f"\n✨ 备份脚本执行完成！")
    print(f"📂 您的备份文件已保存在: \n   {BACKUP_ROOT}")

if __name__ == "__main__":
    main()
