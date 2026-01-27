import winreg
import json
import datetime
import re
from pathlib import Path

# ==============================================================================
# 配置
# ==============================================================================
OUTPUT_DIR = Path(__file__).parent / f"backup_data_{datetime.datetime.now().strftime('%Y%m%d_%H%M%S')}"

# 过滤规则：名称中包含以下关键词的通常归类为 "组件/驱动/系统工具"，不作为主要用户软件展示
# 使用正则表达式进行匹配
IGNORE_PATTERNS = [
    r"^Security Update for",
    r"^Update for",
    r"^Hotfix for",
    r"^Service Pack",
    r"^Microsoft .NET",  # .NET 系列单独处理
    r"^Microsoft Visual C\+\+", # VC++ 系列单独处理
    r"^Microsoft Windows Desktop Runtime",
    r"^Microsoft ASP\.NET",
    r"^Microsoft Edge", # Edge 及其组件
    r"^Microsoft OneDrive",
    r"^Intel\(R\)",
    r"^NVIDIA",
    r"^Realtek",
    r"^AMD",
    r"Driver",
    r"Redistributable",
    r"SDK", # SDK 通常归类为开发工具，视情况而定，这里先作为组件，或者单独列出
    r"Targeting Pack",
    r"AppHost Pack",
    r"Shared Framework",
    r"Windows PC Health Check",
]

# 需要单独分组聚合的特定软件（如 .NET, VC++）
# 格式: (Regex, CategoryName)
GROUP_RULES = [
    (r"Microsoft .NET", "Microsoft .NET Runtimes & SDKs"),
    (r"Microsoft Visual C\+\+", "Microsoft Visual C++ Redistributables"),
    (r"Microsoft.*SDK", "Microsoft Development SDKs"),
    (r"Microsoft.*Targeting Pack", "Microsoft Development SDKs"),
    (r"Microsoft.*AppHost Pack", "Microsoft Development SDKs"),
    (r"Python", "Python Interpreters"), # 聚合 Python 版本
    (r"Java|JDK|JRE", "Java Runtimes"),
]

