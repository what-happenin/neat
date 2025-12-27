using API.Filters;
using Common.Enums;
using Common.Helpers;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Serialization;

namespace API.Extensions
{
    public static class ControllerExtensions
    {
        public static IServiceCollection AddControllersModule(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddEndpointsApiExplorer();
            services.AddHttpClient(); // Common dependency

            // 控制器响应配置
            services.AddControllers(setupAction =>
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

            // 扫描Profile文件
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            // 全局异常配置
            services.AddMvc(setupAction =>
            {
                //全局异常过滤
                setupAction.Filters.Add(typeof(GlobalExceptionFilter));
                //全局请求过滤
                setupAction.Filters.Add(typeof(GlobalRequestFilter));
            });

            return services;
        }
    }
}
