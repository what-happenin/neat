import winreg
import json
import datetime
import re
from pathlib import Path

# ==============================================================================
# é…ç½®
# ==============================================================================
OUTPUT_DIR = Path(__file__).parent / f"backup_data_{datetime.datetime.now().strftime('%Y%m%d_%H%M%S')}"

# è¿‡æ»¤è§„åˆ™ï¼šåç§°ä¸­åŒ…å«ä»¥ä¸‹å…³é”®è¯çš„é€šå¸¸å½’ç±»ä¸º "ç»„ä»¶/é©±åŠ¨/ç³»ç»Ÿå·¥å…·"ï¼Œä¸ä½œä¸ºä¸»è¦ç”¨æˆ·è½¯ä»¶å±•ç¤º
# ä½¿ç”¨æ­£åˆ™è¡¨è¾¾å¼è¿›è¡ŒåŒ¹é…
IGNORE_PATTERNS = [
    r"^Security Update for",
    r"^Update for",
    r"^Hotfix for",
    r"^Service Pack",
    r"^Microsoft .NET",  # .NET ç³»åˆ—å•ç‹¬å¤„ç†
    r"^Microsoft Visual C\+\+", # VC++ ç³»åˆ—å•ç‹¬å¤„ç†
    r"^Microsoft Windows Desktop Runtime",
    r"^Microsoft ASP\.NET",
    r"^Microsoft Edge", # Edge åŠå…¶ç»„ä»¶
    r"^Microsoft OneDrive",
    r"^Intel\(R\)",
    r"^NVIDIA",
    r"^Realtek",
    r"^AMD",
    r"Driver",
    r"Redistributable",
    r"SDK", # SDK é€šå¸¸å½’ç±»ä¸ºå¼€å‘å·¥å…·ï¼Œè§†æƒ…å†µè€Œå®šï¼Œè¿™é‡Œå…ˆä½œä¸ºç»„ä»¶ï¼Œæˆ–è€…å•ç‹¬åˆ—å‡º
    r"Targeting Pack",
    r"AppHost Pack",
    r"Shared Framework",
    r"Windows PC Health Check",
]

# éœ€è¦å•ç‹¬åˆ†ç»„èšåˆçš„ç‰¹å®šè½¯ä»¶ï¼ˆå¦‚ .NET, VC++ï¼‰
# æ ¼å¼: (Regex, CategoryName)
GROUP_RULES = [
    (r"Microsoft .NET", "Microsoft .NET Runtimes & SDKs"),
    (r"Microsoft Visual C\+\+", "Microsoft Visual C++ Redistributables"),
    (r"Microsoft.*SDK", "Microsoft Development SDKs"),
    (r"Microsoft.*Targeting Pack", "Microsoft Development SDKs"),
    (r"Microsoft.*AppHost Pack", "Microsoft Development SDKs"),
    (r"Python", "Python Interpreters"), # èšåˆ Python ç‰ˆæœ¬
    (r"Java|JDK|JRE", "Java Runtimes"),
]

