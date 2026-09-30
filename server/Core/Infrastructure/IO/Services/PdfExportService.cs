using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Core.Infrastructure.IO.Abstractions;
using Core.Infrastructure.IO.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Core.Infrastructure.IO.Services
{
    /// <summary>
    /// PDF 导出服务 (基于 QuestPDF)。
    /// 通用「数据表格」导出尚未实现（ExportAsync 会显式抛出）；自定义版式报告见 GenerateCustomPdfReportAsync。
    /// </summary>
    public class PdfExportService : IDataExporter
    {
        public string FileExtension => ".pdf";
        public string MimeType => "application/pdf";

        public Task<byte[]> ExportAsync<T>(IEnumerable<T> data, ExportOptions options)
        {
            // 通用「数据表格式」PDF 导出尚未实现（需反射动态构建表格）。
            // 旧实现返回一份仅含占位文本的 PDF，会让调用方误以为导出成功；改为显式抛出，
            // 由 DataExporterFactory 的格式白名单（当前未注册 "pdf"）在上游拦截。
            // 如需自定义版式报告，请使用下方 GenerateCustomPdfReportAsync。
            throw new NotSupportedException("通用 PDF 数据导出尚未实现，请改用 Excel/CSV 导出，或调用 GenerateCustomPdfReportAsync 生成自定义版式报告。");
        }

        /// <summary>
        /// 生成特定格式的 PDF 报告（示例）
        /// </summary>
        public Task<byte[]> GenerateCustomPdfReportAsync(string title, string content)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);

                    page.Header()
                        .Text(title)
                        .Bold().FontSize(24).AlignCenter();

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Text(content);

                    page.Footer()
                        .AlignCenter()
                        .Text(x => x.CurrentPageNumber());
                });
            });

            var pdfBytes = document.GeneratePdf();
            return Task.FromResult(pdfBytes);
        }
    }
}
