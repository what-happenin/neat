using Web.Filters;
using Core.Enums;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Serialization;
using Core.Models;
using System.Reflection;

namespace Web.Hosting.Composition
{
    public static class ControllerExtensions
    {
        public static IServiceCollection AddControllersModule(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddEndpointsApiExplorer();
            services.AddHttpClient(); // Common dependency

            // 控制器响应配置
            services.AddControllers(static setupAction =>
            {
                //默认响应JSON格式
                setupAction.ReturnHttpNotAcceptable = true;
            })
            .AddNewtonsoftJson(static opt =>
            {
                opt.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
                opt.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
            })
            .AddXmlDataContractSerializerFormatters()//开启XML输入输出支持
            .ConfigureApiBehaviorOptions(static setupAction =>
            {
                //数据验证失败响应
                setupAction.InvalidModelStateResponseFactory = static context =>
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

            // 扫描 Profile 文件：仅扫描可安全反射的程序集。
            // 某些程序集（如 Microsoft.Data.SqlClient 的 SqlGuidCaster）调用 GetTypes() 会抛
            // ReflectionTypeLoadException，直接把 AppDomain 全部程序集传给 AddAutoMapper 会导致启动崩溃。
            var profileAssemblies = AppDomain.CurrentDomain.GetAssemblies()
                .Where(CanScanForProfiles)
                .ToArray();
            services.AddAutoMapper(cfg =>
            {
                cfg.AddMaps(profileAssemblies);
            });

            // 全局异常配置
            services.AddMvc(static setupAction =>
            {
                //全局请求过滤
                setupAction.Filters.Add<GlobalRequestFilter>();
            });

            return services;
        }

        /// <summary>
        /// 判断程序集是否可安全用于 AutoMapper 扫描：排除动态程序集，以及 GetTypes() 会抛
        /// ReflectionTypeLoadException 的程序集（如 Microsoft.Data.SqlClient）。此类程序集不含 Profile，排除无副作用。
        /// </summary>
        private static bool CanScanForProfiles(Assembly assembly)
        {
            if (assembly.IsDynamic)
            {
                return false;
            }

            try
            {
                assembly.GetTypes();
                return true;
            }
            catch (ReflectionTypeLoadException)
            {
                return false;
            }
        }
    }
}
