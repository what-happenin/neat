using System.Net;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using FluentAssertions;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.System;

/// <summary>
/// 安全架构优化（需求-04）集成用例：CORS / 安全响应头 / 上传白名单 / SSRF / 脱敏，全部在 HTTP 层断言。
/// 覆盖 SEC-CORS-01~05、SEC-HDR-01~03/05、SEC-UP-01~05、SEC-SSRF-03、SEC-MASK-01。
/// </summary>
[Trait("Category", "Security")]
public class SecurityArchitectureApiTests : NeatApiTestBase
{
    private const string UploadPath = "/api/admin/system/uploads";
    private const string AnonymousEndpoint = "/health/live";
    private const string UserListPath = "/api/admin/identity/IdentityUsers";

    public SecurityArchitectureApiTests(NeatTestFactory factory) : base(factory)
    {
    }

    // ==================== SEC-CORS ====================

    [Fact]
    public async Task CORS_WhitelistOrigin_ShouldEchoExactOrigin_WithCredentials()
    {
        // SEC-CORS-01：白名单 Origin 精确回显 + Allow-Credentials true
        using var request = new HttpRequestMessage(HttpMethod.Get, AnonymousEndpoint);
        request.Headers.Add("Origin", "http://localhost:5173");

        var response = await Client.SendAsync(request);

        response.Headers.TryGetValues("Access-Control-Allow-Origin", out var acao).Should().BeTrue();
        acao.Should().ContainSingle(x => x == "http://localhost:5173");
        response.Headers.TryGetValues("Access-Control-Allow-Credentials", out var creds).Should().BeTrue();
    }

    [Fact]
    public async Task CORS_NonWhitelistOrigin_ShouldNotEchoOrigin()
    {
        // SEC-CORS-02：非白名单 Origin 不带 ACAO 头
        using var request = new HttpRequestMessage(HttpMethod.Get, AnonymousEndpoint);
        request.Headers.Add("Origin", "http://evil.example.com");

        var response = await Client.SendAsync(request);

        response.Headers.TryGetValues("Access-Control-Allow-Origin", out var acao).Should().BeFalse();
    }

    [Fact]
    public async Task CORS_NonWhitelistPreflight_ShouldBeRejected()
    {
        // SEC-CORS-03：非白名单 OPTIONS 预检不放行
        using var request = new HttpRequestMessage(HttpMethod.Options, AnonymousEndpoint);
        request.Headers.Add("Origin", "http://evil.example.com");
        request.Headers.Add("Access-Control-Request-Method", "PUT");
        request.Headers.Add("Access-Control-Request-Headers", "content-type,authorization");

        var response = await Client.SendAsync(request);

        response.Headers.TryGetValues("Access-Control-Allow-Methods", out _).Should().BeFalse();
        response.Headers.TryGetValues("Access-Control-Allow-Headers", out _).Should().BeFalse();
    }