def get_registry_software():
    """éå†æ³¨å†Œè¡¨è·å–å®‰è£…è½¯ä»¶ä¿¡æ¯"""
    software_list = {} # ä½¿ç”¨ Dict å»é‡: {DisplayName: {version, date, publisher}}

    # å®šä¹‰è¦éå†çš„æ³¨å†Œè¡¨è·¯å¾„
    sub_key = r"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"
    
    # å®šä¹‰éå†çš„æ ¹é”®å’Œè§†å›¾
    # HKEY_LOCAL_MACHINE (64-bit & 32-bit), HKEY_CURRENT_USER
    scan_targets = [
        (winreg.HKEY_LOCAL_MACHINE, winreg.KEY_WOW64_64KEY),
        (winreg.HKEY_LOCAL_MACHINE, winreg.KEY_WOW64_32KEY),
        (winreg.HKEY_CURRENT_USER, 0)
    ]

    for hkey_root, key_flag in scan_targets:
        try:
            # å°è¯•æ‰“å¼€ Uninstall é”®
            # æ³¨æ„: æŸäº›æƒé™ä¸‹å¯èƒ½éœ€è¦ try-except
            with winreg.OpenKey(hkey_root, sub_key, 0, winreg.KEY_READ | key_flag) as key:
                num_subkeys = winreg.QueryInfoKey(key)[0]
                
                for i in range(num_subkeys):
                    try:
                        subkey_name = winreg.EnumKey(key, i)
                        with winreg.OpenKey(key, subkey_name) as sub:
                            try:
                                display_name = winreg.QueryValueEx(sub, "DisplayName")[0].strip()
                                if not display_name:
                                    continue
                                
                                # è·å–å…¶ä»–ä¿¡æ¯
                                try:
                                    display_version = winreg.QueryValueEx(sub, "DisplayVersion")[0]
                                except FileNotFoundError:
                                    display_version = ""
                                
                                try:
                                    publisher = winreg.QueryValueEx(sub, "Publisher")[0]
                                except FileNotFoundError:
                                    publisher = ""
                                    
                                try:
                                    install_date = winreg.QueryValueEx(sub, "InstallDate")[0]
                                    # æ ¼å¼åŒ–æ—¥æœŸ YYYYMMDD -> YYYY-MM-DD
                                    if len(install_date) == 8:
                                        install_date = f"{install_date[:4]}-{install_date[4:6]}-{install_date[6:]}"
                                except FileNotFoundError:
                                    install_date = ""

                                # æ’é™¤ç³»ç»Ÿç»„ä»¶æ ‡å¿— (SystemComponent = 1)
                                try:
                                    system_component = winreg.QueryValueEx(sub, "SystemComponent")[0]
                                    if system_component == 1:
                                        continue
                                except FileNotFoundError:
                                    pass
                                
                                # æ’é™¤çˆ¶é”®å¸è½½ (ParentKeyName å­˜åœ¨é€šå¸¸æ„å‘³ç€å®ƒæ˜¯è¡¥ä¸æˆ–å­ç»„ä»¶)
                                try:
                                    winreg.QueryValueEx(sub, "ParentKeyName")[0]
                                    # æš‚æ—¶ä¸è¿‡æ»¤ ParentKeyNameï¼Œæœ‰æ—¶å®ƒæ˜¯æœ‰æ•ˆçš„å­æ¨¡å—
                                except FileNotFoundError:
                                    pass

                                # å­˜å…¥å­—å…¸ï¼Œåæ¥çš„è¦†ç›–å…ˆå‰çš„ï¼ˆé€šå¸¸åŒåè½¯ä»¶æˆ‘ä»¬ä¼šè®¤ä¸ºæ˜¯ä¸€ä¸ªï¼Œæˆ–è€…ä¿ç•™ç‰ˆæœ¬å·ä¸åŒçš„ï¼‰
                                # ä¸ºäº†ä¿ç•™å¤šç‰ˆæœ¬ï¼Œæˆ‘ä»¬å¯ä»¥ç”¨ (Name, Version) åš Keyï¼Œæˆ–è€…åªç”¨ Name åš Key ä½†æŠŠ Version å­˜åˆ—è¡¨
                                # ç”¨æˆ·éœ€æ±‚æ˜¯ "ä¿ç•™ä¸€ä¸ªä¸»è¦ç‰ˆæœ¬"ï¼Œæ‰€ä»¥æˆ‘ä»¬å°½é‡èšåˆ
                                
                                # ç­–ç•¥ï¼šå®Œå…¨ç›¸åŒçš„åç§°ï¼Œä¿ç•™ä¿¡æ¯æœ€å…¨çš„é‚£ä¸ª
                                if display_name in software_list:
                                    old_ver = software_list[display_name]['version']
                                    if not old_ver and display_version:
                                        software_list[display_name]['version'] = display_version
                                    if not software_list[display_name]['date'] and install_date:
                                        software_list[display_name]['date'] = install_date
                                else:
                                    software_list[display_name] = {
                                        "name": display_name,
                                        "version": display_version,
                                        "publisher": publisher,
                                        "date": install_date
                                    }

                            except OSError:
                                continue
                    except OSError:
                        continue
        except OSError:
            continue

    return list(software_list.values())

