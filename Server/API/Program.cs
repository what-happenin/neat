using Autofac;
using Autofac.Extensions.DependencyInjection;
using API.Filters;
using Common.Helpers;
using Common.Emums;
using DBFactory.Database;
using Model.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http.Features;
using NLog.Web;
using System.Reflection;
using System.Text;
using Model.ViewModels;
using API.Handler;
using Microsoft.AspNetCore.Authorization;
using NLog;
using Microsoft.OpenApi;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Hangfire;
using Hangfire.SqlServer;
using Services.BackgroundJobs.Scheduling;
using API.Middlewares;
using Common.Infrastructure.BackgroundJobs;
using Common.Infrastructure.Parsing;
using Common.Infrastructure.IO;
using Common.Infrastructure.Storage;
using Common.Infrastructure.Urls;
using Common.Infrastructure.IO.Abstractions;
using Common.Infrastructure.IO.Services;
using Common.Infrastructure.IO.Factories;
using API.Extensions;

var builder = WebApplication.CreateBuilder(args);

//上传文件配置
builder.WebHost.ConfigureKestrel(options =>
{
    //HTTP 请求行的最大允许大小。 默认为 8kb
    options.Limits.MaxRequestLineSize = int.MaxValue;
    //请求缓冲区的最大大小。 默认为 1M
    options.Limits.MaxRequestBufferSize = int.MaxValue;
    //任何请求正文的最大允许大小（以字节为单位）,默认 30,000,000 字节，大约为 28.6MB
    options.Limits.MaxRequestBodySize = int.MaxValue;//限制请求长度

});
//设置接收文件长度的最大值。
builder.Services.Configure<FormOptions>(opt =>
{
    opt.ValueLengthLimit = int.MaxValue;
    opt.MultipartBodyLengthLimit = int.MaxValue;
    opt.MultipartHeadersLengthLimit = int.MaxValue;
});
builder.Services.Configure<IISServerOptions>(opt =>
{
    opt.MaxRequestBodySize = int.MaxValue;
});

//注入NLog记录日志
builder.Logging.AddNLog("nlog.config");

// 获取NLog Logger用于程序启动日志
var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();

// 单活文件存储配置读取（用于 Autofac 注册时选择 Local 或 AliyunOss）
var fileServerProvider = (builder.Configuration["FileServer"] ?? "localhost").Trim().ToLowerInvariant();
var ossEndpoint = builder.Configuration["Oss:Endpoint"];
var ossBucket = builder.Configuration["Oss:Bucket"];
var ossAccessKeyId = builder.Configuration["Oss:AccessKeyId"];
var ossAccessKeySecret = builder.Configuration["Oss:AccessKeySecret"];
var ossPublicDomain = builder.Configuration["Oss:PublicDomain"];

//Autofac注入
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(builder =>
{
    //自动注册服务及允许AOP拦截
    Assembly service = Assembly.Load("Services");
    Assembly iservice = Assembly.Load("IServices");
    //类名以service结尾，且类型不能是抽象的
    builder.RegisterAssemblyTypes(service, iservice)
        .Where(t => (t.FullName != null && t.FullName.EndsWith("Service")) && !t.IsAbstract)
        .AsImplementedInterfaces()
        .InstancePerDependency(); //生命周期

    // 显式注册未以 "Service" 结尾但需要用到的服务 //TODO： 后续DataPermissionGuard改成以Service结尾的类
    builder.RegisterType<Services.DataPermissionGuard>()
           .As<IServices.IDataPermissionGuard>()
           .InstancePerLifetimeScope();

    // 基础设施注册：文件存储、百炼客户端、Excel导出（MVP）
    switch (fileServerProvider)
    {
        case "aliyun-oss":
            if (string.IsNullOrWhiteSpace(ossEndpoint) ||
                string.IsNullOrWhiteSpace(ossBucket) ||
                string.IsNullOrWhiteSpace(ossAccessKeyId) ||
                string.IsNullOrWhiteSpace(ossAccessKeySecret))
            {
                logger.Warn("OSS参数不完整，回退到本地存储: Endpoint={Endpoint}, Bucket={Bucket}", ossEndpoint, ossBucket);
                builder.RegisterType<LocalFileStorage>()
                       .As<IFileStorage>()
                       .SingleInstance();
            }
            else
            {
                builder.Register<IFileStorage>(ctx =>
                    new AliyunOssFileStorage(
                        ossEndpoint!, ossBucket!, ossAccessKeyId!, ossAccessKeySecret!, ossPublicDomain))
                       .SingleInstance();
            }
            break;
        case "localhost":
        default:
            builder.RegisterType<LocalFileStorage>()
                   .As<IFileStorage>()
                   .SingleInstance();
            break;
    }
    // URL 解析提供者（用于将相对路径生成可访问URL）
    builder.RegisterType<FileUrlProvider>()
           .As<IFileUrlProvider>()
           .SingleInstance();

    // 百炼客户端由 MS.DI 的 AddHttpClient 注册，并已通过桥接集成到 Autofac；无需在此重复映射

    // 注册导出器工厂
    builder.RegisterType<DataExporterFactory>().InstancePerLifetimeScope();

    // 注册具体的导出器实现
    builder.RegisterType<ExcelExportService>().AsSelf().As<IDataExporter>().InstancePerLifetimeScope();
    builder.RegisterType<CsvExportService>().AsSelf().As<IDataExporter>().InstancePerLifetimeScope();
    builder.RegisterType<WordExportService>().AsSelf().As<IDataExporter>().InstancePerLifetimeScope();
    builder.RegisterType<PdfExportService>().AsSelf().As<IDataExporter>().InstancePerLifetimeScope();

    // 注册导入器工厂
    builder.RegisterType<DataImporterFactory>().InstancePerLifetimeScope();

    // 注册具体的导入器实现
    builder.RegisterType<ExcelImportService>().AsSelf().As<IDataImporter>().InstancePerLifetimeScope();
    builder.RegisterType<CsvImportService>().AsSelf().As<IDataImporter>().InstancePerLifetimeScope();

    // 注册 Docx 解析器
    builder.RegisterType<DocxParser>()
           .As<IDocxParser>()
           .InstancePerLifetimeScope();
});

