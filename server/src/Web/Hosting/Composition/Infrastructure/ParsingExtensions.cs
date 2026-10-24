using Core.Infrastructure.Parsing;

namespace Web.Hosting.Composition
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
