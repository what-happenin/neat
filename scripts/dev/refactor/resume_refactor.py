import os
import shutil
import re
import uuid

SERVER_DIR = r"c:\Users\hongj\source\my-projects\neat\server"
SLN_PATH = os.path.join(SERVER_DIR, "Neat.sln")

DIR_MAPPING = {
    "API": "Web",
    "Contracts": "Contracts" # Already renamed directory, need to fix csproj
}

def rename_directories():
    print("--- Renaming Directories ---")
    
    # Special handling for API -> Web
    api_path = os.path.join(SERVER_DIR, "API")
    web_path = os.path.join(SERVER_DIR, "Web")
    
    if os.path.exists(api_path):
        if os.path.exists(web_path):
            print(f"Target {web_path} exists. Moving content from API to Web...")
            for item in os.listdir(api_path):
                s = os.path.join(api_path, item)
                d = os.path.join(web_path, item)
                if os.path.exists(d):
                    print(f"  Skipping {item} (exists)")
                else:
                    try:
                        shutil.move(s, d)
                        print(f"  Moved {item}")
                    except Exception as e:
                        print(f"  Failed to move {item}: {e}")
            try:
                os.rmdir(api_path)
                print("  Removed empty API directory")
            except:
                print("  Could not remove API directory (not empty)")
        else:
            try:
                os.rename(api_path, web_path)
                print("Renamed API -> Web")
            except Exception as e:
                print(f"Failed to rename API -> Web: {e}")
                print("Attempting copy-delete strategy...")
                try:
                    shutil.copytree(api_path, web_path)
                    print("  Copied API to Web")
                    shutil.rmtree(api_path)
                    print("  Removed API")
                except Exception as ex:
                    print(f"  Copy-delete failed: {ex}")

    # Fix Contracts csproj if needed
    contracts_dir = os.path.join(SERVER_DIR, "Contracts")
    old_csproj = os.path.join(contracts_dir, "IServices.csproj")
    new_csproj = os.path.join(contracts_dir, "Contracts.csproj")
    
    if os.path.exists(old_csproj):
        try:
            os.rename(old_csproj, new_csproj)
            print("Renamed IServices.csproj -> Contracts.csproj")
        except Exception as e:
            print(f"Failed to rename csproj: {e}")

def update_sln():
    print("--- Updating SLN ---")
    if not os.path.exists(SLN_PATH):
        print("SLN not found")
        return

    # Define projects and their new logical folders
    # GUIDs for Solution Folders
    sf_foundation_guid = "{2150E333-8FDC-42A3-9474-1A3956D46DE8}" # Reusing existing or new
    sf_application_guid = "{2150E333-8FDC-42A3-9474-1A3956D46DE9}"
    sf_presentation_guid = "{2150E333-8FDC-42A3-9474-1A3956D46DEA}"

    projects = [
        {"name": "Core", "path": r"Core\Core.csproj", "guid": "{952D3BBF-DF4D-4EF4-AD9B-2F7E780A34FC}", "folder": sf_foundation_guid},
        {"name": "Domain", "path": r"Domain\Domain.csproj", "guid": "{79B889FA-4516-4206-A1D8-9E113ABFC5C6}", "folder": sf_foundation_guid},
        {"name": "DataAccess", "path": r"DataAccess\DataAccess.csproj", "guid": "{192F280F-577D-40FA-BBD8-77F217356915}", "folder": sf_foundation_guid},
        
        {"name": "Contracts", "path": r"Contracts\Contracts.csproj", "guid": "{55F8598E-2008-4460-A718-DBC0C00A6046}", "folder": sf_application_guid},
        {"name": "Services", "path": r"Services\Services.csproj", "guid": "{7F10A132-7D98-4AF7-9E59-94298D898C0E}", "folder": sf_application_guid},
        
        {"name": "Web", "path": r"Web\Web.csproj", "guid": "{76772DAC-83B8-435B-B365-D9F32FC0B061}", "folder": sf_presentation_guid},
        {"name": "Background", "path": r"Background\Background.csproj", "guid": "{1E2F5DA3-2D64-4E30-8167-F7500344575D}", "folder": sf_presentation_guid},
    ]

    # Generate SLN content
    lines = []
    lines.append("Microsoft Visual Studio Solution File, Format Version 12.00")
    lines.append("# Visual Studio Version 17")
    lines.append("VisualStudioVersion = 17.8.34330.188")
    lines.append("MinimumVisualStudioVersion = 10.0.40219.1")

    # Add Projects
    for p in projects:
        lines.append(f'Project("{{9A19103F-16F7-4668-BE54-9A1E7A4F7556}}") = "{p["name"]}", "{p["path"]}", "{p["guid"]}"')
        lines.append("EndProject")

    # Add Solution Folders
    lines.append(f'Project("{{2150E333-8FDC-42A3-9474-1A3956D46DE8}}") = "01-Foundation", "01-Foundation", "{sf_foundation_guid}"')
    lines.append("EndProject")
    lines.append(f'Project("{{2150E333-8FDC-42A3-9474-1A3956D46DE8}}") = "02-Application", "02-Application", "{sf_application_guid}"')
    lines.append("EndProject")
    lines.append(f'Project("{{2150E333-8FDC-42A3-9474-1A3956D46DE8}}") = "03-Presentation", "03-Presentation", "{sf_presentation_guid}"')
    lines.append("EndProject")

    lines.append("Global")
    
    # SolutionConfigurationPlatforms
    lines.append("\tGlobalSection(SolutionConfigurationPlatforms) = preSolution")
    lines.append("\t\tDebug|Any CPU = Debug|Any CPU")
    lines.append("\t\tRelease|Any CPU = Release|Any CPU")
    lines.append("\tEndGlobalSection")

    # ProjectConfigurationPlatforms
    lines.append("\tGlobalSection(ProjectConfigurationPlatforms) = postSolution")
    for p in projects:
        lines.append(f'\t\t{p["guid"]}.Debug|Any CPU.ActiveCfg = Debug|Any CPU')
        lines.append(f'\t\t{p["guid"]}.Debug|Any CPU.Build.0 = Debug|Any CPU')
        lines.append(f'\t\t{p["guid"]}.Release|Any CPU.ActiveCfg = Release|Any CPU')
        lines.append(f'\t\t{p["guid"]}.Release|Any CPU.Build.0 = Release|Any CPU')
    lines.append("\tEndGlobalSection")

    # SolutionProperties
    lines.append("\tGlobalSection(SolutionProperties) = preSolution")
    lines.append("\t\tHideSolutionNode = FALSE")
    lines.append("\tEndGlobalSection")

    # NestedProjects
    lines.append("\tGlobalSection(NestedProjects) = preSolution")
    for p in projects:
        lines.append(f'\t\t{p["guid"]} = {p["folder"]}')
    lines.append("\tEndGlobalSection")

    lines.append("\tGlobalSection(ExtensibilityGlobals) = postSolution")
    lines.append("\t\tSolutionGuid = {391259C5-7B71-4A21-996D-F2DB3866428E}")
    lines.append("\tEndGlobalSection")
    
    lines.append("EndGlobal")

    with open(SLN_PATH, "w", encoding="utf-8") as f:
        f.write("\n".join(lines))
    print("SLN Updated")

if __name__ == "__main__":
    rename_directories()
    update_sln()