//配置缓存服务器
builder.Services.Configure<CacheSettingsDto>(builder.Configuration.GetSection("CacheSettings"));
var cacheSetting = builder.Configuration.GetSection("CacheSettings").Get<CacheSettingsDto>();
if (cacheSetting != null && cacheSetting.Enabled)
{
    switch (cacheSetting.Provider)
    {
        case "InMemory":
            builder.Services.AddDistributedMemoryCache();
            break;
    }
}

//其它帮助类注入
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpClient();

// 绑定百炼配置（appsettings.json => IOptions<BailianOptions>）
builder.Services.Configure<Common.Infrastructure.AI.Bailian.BailianOptions>(
    builder.Configuration.GetSection("Bailian"));

// 注册百炼客户端（Typed HttpClient 模式）
builder.Services.AddHttpClient<Common.Infrastructure.AI.Bailian.BailianClient>()
    .ConfigureHttpClient((sp, client) =>
    {
        // HttpClient 超时配置在 BailianClient 构造函数中设置
        client.Timeout = TimeSpan.FromHours(1);
    });
// 注册接口映射（让 MS.DI 和 Autofac 都能通过接口解析）
builder.Services.AddScoped<Common.Infrastructure.AI.Bailian.IBailianClient>(sp =>
    sp.GetRequiredService<Common.Infrastructure.AI.Bailian.BailianClient>());

// 注入 HttpContextAccessor 以便在 DbContextFactory 中读取请求上下文
builder.Services.AddHttpContextAccessor();

// 绑定数据库配置到强类型对象（自动支持环境切换）
builder.Services.Configure<DbContextOption>(builder.Configuration.GetSection("ConnectionStrings"));

// FileHelper 静态初始化（Common 层不依赖 ASP.NET Core）
FileHelper.Initialize(builder.Environment.ContentRootPath);
builder.Services.AddSingleton(new FileHelper(builder.Environment.ContentRootPath));

builder.Services.AddTransient<IDbContextFactory, DbContextFactory>();//注册数据库连接服务

// 注册 Ambient 数据权限上下文访问器（后台作业/控制台等无 HttpContext 时生效）
builder.Services.AddSingleton<Common.Security.IDataScopeContextAccessor, Common.Security.DataScopeContextAccessor>();

//IdentityUser配置
builder.Services.Configure<IdentityOptions>(options =>
{
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+中文"; //允许中文注册
    options.Password.RequiredLength = 6;//密码最小长度
    options.Password.RequireNonAlphanumeric = false;//密码必须包含字母关闭
    options.Password.RequireUppercase = false;//密码必须包含大写关闭
    options.Password.RequireLowercase = false;//密码必须包含小写关闭
});
builder.Services.AddDbContext<AppDbContext>(); //IdentityUser数据上下文
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders(); //使用IdentityUser模型

//注入资源授权处理Handler，实现IAuthorizationRequirement接口的类
builder.Services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();
// 禁止迁移创建外键：以工程法覆盖默认 SqlServer Migrations SQL 生成器
builder.Services.Replace(ServiceDescriptor.Singleton<IMigrationsSqlGenerator, DBFactory.Database.MigrationsSqlGenerator>());