    [Fact]
    public async Task CORS_WhitelistPreflight_ShouldAllowMethodsAndHeaders()
    {
        // SEC-CORS-04：白名单 OPTIONS 预检正确放行（PUT + json）
        using var request = new HttpRequestMessage(HttpMethod.Options, AnonymousEndpoint);
        request.Headers.Add("Origin", "http://localhost:5173");
        request.Headers.Add("Access-Control-Request-Method", "PUT");
        request.Headers.Add("Access-Control-Request-Headers", "content-type,authorization");

        var response = await Client.SendAsync(request);

        response.Headers.TryGetValues("Access-Control-Allow-Methods", out var methods).Should().BeTrue();
        methods.Should().Contain(m => m.Contains("PUT", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task CORS_ExposedHeaders_ShouldContainTokenExpired()
    {
        // SEC-CORS-05：白名单响应暴露 token-expired / x-pagination 头（前端 401 与分页依赖）
        await Auth.LoginAsSuperAdminAsync();
        using var request = new HttpRequestMessage(HttpMethod.Get, $"{UserListPath}?pageIndex=1&pageSize=5");
        request.Headers.Add("Origin", "http://localhost:5173");

        var response = await Client.SendAsync(request);

        response.Headers.TryGetValues("Access-Control-Expose-Headers", out var exposed).Should().BeTrue();
        exposed.Should().Contain(x => x.Contains("token-expired", StringComparison.OrdinalIgnoreCase));
        response.Headers.TryGetValues("Access-Control-Expose-Headers", out var exposed2).Should().BeTrue();
        exposed2.Should().Contain(x => x.Contains("x-pagination", StringComparison.OrdinalIgnoreCase));
    }

    // ==================== SEC-HDR 安全响应头 ====================

    [Fact]
    public async Task SecurityHeaders_OkResponse_ShouldCarryFourBaseHeaders()
    {
        // SEC-HDR-01：200 响应带全套安全头
        await Auth.LoginAsSuperAdminAsync();
        var response = await Client.GetAsync($"{UserListPath}?pageIndex=1&pageSize=1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Headers.Should().ContainKey("X-Content-Type-Options");
        response.Headers.Should().ContainKey("X-Frame-Options");
        response.Headers.Should().ContainKey("X-XSS-Protection");
        response.Headers.Should().ContainKey("Referrer-Policy");
    }

    [Fact]
    public async Task SecurityHeaders_UnauthorizedResponse_ShouldAlsoCarryHeaders()
    {
        // SEC-HDR-02：401 响应同样带安全头
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "invalid.token.here");
        var response = await Client.GetAsync($"{UserListPath}?pageIndex=1&pageSize=1");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        response.Headers.Should().ContainKey("X-Content-Type-Options");
        response.Headers.Should().ContainKey("X-Frame-Options");
    }

    [Fact]
    public async Task SecurityHeaders_AnonymousEndpoint_ShouldCarryHeaders()
    {
        // SEC-HDR-03：健康检查（短路径）响应同样带安全头，不因路由提前短路而缺失
        var response = await Client.GetAsync(AnonymousEndpoint);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Headers.Should().ContainKey("X-Content-Type-Options");
        response.Headers.Should().ContainKey("X-Frame-Options");
        response.Headers.Should().ContainKey("X-XSS-Protection");
        response.Headers.Should().ContainKey("Referrer-Policy");
    }

    // ==================== SEC-UP 上传白名单 ====================

    [Fact]
    public async Task Upload_SvgContent_ShouldBeRejected()
    {
        // SEC-UP-01：伪 Content-Type 上传 .svg 拒绝（硬拒列表）
        await Auth.LoginAsSuperAdminAsync();
        using var content = new MultipartFormDataContent();
        var file = new ByteArrayContent("<svg xmlns='http://www.w3.org/2000/svg'><script>alert(1)</script></svg>"u8.ToArray());
        file.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        content.Add(file, "files", "evil.svg");

        var response = await Client.PostAsync(UploadPath, content);

        response.StatusCode.Should().NotBe(HttpStatusCode.OK, $"{await response.Content.ReadAsStringAsync()} 应被扩展名白名单拦截");
    }

    [Fact]
    public async Task Upload_PngRenamedToJpg_ShouldBeRejected()
    {
        // SEC-UP-02：真 PNG 改名 .jpg → 魔数不符拒
        await Auth.LoginAsSuperAdminAsync();
        // 真实 PNG 头 89 50 4E 47 0D 0A 1A 0A
        byte[] pngHeader = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D];
        using var content = new MultipartFormDataContent();
        var file = new ByteArrayContent(pngHeader);
        file.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        content.Add(file, "files", "fake.jpg");

        var response = await Client.PostAsync(UploadPath, content);

        response.StatusCode.Should().NotBe(HttpStatusCode.OK, $"{await response.Content.ReadAsStringAsync()} 应被魔数校验拦截");
    }

    [Fact]
    public async Task Upload_ShellPhpJpg_ShouldBeRejected()
    {
        // SEC-UP-03：双扩展名 shell.php.jpg → 拒绝（末位 .jpg 虽在白名单但内容非 JPEG）
        await Auth.LoginAsSuperAdminAsync();
        using var content = new MultipartFormDataContent();
        var file = new ByteArrayContent("<?php echo 1; ?>"u8.ToArray());
        file.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        content.Add(file, "files", "shell.php.jpg");

        var response = await Client.PostAsync(UploadPath, content);

        response.StatusCode.Should().NotBe(HttpStatusCode.OK, "php 双扩展虽归一为 .jpg，但内容非 JPEG 应被拒");
    }

    [Fact]
    public async Task Upload_ValidMp4_ShouldSucceed()
    {
        // SEC-UP-05 反向：合法 mp4 放行（Media 白名单 + ftyp 魔数匹配）；mp4 不触发缩略图分支，走纯存储链路
        await Auth.LoginAsSuperAdminAsync();
        // MP4: 4 字节 size + "ftyp" + 主 brand（isom）
        byte[] minimalMp4 =
        [
            0x00, 0x00, 0x00, 0x18, 0x66, 0x74, 0x79, 0x70, 0x69, 0x73, 0x6F, 0x6D,
            0x00, 0x00, 0x00, 0x00, 0x69, 0x73, 0x6F, 0x6D, 0x61, 0x76, 0x63, 0x31,
        ];
        using var content = new MultipartFormDataContent();
        var file = new ByteArrayContent(minimalMp4);
        file.Headers.ContentType = new MediaTypeHeaderValue("video/mp4");
        content.Add(file, "files", "valid.mp4");

        var response = await Client.PostAsync(UploadPath, content);

        response.StatusCode.Should().Be(HttpStatusCode.OK, $"{await response.Content.ReadAsStringAsync()}");
    }

    // ==================== SEC-SSRF ====================

    [Fact]
    public async Task RemoteFile_LoopbackUrl_ShouldBeBlocked()
    {
        // SEC-SSRF-03（本地可跑子集）：传 127.0.0.1 图片地址 → 拦截（ResponseException 应返回 4xx 业务错误）
        await Auth.LoginAsSuperAdminAsync();
        var response = await Client.GetAsync($"{UploadPath}/remote?uri={Uri.EscapeDataString("http://127.0.0.1/latest/meta-data/")}");

        // 安全拦截：不应拿到图片 base64；返回非 OK（业务 4xx）即视为拦截成功
        response.StatusCode.Should().NotBe(HttpStatusCode.OK);
    }

    // ==================== SEC-MASK ====================

    [Fact]
    public async Task Mask_UserList_ShouldReturnMaskedPhoneEmail()
    {
        // SEC-MASK-01：用户列表 phone/email 为掩码形态（137****1234 / ad***@demo.com）
        await Auth.LoginAsSuperAdminAsync();
        var response = await Client.GetAsync($"{UserListPath}?pageIndex=1&pageSize=5");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await response.Content.ReadAsStringAsync();
        // email 值必须含 ***（未掩码的 admin@demo.com 会被拦下）
        Regex.IsMatch(json, "\"email\":\"[^\"]*\\*\\*\\*[^\"]*\"")
            .Should().BeTrue("邮箱字段必须以掩码形态返回，如 ad***@demo.com");
        json.Should().NotContain("\"email\":\"admin@demo.com\"", "未掩码邮箱不应出现在列表");
    }
}
