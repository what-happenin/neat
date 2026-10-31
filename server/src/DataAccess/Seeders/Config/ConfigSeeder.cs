using Microsoft.EntityFrameworkCore;
using DataAccess.Database;

namespace DataAccess.Seeders.Config
{
    /// <summary>
    /// 动态配置（SystemConfig）种子：按 Type 逐组幂等 upsert——存在则跳过、缺失则补插。
    /// 与旧版"整表 AnyAsync 早退"相比，新增配置组（如 Type=Ai）也能在既有库中补齐。
    /// </summary>
    public class ConfigSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 2;
        public string Environment => "All";

        public async Task SeedAsync()
        {
            var existingTypes = await _context.Set<SystemConfig>()
                .Select(x => x.Type)
                .ToHashSetAsync();

            var data = new List<SystemConfig>
            {
                new() { Id = 1, Type = "SiteBase", JsonData = "{\"WebName\":\"简序 · Neat\",\"WebUrl\":\"https://neatu.cn\",\"WebVersion\":\"NEAT 1.0.0\",\"WebCompany\":\"NEAT\",\"WebAddress\":\"\",\"WebTel\":\"\",\"WebFax\":\"\",\"WebMail\":\"\",\"WebIcpRecord\":\"\",\"WebStatus\":0,\"WebCloseReason\":\"\",\"SeoTitle\":\"简序 · Neat\",\"SeoKeywords\":\"Neat,管理平台\",\"SeoDescription\":\"简序 Neat 一体化管理平台\"}" },
                new() { Id = 3, Type = "AccountRegister", JsonData = "{\"RegStatus\":0,\"RegVerify\":0,\"RegMsgStatus\":1}" },
                // 安全策略（含全局默认密码与强制首次改密开关）：与 SysUserSeeder 基线账号密码保持一致，避免"种子只种账号、忘种配置"
                new() { Id = 4, Type = "SecurityPolicy", JsonData = "{\"PasswordComplexityLevel\":\"MEDIUM\",\"MaxFailedAttempts\":5,\"LockMinutes\":15,\"MaxSessions\":20,\"DefaultPassword\":\"Qwe!23\",\"EnableForcePasswordChange\":true}" },
                // AI 配置：默认聊天 / 视觉理解 / 生图模型（默认模型必须 ∈ 白名单；模型名以百炼控制台实际开通为准，后台可随时改）。
                // 不硬编码 Id：走自增插入，避免与既有业务行（Email/Storage 等）主键撞车导致种子静默失败。
                new() { Type = "Ai", JsonData = "{\"ChatSettings\":{\"DefaultModel\":\"qwen3.8-flash\",\"Models\":[\"qwen3.8-flash\",\"qwen3.8-max\",\"qwen-vl-max\"]},\"VisionSettings\":{\"DefaultModel\":\"qwen-vl-max\",\"Models\":[\"qwen-vl-max\",\"qwen3.8-omni\"]},\"ImageSettings\":{\"DefaultModel\":\"qwen-image-2.1-pro\",\"Models\":[\"qwen-image-2.1-pro\"]},\"StrictModelCheck\":false}" }
            };

            var toInsert = data.Where(x => !existingTypes.Contains(x.Type)).ToList();
            if (toInsert.Count == 0)
            {
                return;
            }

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
        }
    }
}