//注入Swagger服务
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v8", new OpenApiInfo { Version = "v8.0", Title = $"默认模块" });
    options.SwaggerDoc("admin", new OpenApiInfo { Version = "v1.0", Title = $"后台管理模块" });
    options.SwaggerDoc("learning", new OpenApiInfo { Version = "v1.0", Title = $"学习模块" });
    options.SwaggerDoc("testing", new OpenApiInfo { Version = "v1.0", Title = $"测评模块" });
    //获取应用程序所在目录(绝对,不受工作目录影响，建议采用此方法获取路径)
    string basePath = Path.GetDirectoryName(typeof(Program).Assembly.Location) ?? String.Empty;
    //项目属性生成配置的xml文件名
    var xmlFileName = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    // 加载API层的注释文件
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileName));

    // 加载Model层的注释文件，用于显示DTO的注释
    var modelXmlPath = Path.Combine(AppContext.BaseDirectory, "Model.xml");
    if (File.Exists(modelXmlPath))
    {
        options.IncludeXmlComments(modelXmlPath);
    }

    // 添加 JWT Bearer 认证
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "请输入Token,格式为: Bearer {Token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] { }
        }
    });

    // API分组筛选
    options.DocInclusionPredicate((docName, apiDesc) =>
    {
        // 如果是默认模块(v8)，则包含所有未明确分组的接口
        if (docName == "v8")
        {
            return !apiDesc.ActionDescriptor.EndpointMetadata.Any(m => m is ApiExplorerSettingsAttribute attr && !string.IsNullOrEmpty(attr.GroupName));
        }

        // 其他模块，只包含明确指定了分组名称的接口
        return apiDesc.ActionDescriptor.EndpointMetadata.Any(m => m is ApiExplorerSettingsAttribute attr && attr.GroupName == docName);
    });


});

//控制器响应配置
builder.Services.AddControllers(setupAction =>
{
    //默认响应JSON格式
    setupAction.ReturnHttpNotAcceptable = true;
})
    .AddNewtonsoftJson(opt =>
    {
        opt.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
        opt.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
    })
    .AddXmlDataContractSerializerFormatters()//开启XML输入输出支持
    .ConfigureApiBehaviorOptions(setupAction =>
    {
        //数据验证失败响应
        setupAction.InvalidModelStateResponseFactory = context =>
        {
            var problemDetails = new ValidationProblemDetails(context.ModelState)
            {
                Status = StatusCodes.Status422UnprocessableEntity,
            };
            //取第一条错误信息返回
            var resultMessage = new ResponseMessage(ErrorCode.ParamError, problemDetails.Errors.Values, context.HttpContext);
            //返回422状态码
            return new UnprocessableEntityObjectResult(resultMessage)
            {
                ContentTypes = { "application/json" }
            };

        };
    });

//JWT认证服务配置
builder.Services.AddAuthentication(config =>
{
    config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    config.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters()
        {
            ValidateLifetime = true,//是否验证失效时间
            ClockSkew = TimeSpan.FromSeconds(30),

            ValidateAudience = true,//是否验证Audience
                                    //动态验证的方式，刷新token，旧token强制失效
            AudienceValidator = (m, n, z) =>
            {
                return m != null && string.Equals(m.FirstOrDefault(), builder.Configuration["Authentication:Audience"]);
            },
            ValidateIssuer = true,//是否验证Issuer
            ValidIssuer = builder.Configuration["Authentication:Issuer"],

            ValidateIssuerSigningKey = true,//是否验证SecurityKey
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Authentication:SecretKey"] ?? string.Empty))
        };
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) &&
                    (path.StartsWithSegments("/api/realtime/connect")))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            },
            OnAuthenticationFailed = context =>
            {
                //Token expired
                if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                {
                    context.Response.Headers.Append("token-expired", "true");
                }
                return Task.CompletedTask;
            }
        };
    });

//禁止跳转到登录页，直接返回401
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
});

//扫描Profile文件
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
//全局异常配置
builder.Services.AddMvc(setupAction => {
    //全局异常过滤
    setupAction.Filters.Add(typeof(GlobalExceptionFilter));
    //全局请求过滤
    setupAction.Filters.Add(typeof(GlobalRequestFilter));
});
//配置跨域处理，允许配置文件AllowedHosts节点的值
builder.Services.AddCors(options =>
{
    options.AddPolicy("cors", options =>
        options.WithOrigins(builder.Configuration["AllowedHosts"] ?? string.Empty)
        .AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()
        .WithExposedHeaders("content-disposition", "token-expired", "x-pagination"));
});


