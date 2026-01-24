import os
import subprocess

print("Script started...")

ROOT_DIR = r"c:\Users\hongj\source\my-projects\neat"
print(f"ROOT_DIR: {ROOT_DIR}, Exists: {os.path.exists(ROOT_DIR)}")

SLN_PATH = os.path.join(ROOT_DIR, "server", "Neat.sln")
print(f"SLN_PATH: {SLN_PATH}, Exists: {os.path.exists(SLN_PATH)}")

def rename_api_to_web():
    old_path = os.path.join(ROOT_DIR, "server", "API")
    new_path = os.path.join(ROOT_DIR, "server", "Web")
    if os.path.exists(old_path) and not os.path.exists(new_path):
        print("Renaming API to Web...")
        try:
            os.rename(old_path, new_path)
        except Exception as e:
            print(f"Failed to rename API to Web: {e}")
    elif os.path.exists(new_path):
        print("Web directory already exists.")

def fix_sln_file():
    if not os.path.exists(SLN_PATH):
        print("SLN file not found!")
        return

    print("Fixing SLN file...")
    with open(SLN_PATH, 'r', encoding='utf-8') as f:
        content = f.read()

    # Simple string replacements for paths and names
    # Common -> Core
    content = content.replace(r'"Common\Core.csproj"', r'"Core\Core.csproj"')
    content = content.replace(' = "Common",', ' = "Core",')
    
    # Model -> Domain
    content = content.replace(r'"Model\Domain.csproj"', r'"Domain\Domain.csproj"')
    content = content.replace(' = "Model",', ' = "Domain",')
    
    # DBFactory -> DataAccess
    content = content.replace(r'"DBFactory\DataAccess.csproj"', r'"DataAccess\DataAccess.csproj"')
    content = content.replace(' = "DBFactory",', ' = "DataAccess",')
    
    # IService/IServices -> Contracts
    content = content.replace(r'"IService\Contracts.csproj"', r'"Contracts\Contracts.csproj"')
    content = content.replace(r'"IServices\Contracts.csproj"', r'"Contracts\Contracts.csproj"')
    # Check for old csproj name if it wasn't replaced in SLN yet (though previous script tried)
    content = content.replace(r'"IService\IService.csproj"', r'"Contracts\Contracts.csproj"')
    content = content.replace(r'"IServices\IServices.csproj"', r'"Contracts\Contracts.csproj"')
    
    content = content.replace(' = "IService",', ' = "Contracts",')
    content = content.replace(' = "IServices",', ' = "Contracts",')
    
    # Service -> Services
    content = content.replace(r'"Service\Services.csproj"', r'"Services\Services.csproj"')
    content = content.replace(r'"Service\Service.csproj"', r'"Services\Services.csproj"')
    content = content.replace(' = "Service",', ' = "Services",')
    
    # API -> Web
    content = content.replace(r'"API\Web.csproj"', r'"Web\Web.csproj"')
    content = content.replace(r'"API\API.csproj"', r'"Web\Web.csproj"')
    content = content.replace(' = "API",', ' = "Web",')

    with open(SLN_PATH, 'w', encoding='utf-8') as f:
        f.write(content)
    print("SLN file updated.")

def create_background_project():
    bg_dir = os.path.join(ROOT_DIR, "server", "Background")
    if not os.path.exists(bg_dir):
        print("Creating Background project...")
        os.makedirs(bg_dir)
        # Create .csproj
        csproj_content = """<Project Sdk="Microsoft.NET.Sdk.Worker">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.Extensions.Hosting" Version="8.0.0" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\\Contracts\\Contracts.csproj" />
    <ProjectReference Include="..\\Services\\Services.csproj" />
  </ItemGroup>
</Project>
"""
        with open(os.path.join(bg_dir, "Background.csproj"), 'w', encoding='utf-8') as f:
            f.write(csproj_content)
        
        # Create Program.cs
        program_cs = """using Background;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
"""
        with open(os.path.join(bg_dir, "Program.cs"), 'w', encoding='utf-8') as f:
            f.write(program_cs)

        # Create Worker.cs
        worker_cs = """namespace Background;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
            }
            await Task.Delay(1000, stoppingToken);
        }
    }
}
"""
        with open(os.path.join(bg_dir, "Worker.cs"), 'w', encoding='utf-8') as f:
            f.write(worker_cs)
            
        print("Background project created.")
        
        # Add to SLN
        try:
            subprocess.run(f'dotnet sln "{SLN_PATH}" add "{os.path.join(bg_dir, "Background.csproj")}"', shell=True, check=True)
            print("Background project added to SLN.")
        except subprocess.CalledProcessError as e:
            print(f"Failed to add Background project to SLN: {e}")

if __name__ == "__main__":
    rename_api_to_web()
    fix_sln_file()
    create_background_project()
