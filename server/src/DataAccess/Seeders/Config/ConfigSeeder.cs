using Microsoft.EntityFrameworkCore;
using DataAccess.Database;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DataAccess.Seeders.Config
{
    /// <summary>
    /// 动态配置（SystemConfig）种子：按 Type 逐组幂等 upsert——存在则跳过、缺失则补插；
    /// 并对存量库做「字段级补丁」（如 AccountRegister.DefaultRole）。
    /// </summary>
    public class ConfigSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 2;
        public string Environment => "All";

        /// <summary>
        /// 默认注册角色缺省值（与 <c>RegistrationService</c> 的空值回退保持一致）
        /// </summary>
        private const string DefaultRegisterRole = "Member";

        public async Task SeedAsync()
        {
            var existingTypes = await _context.Set<SystemConfig>()
                .Select(x => x.Type)
                .ToHashSetAsync();

            var data = new List<SystemConfig>
            {
                new() { Id = 1, Type = "SiteBase", JsonData = "{\"WebName\":\"简序 · Neat\",\"WebUrl\":\"https://neatu.cn\",\"WebVersion\":\"NEAT 1.0.0\",\"WebCompany\":\"NEAT\",\"WebAddress\":\"\",\"WebTel\":\"\",\"WebFax\":\"\",\"WebMail\":\"\",\"WebIcpRecord\":\"浙ICP备18047156号-3\",\"WebGonganRecord\":\"浙公网安备33070202666860号\",\"WebStatus\":0,\"WebCloseReason\":\"\",\"WebAnnouncementEnabled\":true,\"SeoTitle\":\"简序 · Neat\",\"SeoKeywords\":\"Neat,管理平台\",\"SeoDescription\":\"简序 Neat 一体化管理平台\"}" },
                new() { Id = 3, Type = "AccountRegister", JsonData = "{\"RegStatus\":0,\"RegVerify\":0,\"RegMsgStatus\":1,\"defaultRole\":\"Member\"}" },
                // 安全策略（含全局默认密码与强制首次改密开关）：与 SysUserSeeder 基线账号密码保持一致，避免"种子只种账号、忘种配置"
                new() { Id = 4, Type = "SecurityPolicy", JsonData = "{\"PasswordComplexityLevel\":\"MEDIUM\",\"MaxFailedAttempts\":5,\"LockMinutes\":15,\"MaxSessions\":20,\"DefaultPassword\":\"Qwe!23\",\"EnableForcePasswordChange\":true}" },
                // AI 配置：默认聊天 / 视觉理解 / 生图模型（默认模型必须 ∈ 白名单；模型名以百炼控制台实际开通为准，后台可随时改）。
                // 不硬编码 Id：走自增插入，避免与既有业务行（Email/Storage 等）主键撞车导致种子静默失败。
                new() { Type = "Ai", JsonData = "{\"ChatSettings\":{\"DefaultModel\":\"qwen3.8-flash\",\"Models\":[\"qwen3.8-flash\",\"qwen3.8-max\",\"qwen-vl-max\"]},\"VisionSettings\":{\"DefaultModel\":\"qwen-vl-max\",\"Models\":[\"qwen-vl-max\",\"qwen3.8-omni\"]},\"ImageSettings\":{\"DefaultModel\":\"qwen-image-2.1-pro\",\"Models\":[\"qwen-image-2.1-pro\"]},\"StrictModelCheck\":false}" }
            };

            var toInsert = data.Where(x => !existingTypes.Contains(x.Type)).ToList();

            // 带显式 Id 的历史种子行走 IDENTITY_INSERT 保序；无 Id（新增配置组）走自增，
            // 避免固定 Id 与既有业务行冲突导致整组插入失败（曾被 DataSeedingExtensions 静默吞掉）
            var withId = toInsert.Where(x => x.Id > 0).ToList();
            var autoId = toInsert.Where(x => x.Id <= 0).ToList();
            if (withId.Count > 0)
            {
                await SeedHelper.InsertWithIdentityAsync(_context, withId);
            }

            if (autoId.Count > 0)
            {
                _context.Set<SystemConfig>().AddRange(autoId);
                await _context.SaveChangesAsync();
            }

            // 存量库：Type 已存在时上面的"缺失才插"不会补新字段，这里单独做字段级补丁
            await PatchAccountRegisterDefaultRoleAsync();
            await PatchSiteBaseBeianAsync();
        }

        /// <summary>
        /// 公安备案默认值（与 SiteBase 种子一致；仅写入已预留的 ICP/公安备案号）
        /// </summary>
        private const string DefaultIcpRecord = "浙ICP备18047156号-3";
        private const string DefaultGonganRecord = "浙公网安备33070202666860号";
        private const bool DefaultWebAnnouncementEnabled = true;

        /// <summary>
        /// 字段级补丁：给已有的 SiteBase 配置补 ICP / 公安备案号（**仅在缺失或为空时写**）。
        /// </summary>
        /// <remarks>
        /// 存量库升级时种子行不会重建（存在即跳过），这里仿照 <see cref="PatchAccountRegisterDefaultRoleAsync"/>
        /// 用 JsonNode 局部修改，不覆盖管理员已保存的其他字段；已配置过的备案号也不覆盖。
        /// </remarks>
        private async Task PatchSiteBaseBeianAsync()
        {
            var row = await _context.Set<SystemConfig>()
                .FirstOrDefaultAsync(x => x.Type == "SiteBase");
            if (row == null || string.IsNullOrWhiteSpace(row.JsonData))
            {
                return;
            }

            JsonNode? node;
            try
            {
                node = JsonNode.Parse(row.JsonData);
            }
            catch (JsonException)
            {
                // 脏 JSON 不碰：交由管理员修复，种子不覆盖
                return;
            }

            if (node is not JsonObject obj)
            {
                return;
            }

            // 键名大小写不敏感：前端序列化用 camelCase，历史种子用 PascalCase；
            // 找到既有键名则复用（避免双键），不存在时按 camelCase 建新键。
            static string? FindKey(JsonObject o, string name) =>
                o.Select(kv => kv.Key)
                    .FirstOrDefault(k => string.Equals(k, name, StringComparison.OrdinalIgnoreCase));

            static void PatchIfEmpty(JsonObject obj, string keyName, string defaultValue)
            {
                var existingKey = FindKey(obj, keyName);
                // 复用既有键（无论 camelCase/PascalCase）；不存在则按 camelCase 写入
                var targetKey = existingKey ?? keyName[..1].ToLowerInvariant() + keyName[1..];
                var current = existingKey != null ? obj[existingKey]?.ToString() : null;
                if (string.IsNullOrWhiteSpace(current))
                {
                    obj[targetKey] = defaultValue;
                }
            }

            PatchIfEmpty(obj, "WebIcpRecord", DefaultIcpRecord);
            PatchIfEmpty(obj, "WebGonganRecord", DefaultGonganRecord);
            PatchIfMissingBool(obj, "WebAnnouncementEnabled", DefaultWebAnnouncementEnabled);

            row.JsonData = obj.ToJsonString();
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 布尔字段补丁：仅在缺失时写入默认值，避免覆盖管理员手工设置。
        /// </summary>
        private static void PatchIfMissingBool(JsonObject obj, string keyName, bool defaultValue)
        {
            var existingKey = FindKey(obj, keyName);
            if (existingKey != null)
            {
                return;
            }

            obj[keyName[..1].ToLowerInvariant() + keyName[1..]] = defaultValue;
        }

        /// <summary>
        /// 字段级补丁：给已有的 AccountRegister 配置补 <c>DefaultRole</c>（**仅在缺失/为空时写**）。
        /// </summary>
        /// <remarks>用 JsonNode 局部修改，不覆盖管理员已改的其他字段（如 RegStatus / RegRulesTxt）。</remarks>
        private async Task PatchAccountRegisterDefaultRoleAsync()
        {
            var row = await _context.Set<SystemConfig>()
                .FirstOrDefaultAsync(x => x.Type == "AccountRegister");
            if (row == null || string.IsNullOrWhiteSpace(row.JsonData))
            {
                return;
            }

            JsonNode? node;
            try
            {
                node = JsonNode.Parse(row.JsonData);
            }
            catch (JsonException)
            {
                // 脏 JSON 不碰：交由管理员修复，种子不覆盖
                return;
            }

            if (node is not JsonObject obj)
            {
                return;
            }

            // 键名必须大小写不敏感匹配：前端序列化用 camelCase（defaultRole），历史种子用 PascalCase（DefaultRole）。
            // 只查一种会误判“缺失”并补出第二个键 → 双键共存时后者覆盖前者，注册角色会被悄悄改回默认值。
            var existingKey = obj
                .Select(kv => kv.Key)
                .FirstOrDefault(k => string.Equals(k, "DefaultRole", StringComparison.OrdinalIgnoreCase));
            if (existingKey != null && !string.IsNullOrWhiteSpace(obj[existingKey]?.ToString()))
            {
                return;
            }

            // 统一写 camelCase，与前端序列化口径保持一致，避免再产生双键
            obj["defaultRole"] = DefaultRegisterRole;
            row.JsonData = obj.ToJsonString();
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 键名大小写不敏感查找
        /// </summary>
        private static string? FindKey(JsonObject obj, string name)
            => obj.Select(kv => kv.Key)
                .FirstOrDefault(k => string.Equals(k, name, StringComparison.OrdinalIgnoreCase));
    }
}
