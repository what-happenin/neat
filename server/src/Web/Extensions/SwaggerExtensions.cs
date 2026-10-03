using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Reflection;

namespace Web.Extensions
{
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwaggerModule(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(static options =>
            {
                // 1007 控制器分域调整：Swagger 分组按访问面组织，与 Area 分组一致
                options.SwaggerDoc("admin", new OpenApiInfo { Version = "v1.0", Title = "后台管理端" });
                options.SwaggerDoc("client", new OpenApiInfo { Version = "v1.0", Title = "客户端" });
                options.SwaggerDoc("openapi", new OpenApiInfo { Version = "v1.0", Title = "开放平台" });
                options.SwaggerDoc("callback", new OpenApiInfo { Version = "v1.0", Title = "第三方回调" });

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

                    // 1. 如果有明确分组，直接匹配
                    if (!string.IsNullOrEmpty(groupName))
                    {
                        return groupName.Equals(docName, StringComparison.OrdinalIgnoreCase);
                    }

                    // 2. 如果没有分组 (Legacy Code)，默认归入 'admin'
                    if (docName == "admin")
                    {
                        return true;
                    }

                    return false;
                });

                // 自定义排序：按 Controller 名称 + 路由模板 排序
                // 这样可以将同一控制器的接口聚合在一起，且新旧接口（路由相似）也会靠在一起
                options.OrderActionsBy(static apiDesc =>
                    $"{apiDesc.ActionDescriptor.RouteValues["controller"]}_{apiDesc.RelativePath}");
            });

            return services;
        }

        public static IApplicationBuilder UseSwaggerModule(this IApplicationBuilder app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(static c =>
            {
                c.SwaggerEndpoint($"/swagger/admin/swagger.json", "后台管理端");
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
