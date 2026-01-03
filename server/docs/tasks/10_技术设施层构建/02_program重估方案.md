# Program.cs 重估与重构方案（.NET 8）

## 目标
- 降低 Program.cs 复杂度，模块化依赖注册与中间件配置
- 保持现有功能不变，逐步迁移，避免一次性大改
- 形成稳定的扩展点：Extensions、Middlewares、Infrastructure 三层清晰协作

## 总体策略
- “配置-注册-管道”三段式拆分
  - 配置绑定：选项与第三方服务的配置读取，集中在模块扩展方法中处理
  - 依赖注册：所有 `builder.Services.AddXxx()` 通过 `API/Extensions` 暴露
  - 中间件管道：所有 `app.UseXxx()` 仅保留顺序与路径，内部逻辑下沉到 `API/Middlewares`
- 规则：Program.cs 只做编排，不做实现

## 拆分建议
- Extensions（依赖注册）
  - 已有：`EmailServiceExtensions`、`SmsServiceExtensions`、`SecurityServiceExtensions`、`RealtimeExtensions`
  - 建议新增：
    - `StorageExtensions`：本地/OSS 选择注册，封装当前文件存储判断逻辑
    - `HangfireExtensions`：定时任务的 AddHangfire + AddHangfireServer + Job 注册
    - `CacheExtensions`：根据 `CacheSettings` 自动选择分布式或内存适配（与 `IServices.ICacheService` 桥接）
    - `WeChatPayExtensions`：支付相关辅助服务注册（如 `WeChatCertificate` 通过 DI）
- Middlewares（管道中间件）
  - 已有：`DataScopeMiddleware`、`RealtimeMiddleware`
  - 建议：
    - 将认证后但授权前的“数据权限注入”逻辑继续保留在中间件
    - 如需自定义鉴权或审计，可新增轻量中间件，避免在 Program.cs 写细节
- Infrastructure（基础设施）
  - 已有：`Security`、`Storage`、`IO`、`Urls`、`Id`
  - 建议：
    - `Cache`：提供 `InMemoryCacheService` 与分布式缓存实现，统一接口
    - `Id`：`Snowflake` 静态封装，生成全局唯一 ID
    - `Security`：所有加解密与签名只通过接口服务调用，禁止直接使用 Helper

## Program.cs 结构（推荐模板）
```csharp
var builder = WebApplication.CreateBuilder(args);

// 1) 基础配置
builder.Logging.AddNLog("nlog.config");
builder.Services.AddHttpContextAccessor();
builder.Services.Configure<DbContextOption>(builder.Configuration.GetSection("ConnectionStrings"));
builder.Services.Configure<CacheSettingsDto>(builder.Configuration.GetSection("CacheSettings"));

// 2) DI 模块注册（全部下沉到扩展方法）
builder.Services.AddSwaggerModule();          // 封装 Swagger + 安全定义
builder.Services.AddIdentityModule();         // Identity + Cookie 行为
builder.Services.AddControllersModule();      // Controllers + JSON + XML + ApiBehavior
builder.Services.AddCorsModule(builder.Configuration["AllowedHosts"]);
builder.Services.AddStorageModule(builder.Configuration); // 本地/OSS
builder.Services.AddRealtimeServices();
builder.Services.AddSmsServices();
builder.Services.AddEmailService();
builder.Services.AddSecurityServices();
builder.Services.AddCacheModule(builder.Configuration);   // 分布式/内存适配
builder.Services.AddHangfireModule(builder.Configuration); // Hangfire 统一注册

// 3) 应用构建
var app = builder.Build();

// 4) 中间件管道（保持顺序）
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(...);
}
app.UseStaticFiles();
app.UseRouting();
app.UseCors("cors");
app.UseAuthentication();
app.UseDataScopeMiddleware(); // 认证后，授权前
app.UseRealtime();
app.UseAuthorization();
app.UseHangfireDashboard("/admin/hangfire", ...);

// 5) 启动时作业注册
using (var scope = app.Services.CreateScope())
{
    var recurring = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
    HangfireJobRegistrar.RegisterRecurringJobs(recurring);
}

// 6) 终端映射与启动
app.MapControllers();
app.Run();
```

## 渐进式迁移步骤
- 第一步：将现有 Program.cs 中“分块逻辑”提取到 `API/Extensions`（不修改行为）
- 第二步：中间件内部逻辑集中到 `API/Middlewares`（保留管道顺序）
- 第三步：将支付证书/加解密/签名等 Helper 引用替换为基础设施服务，已基本完成
- 第四步：缓存统一入口替换为 `ICacheService`（保留 `MemoryHelper`，标注 Obsolete）
- 第五步：按需拆分日志配置、选项绑定，避免 Program.cs 出现重复代码

## 目录对齐
- `Server/API/Middlewares`：仅放中间件实现（无注册）
- `Server/API/Extensions`：仅放扩展方法（注册与配置）
- `Server/Common/Infrastructure`：仅放基础设施与跨模块服务（可被扩展方法引用）

## 规范与约束
- Program.cs 不直接 new 实例（统一通过 DI）
- 所有模块注册通过扩展方法保证最小可读性
- 使用注释标注扩展方法职责与顺序依赖，便于 5-10 人团队协作