def categorize_software(apps):
    """å¯¹è½¯ä»¶è¿›è¡Œåˆ†ç±»å’Œæ¸…æ´—"""
    
    cleaned_data = {
        "Main": [],
        "DevTools": [], # å¼€å‘å·¥å…·
        "Runtimes": [], # è¿è¡Œåº“/ç»„ä»¶
        "Drivers": [],  # é©±åŠ¨
        "Others": []    # å…¶ä»–
    }
    
    # èšåˆè®¡æ•°å™¨
    group_summary = {}

    # 2. å®šä¹‰è¿è¡Œåº“/ç»„ä»¶èšåˆè§„åˆ™ (æ­£åˆ™åŒ¹é… -> å½’ç±»å)
    # æ³¨æ„ï¼šä½¿ç”¨è´Ÿå‘å…ˆè¡Œæ–­è¨€ (?!...) æ’é™¤ä¸»è¦åº”ç”¨ï¼Œé¿å…è¯¯æ€
    group_patterns = [
        (r'Microsoft Visual C\+\+', 'Microsoft Visual C++ Redistributables'),
        (r'Microsoft .NET', 'Microsoft .NET Runtimes & SDKs'),
        (r'Java(TM)? SE Development Kit', 'Java SE Development Kit'),
        (r'Java(TM)? \d+', 'Java Runtimes'),
        (r'Python \d+\.', 'Python Interpreters'),
        (r'Microsoft SQL Server (?!Management Studio).*', 'Microsoft SQL Server Components'), # æ’é™¤ SSMS
        (r'^Microsoft System CLR Types.*', 'Microsoft SQL Server Components'),
        (r'^Microsoft VSS Writer.*', 'Microsoft SQL Server Components'),
        (r'^Microsoft Azure (?!Data Studio).*', 'Microsoft Azure SDKs & Tools'), # æ’é™¤ Azure Data Studio
        (r'^Microsoft Visual Studio (?!Code|Community|Enterprise|Professional).*', 'Microsoft Visual Studio Components'), # æ’é™¤ VS IDE å’Œ VS Code
        (r'^Microsoft Help Viewer.*', 'Microsoft Help Viewer'),
        (r'^Windows Software Development Kit.*', 'Windows SDKs'),
        (r'^IIS.*', 'IIS Components'),
    ]

    # 3. å®šä¹‰è¿‡æ»¤è§„åˆ™ (æ­£åˆ™åŒ¹é… -> ä¸¢å¼ƒ)
    # æ’é™¤ç³»ç»Ÿç»„ä»¶ã€é©±åŠ¨ã€æ›´æ–°è¡¥ä¸ã€å¸è½½ç¨‹åºç­‰
    exclude_patterns = [
        r'^Microsoft Visual C\+\+ \d+ Minimum Runtime',
        r'^Microsoft Visual C\+\+ \d+ Additional Runtime',
        r'^Update for',
        r'^Security Update for',
        r'^Hotfix for',
        r'^Service Pack',
        r'^Windows Driver Package',
        r'^Microsoft Update Health Tools',
        r'^Mozilla Maintenance Service',
        r'^Windows SDK AddOn',
        r'Driver',
        r'Realtek.*Audio',
        r'Realtek.*Ethernet',
        r'NVIDIA.*',
        r'Intel\(R\).*',
        r'AMD .*',
        r'^InfoService.*', # é“¶è¡Œæ’ä»¶
        r'^ylplatform', # æ¸¸æˆå¹³å°ç»„ä»¶
        r'.*Updater$',
        r'.*Helper$',
    ]

    for app in apps:
        name = app['name']
        info = app
        
        # 1. è¿‡æ»¤æ‰ä¸éœ€è¦çš„æ¡ç›®
        if any(re.search(p, name, re.IGNORECASE) for p in exclude_patterns):
            # ç‰¹æ®Šä¿ç•™ï¼šå¦‚æœç”¨æˆ·æŒ‡å®šè¦ä¿ç•™é©±åŠ¨ï¼Œå¯ä»¥æ”¾å®½ï¼Œä½†è¿™é‡Œé»˜è®¤è¿‡æ»¤
            # æ”¾å…¥ Drivers/Others ä»…ä½œç»Ÿè®¡æˆ–æŠ˜å æ˜¾ç¤ºï¼Ÿ
            # æ ¹æ®éœ€æ±‚ï¼Œ"ç³»ç»Ÿè‡ªå¸¦çš„å°±ä¸è¦äº†"ï¼Œæ‰€ä»¥ç›´æ¥è¿‡æ»¤æˆ–æ”¾å…¥ Drivers
            # ä¹‹å‰çš„é€»è¾‘æ˜¯æ”¾å…¥ Driversï¼Œè¿™é‡Œç»§ç»­ä¿æŒï¼Œä½†å¢åŠ æ›´å¤šè¿‡æ»¤
            if "Driver" in name or "Realtek" in name or "AMD" in name or "NVIDIA" in name:
                cleaned_data["Drivers"].append(info)
            else:
                # çº¯åƒåœ¾/ç³»ç»Ÿç»„ä»¶ï¼Œç›´æ¥ä¸¢å¼ƒæˆ–æ”¾å…¥ Others (è¿™é‡Œé€‰æ‹©æ”¾å…¥ Others ä»¥é˜²è¯¯åˆ )
                 cleaned_data["Others"].append(info)
            continue

        # 2. å°è¯•èšåˆ
        matched_group = False
        for pattern, group_name in group_patterns:
            if re.search(pattern, name, re.IGNORECASE):
                if group_name not in group_summary:
                    group_summary[group_name] = []
                group_summary[group_name].append(name.replace(group_name, "").strip())
                matched_group = True
                break
        
        if matched_group:
            # è®°å½•åˆ° Runtimes ç»Ÿè®¡ä¸­ (è™½ç„¶æœ‰äº›æ˜¯ Toolsï¼Œä½†ä¸ºäº†æ–‡æ¡£ç®€æ´æ”¾åœ¨ä¸€èµ·)
            # æˆ–è€…æˆ‘ä»¬å¯ä»¥æŠŠ Runtimes æ”¹åä¸º "Components & Runtimes"
            continue

        # 3. å‰©ä¸‹çš„ä½œä¸ºä¸»è¦åº”ç”¨
        cleaned_data["Main"].append(info)

    # å°†èšåˆç»“æœè½¬æ¢ä¸º Runtimes æ¡ç›®
    for group, items in group_summary.items():
        # æå–ç‰ˆæœ¬å·ç¤ºä¾‹ (ç®€å•çš„)
        versions = []
        for item in items:
            # å°è¯•ä»åç§°ä¸­æå–ç‰ˆæœ¬ï¼Œæˆ–è€…ç›´æ¥åˆ—å‡ºåç§°
            # è¿™é‡Œç®€å•åˆ—å‡ºå‰å‡ ä¸ªåç§°ä½œä¸ºè¯¦æƒ…
            versions.append(item if item else "Core")
        
        cleaned_data["Runtimes"].append({
            "name": f"{group} (Total: {len(items)})",
            "version": ", ".join(versions[:5]) + ("..." if len(versions)>5 else ""),
            "publisher": "Aggregated",
            "date": "-"
        })

    return cleaned_data

