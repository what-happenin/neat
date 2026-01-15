using API.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Reflection;

namespace API.Extensions
{
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwaggerModule(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                // 新版分组配置
                options.SwaggerDoc("system", new OpenApiInfo { Version = "v1.0", Title = "系统模块" });
                options.SwaggerDoc("member", new OpenApiInfo { Version = "v1.0", Title = "会员模块" });
                options.SwaggerDoc("learning", new OpenApiInfo { Version = "v1.0", Title = "学习模块" });
                options.SwaggerDoc("testing", new OpenApiInfo { Version = "v1.0", Title = "测评模块" });
                options.SwaggerDoc("article", new OpenApiInfo { Version = "v1.0", Title = "文章模块" });
                options.SwaggerDoc("order", new OpenApiInfo { Version = "v1.0", Title = "订单模块" });
                options.SwaggerDoc("application", new OpenApiInfo { Version = "v1.0", Title = "应用模块" });
                options.SwaggerDoc("openapi", new OpenApiInfo { Version = "v1.0", Title = "开放平台" });

                // 保留 v8/admin 以兼容未迁移的模块 (可选，如果想彻底隐藏旧的可以注释掉)
                // options.SwaggerDoc("v8", new OpenApiInfo { Version = "v8.0", Title = $"默认模块" });
                // options.SwaggerDoc("admin", new OpenApiInfo { Version = "v1.0", Title = $"后台管理模块" });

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
                    // 获取 GroupName
                    var groupName = apiDesc.ActionDescriptor.EndpointMetadata
                        .OfType<ApiExplorerSettingsAttribute>()
                        .FirstOrDefault()?.GroupName;

                    // 1. 如果有明确分组，直接匹配
                    if (!string.IsNullOrEmpty(groupName))
                    {
                        return groupName.Equals(docName, StringComparison.OrdinalIgnoreCase);
                    }

                    // 2. 如果没有分组 (Legacy Code)，默认归入 'system'
                    // 注意：这里假设未标记的都是系统模块。如果 Learning/Member 也没标记，也会进 System，
                    // 但我们后续会给 Member/Testing 加标记。
                    if (docName == "system")
                    {
                        return true;
                    }

                    return false;
                });

                // 自定义排序：按 Controller 名称 + 路由模板 排序
                // 这样可以将同一控制器的接口聚合在一起，且新旧接口（路由相似）也会靠在一起
                options.OrderActionsBy(apiDesc => 
                    $"{apiDesc.ActionDescriptor.RouteValues["controller"]}_{apiDesc.RelativePath}");
            });

            return services;
        }

        public static IApplicationBuilder UseSwaggerModule(this IApplicationBuilder app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint($"/swagger/system/swagger.json", "系统模块");
                c.SwaggerEndpoint($"/swagger/member/swagger.json", "会员模块");
                c.SwaggerEndpoint($"/swagger/learning/swagger.json", "学习模块");
                c.SwaggerEndpoint($"/swagger/testing/swagger.json", "测评模块");
                c.SwaggerEndpoint($"/swagger/article/swagger.json", "文章模块");
                c.SwaggerEndpoint($"/swagger/order/swagger.json", "订单模块");
                c.SwaggerEndpoint($"/swagger/application/swagger.json", "应用模块");
                c.SwaggerEndpoint($"/swagger/openapi/swagger.json", "开放平台");
                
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
