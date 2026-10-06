using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Web.Hosting.OpenApi
{
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwaggerModule(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(static options =>
            {
                // 1007 控制器分域调整：Swagger 分组按访问面组织，与 Area 分组一致
                // auth 为前后台共用认证入口（登录/令牌/三方授权），独立分组供两端联调
                options.SwaggerDoc("auth", new OpenApiInfo { Version = "v1.0", Title = "通用认证（前后台共用）" });
                options.SwaggerDoc("client", new OpenApiInfo { Version = "v1.0", Title = "客户端" });
                options.SwaggerDoc("openapi", new OpenApiInfo { Version = "v1.0", Title = "开放平台" });
                options.SwaggerDoc("callback", new OpenApiInfo { Version = "v1.0", Title = "第三方回调" });

                // 系统模块聚合文档：供 openapi-generator 重新生成 generated/system 使用（聚合全部 admin 组接口）
                options.SwaggerDoc("system", new OpenApiInfo { Version = "v1.0", Title = "系统模块（生成 API）" });

                // 后台管理端按模块目录细分为 4 个子组（控制器仍统一标注 GroupName = "admin"，
                // 由 DocInclusionPredicate 依据路由中的模块段分流，避免逐个控制器改标注）
                options.SwaggerDoc("admin-system", new OpenApiInfo { Version = "v1.0", Title = "后台管理 - 系统管理" });
                options.SwaggerDoc("admin-identity", new OpenApiInfo { Version = "v1.0", Title = "后台管理 - 账号管理" });
                options.SwaggerDoc("admin-notification", new OpenApiInfo { Version = "v1.0", Title = "后台管理 - 消息通知" });
                options.SwaggerDoc("admin-oauth", new OpenApiInfo { Version = "v1.0", Title = "后台管理 - OAuth 授权" });

                //获取应用程序所在目录(绝对,不受工作目录影响，建议采用此方法获取路径)
                string basePath = Path.GetDirectoryName(typeof(Program).Assembly.Location) ?? string.Empty;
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
                        Array.Empty<string>()
                    }
                });

                // API分组筛选
                options.DocInclusionPredicate(static (docName, apiDesc) =>
                {
                    // 获取 GroupName
                    var groupName = apiDesc.ActionDescriptor.EndpointMetadata
                        .OfType<ApiExplorerSettingsAttribute>()
                        .FirstOrDefault()?.GroupName;

                    // 1. admin 大组按路由中的模块段细分为 admin-{module} 子组；同时聚合到 system 供生成式 API 使用
                    if (string.Equals(groupName, "admin", StringComparison.OrdinalIgnoreCase))
                    {
                        if (docName.Equals("system", StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }
                        return docName.Equals($"admin-{ResolveAdminModule(apiDesc.RelativePath)}", StringComparison.OrdinalIgnoreCase);
                    }

                    // 2. 其他显式分组（client / openapi / callback）直接匹配
                    if (!string.IsNullOrEmpty(groupName))
                    {
                        return groupName.Equals(docName, StringComparison.OrdinalIgnoreCase);
                    }

                    // 3. 未标注分组的 Legacy 控制器默认归入系统管理
                    return docName.Equals("admin-system", StringComparison.OrdinalIgnoreCase);
                });

                // 自定义排序：按 Controller 名称 + 路由模板 排序
                // 这样可以将同一控制器的接口聚合在一起，且新旧接口（路由相似）也会靠在一起
                options.OrderActionsBy(static apiDesc =>
                    $"{apiDesc.ActionDescriptor.RouteValues["controller"]}_{apiDesc.RelativePath}");
            });

            return services;
        }

        /// <summary>
        /// 从接口相对路径解析后台管理端的模块段，用于把 admin 大组分流到 admin-{module} 子组。
        /// 常规路由形如 api/admin/{module}/{resource}；少数绝对路由（如 account/manager/register）
        /// 无 api/admin 前缀，按路径中出现的模块名归类；都无法识别时归入 system。
        /// 身份域控制器路由为 api/admin/identity/...，直接匹配 admin-identity（账号管理）分组。
        /// </summary>
        private static string ResolveAdminModule(string? relativePath)
        {
            var path = relativePath ?? string.Empty;
            var match = Regex.Match(path, @"^api/admin/([a-z0-9-]+)/", RegexOptions.IgnoreCase);
            if (match.Success)
            {
                return match.Groups[1].Value.ToLowerInvariant();
            }

            foreach (var module in (ReadOnlySpan<string>)["identity", "notification", "oauth", "system"])
            {
                if (path.Contains($"/{module}/", StringComparison.OrdinalIgnoreCase))
                {
                    return module;
                }
            }

            return "system";
        }

        public static IApplicationBuilder UseSwaggerModule(this IApplicationBuilder app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(static c =>
            {
                c.SwaggerEndpoint($"/swagger/admin-system/swagger.json", "后台管理 - 系统管理");
                c.SwaggerEndpoint($"/swagger/admin-identity/swagger.json", "后台管理 - 账号管理");
                c.SwaggerEndpoint($"/swagger/admin-notification/swagger.json", "后台管理 - 消息通知");
                c.SwaggerEndpoint($"/swagger/admin-oauth/swagger.json", "后台管理 - OAuth 授权");
                c.SwaggerEndpoint($"/swagger/auth/swagger.json", "通用认证（前后台共用）");
                c.SwaggerEndpoint($"/swagger/client/swagger.json", "客户端");
                c.SwaggerEndpoint($"/swagger/openapi/swagger.json", "开放平台");
                c.SwaggerEndpoint($"/swagger/callback/swagger.json", "第三方回调");

                //访问路径为 根域名/swagger/index.html
                c.RoutePrefix = "swagger";
                //设置默认收起所有接口文档
                c.DocExpansion(DocExpansion.None);
                //设置默认不展开Model
                c.DefaultModelsExpandDepth(-1);
            });
            return app;
        }
    }
}
