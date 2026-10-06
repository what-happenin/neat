using Serilog;
using Serilog.Events;

namespace Web.Hosting.Trace
{
    /// <summary>
    /// Serilog 装配：默认日志管线（Console + File + Seq）在代码中定义，
    /// appsettings 仅做最小覆盖（级别 / Seq 地址），避免环境文件被日志配置淹没。
    /// </summary>
    public static class SerilogExtensions
    {
        public static void AddSerilogLogging(this WebApplicationBuilder builder)
        {
            builder.Host.UseSerilog((context, services, configuration) =>
            {
                var config = context.Configuration;
                var seqUrl = config["Serilog:SeqUrl"] ?? "http://localhost:5341";
                var seqApiKey = config["Serilog:SeqApiKey"];

                configuration
                    .ReadFrom.Configuration(config)   // 允许 appsettings 覆盖级别
                    .ReadFrom.Services(services)
                    .Enrich.FromLogContext()
                    .Enrich.WithMachineName()
                    .Enrich.WithThreadId()
                    .WriteTo.Console()
                    .WriteTo.Seq(seqUrl, apiKey: seqApiKey)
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
                .WriteTo.Seq("http://localhost:5341")
                .CreateLogger();
        }
    }
}
