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

            return services;
        }

        public static IApplicationBuilder UseSwaggerModule(this IApplicationBuilder app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint($"/swagger/v8/swagger.json", $"默认模块");
                c.SwaggerEndpoint($"/swagger/admin/swagger.json", $"后台管理模块");
                c.SwaggerEndpoint($"/swagger/learning/swagger.json", $"学习模块");
                c.SwaggerEndpoint($"/swagger/testing/swagger.json", $"测评模块");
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