def generate_markdown(data, output_file):
    """ç”Ÿæˆ Markdown æ–‡æ¡£"""
    with open(output_file, "w", encoding="utf-8") as f:
        f.write("# ğŸ–¥ï¸ å·²å®‰è£…è½¯ä»¶æ¸…å• (ç²¾ç®€ç‰ˆ)\n\n")
        f.write(f"**ç”Ÿæˆæ—¶é—´**: {datetime.datetime.now().strftime('%Y-%m-%d %H:%M')}\n\n")
        f.write("> â„¹ï¸ è¯´æ˜ï¼šæœ¬åˆ—è¡¨å·²è¿‡æ»¤å¸¸è§çš„ç³»ç»Ÿç»„ä»¶ã€é©±åŠ¨ç¨‹åºå’Œå†—ä½™çš„æ›´æ–°è¡¥ä¸ï¼Œå¹¶å¯¹ .NET/VC++ ç­‰è¿è¡Œåº“è¿›è¡Œäº†èšåˆå±•ç¤ºã€‚\n\n")

        # 1. ä¸»è¦åº”ç”¨ (Main)
        f.write("## ğŸ“¦ ç”¨æˆ·åº”ç”¨ (User Applications)\n\n")
        f.write("| è½¯ä»¶åç§° | ç‰ˆæœ¬ | å‚å•† | å®‰è£…æ—¥æœŸ |\n")
        f.write("| :--- | :--- | :--- | :--- |\n")
        
        # æŒ‰åç§°æ’åº
        sorted_main = sorted(data["Main"], key=lambda x: x["name"].lower())
        for app in sorted_main:
            name = app['name'].replace("|", "\|")
            ver = app['version'] if app['version'] else "-"
            pub = app['publisher'] if app['publisher'] else "-"
            date = app['date'] if app['date'] else "-"
            f.write(f"| **{name}** | {ver} | {pub} | {date} |\n")
        f.write("\n")

        # 2. è¿è¡Œåº“ä¸ç»„ä»¶ (Runtimes)
        f.write("## ğŸ› ï¸ è¿è¡Œåº“ä¸å¼€å‘ç»„ä»¶ (Runtimes & SDKs)\n\n")
        f.write("| ç»„ä»¶ç³»åˆ— | åŒ…å«ç‰ˆæœ¬/è¯¦æƒ… | è¯´æ˜ |\n")
        f.write("| :--- | :--- | :--- |\n")
        
        sorted_runtimes = sorted(data["Runtimes"], key=lambda x: x["name"])
        for app in sorted_runtimes:
            name = app['name']
            ver = app['version']
            desc = "ç³»ç»Ÿè¿è¡Œå¿…éœ€ç»„ä»¶"
            if "SDK" in name: desc = "å¼€å‘å·¥å…·åŒ…"
            if "Python" in name: desc = "Python è§£é‡Šå™¨"
            f.write(f"| {name} | {ver} | {desc} |\n")
        f.write("\n")
        
        # 3. é©±åŠ¨ä¸å…¶ä»– (Drivers - å¯é€‰å±•ç¤ºï¼Œæˆ–è€…æŠ˜å )
        f.write("## ğŸ”Œ é©±åŠ¨ä¸ç¡¬ä»¶æ”¯æŒ (Drivers) [å·²æŠ˜å ]\n\n")
        f.write("<details>\n<summary>ç‚¹å‡»æŸ¥çœ‹è¯¦æƒ…</summary>\n\n")
        f.write("| åç§° | ç‰ˆæœ¬ | å‚å•† |\n")
        f.write("| :--- | :--- | :--- |\n")
        sorted_drivers = sorted(data["Drivers"], key=lambda x: x["name"].lower())
        for app in sorted_drivers:
             f.write(f"| {app['name']} | {app['version']} | {app['publisher']} |\n")
        f.write("\n</details>\n")

