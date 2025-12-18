# Code-First 数据迁移步骤

本文档用于指导开发人员如何使用 Entity Framework Core 的 Code-First 迁移功能来更新数据库结构。

## 1. 准备工作

在执行迁移之前，请确保：

- 您的开发环境中已安装 .NET SDK。
- 您的数据库连接字符串（位于 `appsettings.json`）已正确配置。
- 已经将 `Server` 项目设置为启动项目。

## 2. 安装 EF Core 工具

如果您是第一次在此项目上执行迁移，需要先安装 EF Core 的命令行工具。打开终端或 PowerShell，执行以下命令：

```bash
dotnet tool install --global dotnet-ef
```

## 3. 创建迁移

当您修改了 `Model` 目录下的实体（例如添加、删除或修改了属性），或者在 `AppDbContext.cs` 中添加了新的 `DbSet` 时，需要创建一个新的迁移来记录这些更改。

1. **打开终端**：在 Visual Studio 中，可以通过 `视图 -> 终端` 打开。
2. **导航到项目目录**：确保您的终端当前目录是 `Server` 项目的根目录。

    ```bash
    cd Server
    ```

3. **执行迁移命令**：运行以下命令来创建一个新的迁移。请将 `YourMigrationName` 替换为一个有意义的名称，例如 `AddCourseAndCategory`。

    ```bash
    dotnet ef migrations add AddDataScopeFields20251218 --project Server/DBFactory/DBFactory.csproj --startup-project Server/API/API.csproj

    dotnet ef database drop --force --project Server/DBFactory/DBFactory.csproj --startup-project Server/API/API.csproj

    dotnet ef database update --project Server/DBFactory/DBFactory.csproj --startup-project Server/API/API.csproj

    dotnet ef migrations remove --project Server/DBFactory/DBFactory.csproj --startup-project Server/API/API.csproj

    dotnet ef database drop --force --project Server/DBFactory/DBFactory.csproj --startup-project Server/API/API.csproj
    ```

    - `YourMigrationName`：迁移的名称，应清晰描述本次变更的内容。
    - `-o ../DBFactory/Migrations`：指定迁移文件的输出目录。

## 4. 应用迁移到数据库

创建迁移文件后，您需要将这些更改应用到数据库中。

执行以下命令：

```bash
dotnet ef database update
```

命令执行成功后，EF Core 会根据最新的迁移文件更新您的数据库表结构。

## 5. 常见问题与解决方案

- **命令找不到**：请确保已正确安装 `dotnet-ef` 工具，并检查您的系统环境变量。
- **迁移失败**：仔细阅读终端中的错误信息。常见原因包括数据库连接问题、SQL 语法错误或模型配置冲突。
- **撤销迁移**：如果发现迁移有问题，可以使用以下命令撤销最新的迁移：

    ```bash
    dotnet ef database update <PreviousMigrationName>
    ```

    或者，要完全移除最新的迁移文件：

    ```bash
    dotnet ef migrations remove -o ../DBFactory/Migrations
    ```

---

遵循以上步骤，您就可以顺利地管理和更新数据库结构了。