def get_registry_software():
    """遍历注册表获取安装软件信息"""
    software_list = {} # 使用 Dict 去重: {DisplayName: {version, date, publisher}}

    # 定义要遍历的注册表路径
    sub_key = r"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"
    
    # 定义遍历的根键和视图
    # HKEY_LOCAL_MACHINE (64-bit & 32-bit), HKEY_CURRENT_USER
    scan_targets = [
        (winreg.HKEY_LOCAL_MACHINE, winreg.KEY_WOW64_64KEY),
        (winreg.HKEY_LOCAL_MACHINE, winreg.KEY_WOW64_32KEY),
        (winreg.HKEY_CURRENT_USER, 0)
    ]

    for hkey_root, key_flag in scan_targets:
        try:
            # 尝试打开 Uninstall 键
            # 注意: 某些权限下可能需要 try-except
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
                                
                                # 获取其他信息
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
                                    # 格式化日期 YYYYMMDD -> YYYY-MM-DD
                                    if len(install_date) == 8:
                                        install_date = f"{install_date[:4]}-{install_date[4:6]}-{install_date[6:]}"
                                except FileNotFoundError:
                                    install_date = ""

                                # 排除系统组件标志 (SystemComponent = 1)
                                try:
                                    system_component = winreg.QueryValueEx(sub, "SystemComponent")[0]
                                    if system_component == 1:
                                        continue
                                except FileNotFoundError:
                                    pass
                                
                                # 排除父键卸载 (ParentKeyName 存在通常意味着它是补丁或子组件)
                                try:
                                    winreg.QueryValueEx(sub, "ParentKeyName")[0]
                                    # 暂时不过滤 ParentKeyName，有时它是有效的子模块
                                except FileNotFoundError:
                                    pass

                                # 存入字典，后来的覆盖先前的（通常同名软件我们会认为是一个，或者保留版本号不同的）
                                # 为了保留多版本，我们可以用 (Name, Version) 做 Key，或者只用 Name 做 Key 但把 Version 存列表
                                # 用户需求是 "保留一个主要版本"，所以我们尽量聚合
                                
                                # 策略：完全相同的名称，保留信息最全的那个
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
    """对软件进行分类和清洗"""
    
    cleaned_data = {
        "Main": [],
        "DevTools": [], # 开发工具
        "Runtimes": [], # 运行库/组件
        "Drivers": [],  # 驱动
        "Others": []    # 其他
    }
    
    # 聚合计数器
    group_summary = {}

    # 2. 定义运行库/组件聚合规则 (正则匹配 -> 归类名)
    # 注意：使用负向先行断言 (?!...) 排除主要应用，避免误杀
    group_patterns = [
        (r'Microsoft Visual C\+\+', 'Microsoft Visual C++ Redistributables'),
        (r'Microsoft .NET', 'Microsoft .NET Runtimes & SDKs'),
        (r'Java(TM)? SE Development Kit', 'Java SE Development Kit'),
        (r'Java(TM)? \d+', 'Java Runtimes'),
        (r'Python \d+\.', 'Python Interpreters'),
        (r'Microsoft SQL Server (?!Management Studio).*', 'Microsoft SQL Server Components'), # 排除 SSMS
        (r'^Microsoft System CLR Types.*', 'Microsoft SQL Server Components'),
        (r'^Microsoft VSS Writer.*', 'Microsoft SQL Server Components'),
        (r'^Microsoft Azure (?!Data Studio).*', 'Microsoft Azure SDKs & Tools'), # 排除 Azure Data Studio
        (r'^Microsoft Visual Studio (?!Code|Community|Enterprise|Professional).*', 'Microsoft Visual Studio Components'), # 排除 VS IDE 和 VS Code
        (r'^Microsoft Help Viewer.*', 'Microsoft Help Viewer'),
        (r'^Windows Software Development Kit.*', 'Windows SDKs'),
        (r'^IIS.*', 'IIS Components'),
    ]

    # 3. 定义过滤规则 (正则匹配 -> 丢弃)
    # 排除系统组件、驱动、更新补丁、卸载程序等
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
        r'^InfoService.*', # 银行插件
        r'^ylplatform', # 游戏平台组件
        r'.*Updater$',
        r'.*Helper$',
    ]

    for app in apps:
        name = app['name']
        info = app
        
        # 1. 过滤掉不需要的条目
        if any(re.search(p, name, re.IGNORECASE) for p in exclude_patterns):
            # 特殊保留：如果用户指定要保留驱动，可以放宽，但这里默认过滤
            # 放入 Drivers/Others 仅作统计或折叠显示？
            # 根据需求，"系统自带的就不要了"，所以直接过滤或放入 Drivers
            # 之前的逻辑是放入 Drivers，这里继续保持，但增加更多过滤
            if "Driver" in name or "Realtek" in name or "AMD" in name or "NVIDIA" in name:
                cleaned_data["Drivers"].append(info)
            else:
                # 纯垃圾/系统组件，直接丢弃或放入 Others (这里选择放入 Others 以防误删)
                 cleaned_data["Others"].append(info)
            continue

        # 2. 尝试聚合
        matched_group = False
        for pattern, group_name in group_patterns:
            if re.search(pattern, name, re.IGNORECASE):
                if group_name not in group_summary:
                    group_summary[group_name] = []
                group_summary[group_name].append(name.replace(group_name, "").strip())
                matched_group = True
                break
        
        if matched_group:
            # 记录到 Runtimes 统计中 (虽然有些是 Tools，但为了文档简洁放在一起)
            # 或者我们可以把 Runtimes 改名为 "Components & Runtimes"
            continue

        # 3. 剩下的作为主要应用
        cleaned_data["Main"].append(info)

    # 将聚合结果转换为 Runtimes 条目
    for group, items in group_summary.items():
        # 提取版本号示例 (简单的)
        versions = []
        for item in items:
            # 尝试从名称中提取版本，或者直接列出名称
            # 这里简单列出前几个名称作为详情
            versions.append(item if item else "Core")
        
        cleaned_data["Runtimes"].append({
            "name": f"{group} (Total: {len(items)})",
            "version": ", ".join(versions[:5]) + ("..." if len(versions)>5 else ""),
            "publisher": "Aggregated",
            "date": "-"
        })

    return cleaned_data

