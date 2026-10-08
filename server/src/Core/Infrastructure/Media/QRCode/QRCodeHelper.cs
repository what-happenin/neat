using QRCoder;

namespace Core.Infrastructure.Media.QRCode;

/// <summary>
/// 二维码生成（《07-方案》批 1：从 Core/Helpers 归位到能力层，并去掉 Windows-only 的 System.Drawing 依赖）
/// </summary>
/// <remarks>
/// 原 <c>QRCodeHelper</c> 用 QRCoder 的 <c>GetGraphic()</c> 返回 <c>System.Drawing.Bitmap</c>，而
/// <c>System.Drawing.Common</c> 自 .NET 6 起仅支持 Windows，是 Linux 容器部署隐患。
/// 现改用 QRCoder 自带的跨平台输出：<see cref="PngByteQRCode"/>（byte[]）与 <see cref="SvgQRCode"/>（string），
/// 产出类型不依赖任何操作系统图形库。
/// </remarks>
public static class QRCodeHelper
{
    /// <summary>
    /// 生成 PNG 二维码，返回字节数组（跨平台，适合直接写文件/上传 OSS）。
    /// </summary>
    /// <param name="content">二维码承载内容</param>
    /// <param name="pixelsPerModule">每个模块的像素数（默认 20）</param>
    public static byte[] GeneratePng(string content, int pixelsPerModule = 20)
    {
        ArgumentNullException.ThrowIfNull(content);

        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
        using var qr = new PngByteQRCode(data);
        return qr.GetGraphic(pixelsPerModule);
    }

    /// <summary>
    /// 生成 SVG 二维码，返回矢量字符串（跨平台，适合前端直接内联展示）。
    /// </summary>
    /// <param name="content">二维码承载内容</param>
    /// <param name="drawQuietZones">是否绘制静区（默认 true）</param>
    public static string GenerateSvg(string content, bool drawQuietZones = true)
    {
        ArgumentNullException.ThrowIfNull(content);

        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
        using var qr = new SvgQRCode(data);
        return qr.GetGraphic(20, "#000000", "#ffffff", drawQuietZones);
    }
}
