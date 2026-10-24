using Serilog;
using Serilog.Events;

namespace Web.Hosting.Trace
{
    /// <summary>
    /// Serilog 装配：日志只落 Console + File，不接外部日志服务（Seq），避免为单机单实例额外维护一个日志容器。
    /// appsettings 仅做最小覆盖（级别），环境文件不必再维护 SEQ 地址。
    /// </summary>
    public static class SerilogExtensions
    {
        public static void AddSerilogLogging(this WebApplicationBuilder builder)
        {
            builder.Host.UseSerilog((context, services, configuration) =>
            {
                configuration
                    .ReadFrom.Configuration(context.Configuration)   // 允许 appsettings 覆盖级别
                    .ReadFrom.Services(services)
                    .Enrich.FromLogContext()
                    .Enrich.WithMachineName()
                    .Enrich.WithThreadId()
                    .WriteTo.Console()
                    .WriteTo.File("logs/log-.txt",
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 7)
                    .WriteTo.File("logs/error-.txt",
                        rollingInterval: RollingInterval.Day,
                        restrictedToMinimumLevel: LogEventLevel.Error,
                        retainedFileCountLimit: 30);
            });
        }

        /// <summary>
        /// 启动引导日志（Host 构建前使用）：保证启动早期异常也能落盘，与主管线风格一致。
        /// </summary>
        public static Serilog.ILogger CreateBootstrapLogger()
        {
            return new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.File("logs/bootstrap-log-.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();
        }
    }
}