// Hangfire 定时任务注册：使用与业务相同的 DefaultConnection（无需单独数据库）
builder.Services.AddHangfire(cfg =>
{
    cfg.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
       .UseSimpleAssemblyNameTypeSerializer()
       .UseRecommendedSerializerSettings()
       .UseSqlServerStorage(builder.Configuration.GetConnectionString("WriteConnection"), new SqlServerStorageOptions
       {
           QueuePollInterval = TimeSpan.FromSeconds(15),
           SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
           CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
           UseRecommendedIsolationLevel = true,
           //UsePageLocksOnDequeue = true,
           DisableGlobalLocks = true
       });
});
// 启动 Hangfire Server（可按需配置队列与并发工作线程数）
builder.Services.AddHangfireServer(options =>
{
    options.WorkerCount = Environment.ProcessorCount;
    options.Queues = new[] { "default" };
});

// 注册实时服务（SSE）
builder.Services.AddRealtimeServices();

// 注册短信服务
builder.Services.AddSmsServices();
// 注册邮件服务
builder.Services.AddEmailService();
// 注册安全服务
builder.Services.AddSecurityServices();

var app = builder.Build();

// 注册 Hangfire 全局过滤器：后台作业统一注入数据权限作用域（Bypass 行级过滤）
GlobalJobFilters.Filters.Add(new API.Filters.BackgroundDataScopeFilter(app.Services));

// 记录程序启动日志
try
{
    logger.Info("========== 应用程序启动 ==========");
    logger.Info("环境: {Environment}", app.Environment.EnvironmentName);
    logger.Info("应用程序名称: {ApplicationName}", app.Environment.ApplicationName);
    logger.Info("内容根路径: {ContentRootPath}", app.Environment.ContentRootPath);
    logger.Info("启动时间: {StartTime}", DateTime.Now);

    // 记录配置信息
    var cacheSettings = app.Configuration.GetSection("CacheSettings").Get<CacheSettingsDto>();
    if (cacheSettings != null)
    {
        logger.Info("缓存配置 - 启用: {Enabled}, 提供者: {Provider}", cacheSettings.Enabled, cacheSettings.Provider);
    }

    logger.Info("JWT配置 - 发行者: {Issuer}, 受众: {Audience}",
        app.Configuration["Authentication:Issuer"],
        app.Configuration["Authentication:Audience"]);

    logger.Info("允许的主机: {AllowedHosts}", app.Configuration["AllowedHosts"]);
}
catch (Exception ex)
{
    logger.Error(ex, "记录启动日志时发生错误");
}

if (app.Environment.IsDevelopment())
{
    //使用Swagger中间件
    app.UseSwagger();
    app.UseSwaggerUI(c => {
        c.SwaggerEndpoint($"/swagger/v8/swagger.json", $"默认模块");
        c.SwaggerEndpoint($"/swagger/admin/swagger.json", $"后台管理模块");
        c.SwaggerEndpoint($"/swagger/learning/swagger.json", $"学习模块");
        c.SwaggerEndpoint($"/swagger/testing/swagger.json", $"测评模块");
        //访问路径为 根域名/swagger/index.html
        c.RoutePrefix = "swagger";
        //设置默认收起所有接口文档
        c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
        //设置默认不展开Model
        c.DefaultModelsExpandDepth(-1);

    });
}
//使用静态文件
app.UseStaticFiles();
//使用路由
app.UseRouting();
//使用跨域
app.UseCors("cors");
//启用认证
app.UseAuthentication();

// 注入数据权限上下文（需在认证之后、授权之前）
app.UseDataScopeMiddleware();

// 启用实时通知中间件（处理SSE连接）
app.UseRealtime();

//授权服务
app.UseAuthorization();

// 挂载 Hangfire Dashboard（JWT 鉴权 + 仅 SuperAdmin 放行），路径：/admin/hangfire
app.UseHangfireDashboard("/admin/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireDashboardAuthorizationFilter(app.Configuration, app.Environment) }
});

// 应用启动时注册周期性任务
using (var scope = app.Services.CreateScope())
{
    var recurring = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
    HangfireJobRegistrar.RegisterRecurringJobs(recurring);
}

//映射路由
app.MapControllers();

// 记录程序启动完成日志
logger.Info("========== 应用程序启动完成，开始监听请求 ==========");

try
{
    app.Run();
}
catch (Exception ex)
{
    logger.Fatal(ex, "应用程序启动失败或运行时发生致命错误");
    throw;
}
finally
{
    logger.Info("========== 应用程序关闭 ==========");
    NLog.LogManager.Shutdown();
}