def main():
    print("ğŸš€ å¼€å§‹æ‰«æå·²å®‰è£…è½¯ä»¶...")
    
    # 1. æ‰«æ
    raw_apps = get_registry_software()
    print(f"âœ… æ‰«æå®Œæˆï¼ŒåŸå§‹æ¡ç›®æ•°: {len(raw_apps)}")
    
    # 2. æ¸…æ´—åˆ†ç±»
    cleaned_data = categorize_software(raw_apps)
    print(f"âœ… æ•°æ®æ¸…æ´—å®Œæˆ")
    print(f"   - ä¸»è¦åº”ç”¨: {len(cleaned_data['Main'])}")
    print(f"   - è¿è¡Œåº“ç»„: {len(cleaned_data['Runtimes'])}")
    print(f"   - é©±åŠ¨/æ‚é¡¹: {len(cleaned_data['Drivers'])}")
    
    # 3. è¾“å‡º
    if not OUTPUT_DIR.exists():
        OUTPUT_DIR.mkdir(parents=True)
        
    md_file = OUTPUT_DIR / "Software_List_Cleaned.md"
    json_file = OUTPUT_DIR / "software_raw.json"
    
    # ä¿å­˜ Raw JSON å¤‡æŸ¥
    with open(json_file, "w", encoding="utf-8") as f:
        json.dump(raw_apps, f, ensure_ascii=False, indent=2)
        
    # ç”Ÿæˆ Markdown
    generate_markdown(cleaned_data, md_file)
    
    print(f"\nâœ¨ æ–‡æ¡£ç”Ÿæˆå®Œæ¯•ï¼")
    print(f"ğŸ“„ æ¸…å•æ–‡ä»¶: {md_file}")
    print(f"ğŸ“„ åŸå§‹æ•°æ®: {json_file}")

if __name__ == "__main__":
    main()
