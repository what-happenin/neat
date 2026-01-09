using Common.Infrastructure.Parsing;
using Microsoft.Extensions.DependencyInjection;

namespace API.Extensions
{
    public static class ParsingExtensions
    {
        public static IServiceCollection AddParsingModule(this IServiceCollection services)
        {
            // 注册解析器
            services.AddScoped<IDocumentParser, WordParser>();
            services.AddScoped<IDocumentParser, ExcelParser>();
            services.AddScoped<IDocumentParser, PdfParser>();
            services.AddScoped<IDocumentParser, AliyunOcrParser>();

            return services;
        }
    }
}