def generate_markdown(data, output_file):
    """生成 Markdown 文档"""
    with open(output_file, "w", encoding="utf-8") as f:
        f.write("# 🖥️ 已安装软件清单 (精简版)\n\n")
        f.write(f"**生成时间**: {datetime.datetime.now().strftime('%Y-%m-%d %H:%M')}\n\n")
        f.write("> ℹ️ 说明：本列表已过滤常见的系统组件、驱动程序和冗余的更新补丁，并对 .NET/VC++ 等运行库进行了聚合展示。\n\n")

        # 1. 主要应用 (Main)
        f.write("## 📦 用户应用 (User Applications)\n\n")
        f.write("| 软件名称 | 版本 | 厂商 | 安装日期 |\n")
        f.write("| :--- | :--- | :--- | :--- |\n")
        
        # 按名称排序
        sorted_main = sorted(data["Main"], key=lambda x: x["name"].lower())
        for app in sorted_main:
            name = app['name'].replace("|", "\|")
            ver = app['version'] if app['version'] else "-"
            pub = app['publisher'] if app['publisher'] else "-"
            date = app['date'] if app['date'] else "-"
            f.write(f"| **{name}** | {ver} | {pub} | {date} |\n")
        f.write("\n")

        # 2. 运行库与组件 (Runtimes)
        f.write("## 🛠️ 运行库与开发组件 (Runtimes & SDKs)\n\n")
        f.write("| 组件系列 | 包含版本/详情 | 说明 |\n")
        f.write("| :--- | :--- | :--- |\n")
        
        sorted_runtimes = sorted(data["Runtimes"], key=lambda x: x["name"])
        for app in sorted_runtimes:
            name = app['name']
            ver = app['version']
            desc = "系统运行必需组件"
            if "SDK" in name: desc = "开发工具包"
            if "Python" in name: desc = "Python 解释器"
            f.write(f"| {name} | {ver} | {desc} |\n")
        f.write("\n")
        
        # 3. 驱动与其他 (Drivers - 可选展示，或者折叠)
        f.write("## 🔌 驱动与硬件支持 (Drivers) [已折叠]\n\n")
        f.write("<details>\n<summary>点击查看详情</summary>\n\n")
        f.write("| 名称 | 版本 | 厂商 |\n")
        f.write("| :--- | :--- | :--- |\n")
        sorted_drivers = sorted(data["Drivers"], key=lambda x: x["name"].lower())
        for app in sorted_drivers:
             f.write(f"| {app['name']} | {app['version']} | {app['publisher']} |\n")
        f.write("\n</details>\n")

def main():
    print("🚀 开始扫描已安装软件...")
    
    # 1. 扫描
    raw_apps = get_registry_software()
    print(f"✅ 扫描完成，原始条目数: {len(raw_apps)}")
    
    # 2. 清洗分类
    cleaned_data = categorize_software(raw_apps)
    print(f"✅ 数据清洗完成")
    print(f"   - 主要应用: {len(cleaned_data['Main'])}")
    print(f"   - 运行库组: {len(cleaned_data['Runtimes'])}")
    print(f"   - 驱动/杂项: {len(cleaned_data['Drivers'])}")
    
    # 3. 输出
    if not OUTPUT_DIR.exists():
        OUTPUT_DIR.mkdir(parents=True)
        
    md_file = OUTPUT_DIR / "Software_List_Cleaned.md"
    json_file = OUTPUT_DIR / "software_raw.json"
    
    # 保存 Raw JSON 备查
    with open(json_file, "w", encoding="utf-8") as f:
        json.dump(raw_apps, f, ensure_ascii=False, indent=2)
        
    # 生成 Markdown
    generate_markdown(cleaned_data, md_file)
    
    print(f"\n✨ 文档生成完毕！")
    print(f"📄 清单文件: {md_file}")
    print(f"📄 原始数据: {json_file}")

if __name__ == "__main__":
    main()
