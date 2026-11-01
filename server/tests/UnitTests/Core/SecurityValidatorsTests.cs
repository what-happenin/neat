using System.Net;
using Core.Infrastructure.Security;
using FluentAssertions;

namespace UnitTests.Core;

/// <summary>
/// 安全组件单测：URL 网段判定（FR-5 SSRF）与上传校验（FR-4 白名单/双扩展名/魔数）。
/// 覆盖 SEC-SSRF-01/02、SEC-UP-01/02/03 的纯函数部分。
/// </summary>
public class SecurityValidatorsTests
{
    // ==================== UrlSafetyValidator（网段判定） ====================

    [Theory]
    [InlineData("http://127.0.0.1/")]
    [InlineData("http://[::1]/")]
    [InlineData("http://[::ffff:127.0.0.1]/")]
    [InlineData("http://[::ffff:10.0.0.1]/")]
    [InlineData("http://169.254.169.254/latest/meta-data/")]
    [InlineData("http://192.168.233.130:1433/")]
    [InlineData("http://10.0.0.1/")]
    [InlineData("http://172.16.0.1/")]
    public void IsPublicUrl_PrivateOrLoopbackOrMetadata_ShouldBeFalse(string url)
    {
        // SEC-SSRF-01/02：回环、IPv4 映射、云元数据、内网段全部判定为不可达
        UrlSafetyValidator.IsPublicUrl(url).Should().BeFalse($"建立的 URL 属 SSRF 高危：{url}");
    }

    [Theory]
    [InlineData("ftp://example.com/x")]
    [InlineData("file:///etc/passwd")]
    [InlineData("not-a-url")]
    [InlineData("")]
    public void IsPublicUrl_InvalidSchemeOrMalformed_ShouldBeFalse(string url)
    {
        UrlSafetyValidator.IsPublicUrl(url).Should().BeFalse();
    }

    [Fact]
    public void IsPublic_IpListMixedPublicAndPrivate_ShouldBeFalse()
    {
        // 域名解析出"公网 + 私网"多 IP（双 A 绕过）：任一命中内网即整体拒绝
        var mixed = new[] { IPAddress.Parse("8.8.8.8"), IPAddress.Parse("192.168.1.1") };
        UrlSafetyValidator.IsPublic(mixed).Should().BeFalse();
    }

    [Fact]
    public void IsPublic_AllPublicIPs_ShouldBeTrue()
    {
        var publics = new[] { IPAddress.Parse("8.8.8.8"), IPAddress.Parse("1.1.1.1") };
        UrlSafetyValidator.IsPublic(publics).Should().BeTrue();
    }

    // ==================== UploadSecurityValidator（扩展名/白名单/双扩展/路径穿越） ====================

    [Theory]
    [InlineData("evil.svg")]
    [InlineData("evil.html")]
    [InlineData("evil.php")]
    [InlineData("evil.exe")]
    [InlineData("script.js")]
    public void ValidateFileName_BlockedExtension_ShouldFail(string fileName)
    {
        // SEC-UP-01（纯函数）：硬拒列表扩展名立即失败
        var error = UploadSecurityValidator.ValidateFileName(fileName);
        error.Should().NotBeNull(fileName);
        error.Should().Contain("拒绝");
    }

    [Theory]
    [InlineData("a.php.jpg")]      // 双扩展：归一为 .jpg 但内容校验兜底（此处名称关只需走白名单，最终由魔数拦）
    [InlineData("../evil.png")]    // 路径穿越
    [InlineData("..\\evil.png")]   // Windows 路径分隔符
    public void ValidateFileName_TraversalOrDoubleExt_ShouldFailSafe(string fileName)
    {
        // 穿越/非法字符必须被名称级校验拦下；双扩展名归一后交给内容魔数校验
        if (fileName.Contains(".."))
        {
            UploadSecurityValidator.ValidateFileName(fileName).Should().NotBeNull("路径穿越必须拦截");
        }
        else
        {
            // a.php.jpg → 末位 .jpg 在白名单（放行名称关），魔数关见 GetLastExtension 验证归一正确
            UploadSecurityValidator.GetLastExtension(fileName).Should().Be("jpg");
        }
    }

    [Fact]
    public void ValidateFileName_OverlongName_ShouldFail()
    {
        // PRD 验收「超长名拒」：长度上限 255 字符（含扩展名），255 放行、256 拦截
        UploadSecurityValidator.ValidateFileName(new string('a', 251) + ".png").Should().BeNull("恰 255 字符（含扩展名）应放行");
        UploadSecurityValidator.ValidateFileName(new string('a', 252) + ".png").Should().NotBeNull()
            .And.Contain("过长");
    }

    [Theory]
    [InlineData("photo.jpg")]
    [InlineData("doc.pdf")]
    [InlineData("movie.mp4")]
    [InlineData("backup.zip")]
    public void ValidateFileName_WhitelistExtension_ShouldPass(string fileName)
    {
        var error = UploadSecurityValidator.ValidateFileName(fileName);
        error.Should().BeNull(fileName);
    }

    [Fact]
    public void GetLastExtension_TarGz_ShouldReturnGz()
    {
        // 双扩展名归一：tar.gz 按 .gz 判定，不误杀为脚本
        UploadSecurityValidator.GetLastExtension("backup.tar.gz").Should().Be("gz");
    }

    // ==================== UploadMagicBytes（文件头校验） ====================

    [Fact]
    public void ValidateFileHeader_TruePngRenamedJpg_ShouldFail()
    {
        // SEC-UP-02：真 PNG 头 + 声明 .jpg → 内容与扩展名不符
        byte[] pngHeader = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D];
        var error = UploadSecurityValidator.ValidateFileHeader("jpg", pngHeader);
        error.Should().NotBeNull();
        error.Should().Contain("不符");
    }

    [Fact]
    public void ValidateFileHeader_TruePngDeclaredPng_ShouldPass()
    {
        byte[] pngHeader = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D];
        UploadSecurityValidator.ValidateFileHeader("png", pngHeader).Should().BeNull();
    }

    [Fact]
    public void ValidateFileHeader_PhpTextAsJpg_ShouldFail()
    {
        // SEC-UP-03：php 文本冒充 jpg → 头不符
        byte[] phpText = "<?php echo 1; ?>"u8.ToArray();
        var error = UploadSecurityValidator.ValidateFileHeader("jpg", phpText);
        error.Should().NotBeNull();
    }

    [Fact]
    public void ValidateFileHeader_DocxUnknownSignature_ShouldNotForceReject()
    {
        // 白名单但不在签名表（docx 实为 zip 变体）：不做魔数强校验，避免误伤
        byte[] docxLike = [0x50, 0x4B, 0x03, 0x04, 0x14, 0x00, 0x06, 0x00, 0x08, 0x00, 0x00, 0x00];
        UploadSecurityValidator.ValidateFileHeader("docx", docxLike).Should().BeNull();
    }
}
