using Lazy.SlideCaptcha.Core;
using Lazy.SlideCaptcha.Core.Resources;
using Lazy.SlideCaptcha.Core.Resources.Handler;
using Lazy.SlideCaptcha.Core.Storage;
using Core.Infrastructure.Cache;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace Web.Hosting.Composition.Infrastructure
{
    /// <summary>
    /// 滑块验证码装配（开源 LazySlideCaptcha）：
    /// 题面生成 / 轨迹判定交给成熟库，缓存复用现有 <see cref="ICacheService"/>（决策三：一处维护）。
    /// </summary>
    public static class SlideCaptchaExtensions
    {
        /// <summary>
        /// 注册滑块验证码服务。
        /// </summary>
        /// <remarks>
        /// 背景图资源随应用发布（wwwroot/captcha），注册时校验存在性：缺失即启动快速失败，
        /// 避免运行时生成题面才暴露"缺图"问题（需求 T1：缺图时明确错误而非静默失败）。
        /// </remarks>
        public static IServiceCollection AddSlideCaptchaModule(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
        {
            // 背景图配置（配置节 + ContentRoot 解析为绝对路径，避免库按进程 CWD 相对路径读不到文件）
            var backgrounds = ResolveBackgrounds(configuration, environment);
            EnsureBackgroundsExist(backgrounds);

            // 库自带 OptionsResourceProvider（读 SlideCaptcha 配置节）+ 内嵌 5 套滑块模板；
            // 背景图由代码配置覆盖为绝对路径（PostConfigure 在 Configure 之后执行，清空重填）。
            services.AddSlideCaptcha(configuration, options =>
            {
                options.Backgrounds.Clear();
                foreach (var path in backgrounds)
                {
                    options.Backgrounds.Add(new Resource(FileResourceHandler.TYPE, path));
                }
            });

            // 替换库默认存储（IDistributedCache）为现有 ICacheService，统一 Redis / 内存口径
            services.Replace<IStorage, CacheBackedSlideCaptchaStorage>();

            return services;
        }

        /// <summary>
        /// 从配置节读背景图并把相对路径解析为绝对路径（相对 ContentRoot）。
        /// </summary>
        private static List<string> ResolveBackgrounds(IConfiguration configuration, IWebHostEnvironment environment)
        {
            return configuration.GetSection("SlideCaptcha:Backgrounds").GetChildren()
                .Select(b => b["Data"])
                .Where(data => !string.IsNullOrWhiteSpace(data))
                .Select(data => ResolvePath(environment, data!))
                .ToList();
        }

        /// <summary>
        /// 校验背景图配置对应文件都存在；缺失时抛出明确错误阻止启动。
        /// </summary>
        private static void EnsureBackgroundsExist(List<string> backgrounds)
        {
            if (backgrounds.Count == 0)
            {
                Log.Fatal("[SlideCaptcha] 未配置 SlideCaptcha:Backgrounds，滑块验证码缺少背景图，启动终止");
                throw new InvalidOperationException("滑块验证码未配置背景图（SlideCaptcha:Backgrounds），请参考 appsettings.json 补充 wwwroot/captcha 下的图片配置。");
            }

            var missing = backgrounds.Where(path => !File.Exists(path)).ToList();
            if (missing.Count > 0)
            {
                Log.Fatal("[SlideCaptcha] 背景图文件缺失：{Paths}", string.Join("; ", missing));
                throw new InvalidOperationException($"滑块验证码背景图缺失：{string.Join("; ", missing)}");
            }
        }

        /// <summary>
        /// 相对路径按 ContentRoot 解析（兼容 dotnet run 与发布目录两种工作目录）。
        /// </summary>
        private static string ResolvePath(IWebHostEnvironment environment, string data)
            => Path.IsPathRooted(data) ? data : Path.Combine(environment.ContentRootPath, data);
    }

    /// <summary>
    /// 把滑块题答案（缺口比例）存入现有 <see cref="ICacheService"/>，
    /// 与图形验证码共用同一缓存设施（生产 Redis / 开发内存），键前缀隔离。
    /// </summary>
    /// <remarks>
    /// LazySlideCaptcha 的 <see cref="IStorage"/> 为同步契约，内部 await 现有异步缓存接口
    /// （值仅为小型 DTO，同步桥接开销可忽略）。过期统一由库的 CaptchaOptions.ExpirySeconds 控制。
    /// </remarks>
    public class CacheBackedSlideCaptchaStorage(ICacheService cache) : IStorage
    {
        private const string KeyPrefix = "slide-captcha:";

        private readonly ICacheService _cache = cache;

        /// <inheritdoc />
        public void Set<T>(string key, T value, DateTimeOffset absoluteExpiration)
        {
            _cache.SetAsync(KeyPrefix + key, value, absoluteExpiration - DateTimeOffset.UtcNow).GetAwaiter().GetResult();
        }

        /// <inheritdoc />
        public T? Get<T>(string key)
        {
            return _cache.GetAsync<T>(KeyPrefix + key).GetAwaiter().GetResult();
        }

        /// <inheritdoc />
        public void Remove(string key)
        {
            _cache.RemoveAsync(KeyPrefix + key).GetAwaiter().GetResult();
        }
    }
}