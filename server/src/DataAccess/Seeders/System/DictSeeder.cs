using DataAccess.Database;
using Domain.Entities.System;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Seeders.System
{
    /// <summary>
    /// 字典示例数据种子（幂等 upsert：类型按 Code 判存在、数据按 TypeCode+Value 判存在，缺失才补插）。
    /// 与 <c>clients/admin/src/pages/system/dict/list.vue</c> 原型 mock 数据对齐，
    /// 便于页面接真实接口后看到的示例与原型一致。
    /// </summary>
    /// <remarks>
    /// 种子收敛策略（2026-12-20 优化）：
    /// 1. 删除纯演示类型「sys_education（学历）」（已停用、无业务模块消费），并同步清理库里该类型的数据；
    /// 2. 补齐 4 个「有类型无数据」的字典：sys_login_type / sys_menu_visible / sys_file_type / sys_oper_type；
    /// 3. 新增 7 个底座通用必要类型：终端类型 / 系统语言 / 登录结果 / 在线状态 / 操作结果 / 任务状态 / 审计结果；
    ///    与 C# 枚举职责边界：DataScopeMode（数据权限）、AnnouncementStatus、JobStatus 等已有枚举的类型不重复放字典，
    ///    避免双份维护。字典只存“运行期需配置、代码不强绑定”的弱键值。
    /// </remarks>
    public class DictSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 14;
        public string Environment => "All";

        public async Task SeedAsync()
        {
            await SeedTypesAsync();
            await SeedDataAsync();
            await RemoveDeprecatedAsync();
        }

        /// <summary>
        /// 字典类型种子（Code -> (Name, IsActive, SortOrder)）
        /// </summary>
        private async Task SeedTypesAsync()
        {
            var types = new[]
            {
                ("sys_user_sex", "用户性别", true, 1),
                ("sys_notice_type", "通知类型", true, 2),
                ("sys_user_status", "帐号状态", true, 3),
                ("sys_position_type", "岗位类型", true, 4),
                ("sys_login_type", "登录方式", true, 5),
                ("sys_yes_no", "是否", true, 6),
                ("sys_common_status", "通用状态", true, 7),
                ("sys_menu_visible", "菜单可见", true, 8),
                ("sys_file_type", "文件类型", true, 9),
                ("sys_oper_type", "操作类型", true, 10),
                ("sys_client_type", "终端类型", true, 11),
                ("sys_language", "系统语言", true, 12),
                ("sys_login_result", "登录结果", true, 13),
                ("sys_online_status", "在线状态", true, 14),
                ("sys_operation_result", "操作结果", true, 15),
                ("sys_task_status", "任务状态", true, 16),
                ("sys_audit_result", "审计结果", true, 17),
            };

            var existingTypeCodes = await _context.Set<DictType>()
                .Select(x => x.Code)
                .ToHashSetAsync();

            var toInsertTypes = types
                .Where(t => !existingTypeCodes.Contains(t.Item1))
                .Select(t => new DictType
                {
                    Name = t.Item2,
                    Code = t.Item1,
                    IsActive = t.Item3,
                    SortOrder = t.Item4,
                })
                .ToList();

            if (toInsertTypes.Count > 0)
            {
                _context.Set<DictType>().AddRange(toInsertTypes);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// 字典数据种子（TypeCode, Label, Value, SortOrder, IsDefault, ListClass, Description）——IsActive 固定启用
        /// </summary>
        private async Task SeedDataAsync()
        {
            var data = new[]
            {
                // 用户性别
                ("sys_user_sex", "男", "0", 1, true, "default", "男性"),
                ("sys_user_sex", "女", "1", 2, false, "primary", "女性"),
                ("sys_user_sex", "未知", "2", 3, false, "info", "未知性别"),
                // 通知类型
                ("sys_notice_type", "通知", "0", 1, true, "primary", "普通通知"),
                ("sys_notice_type", "公告", "1", 2, false, "warning", "全站公告"),
                ("sys_notice_type", "紧急", "2", 3, false, "danger", "紧急通知"),
                // 帐号状态
                ("sys_user_status", "正常", "0", 1, true, "success", "正常状态"),
                ("sys_user_status", "停用", "1", 2, false, "info", "停用状态"),
                ("sys_user_status", "锁定", "2", 3, false, "danger", "锁定状态"),
                ("sys_user_status", "注销", "3", 4, false, "danger", "已注销"),
                // 岗位类型
                ("sys_position_type", "管理岗", "0", 1, true, "warning", "管理类岗位"),
                ("sys_position_type", "技术岗", "1", 2, false, "primary", "技术类岗位"),
                ("sys_position_type", "职能岗", "2", 3, false, "info", "职能类岗位"),
                // 登录方式
                ("sys_login_type", "账号密码", "password", 1, true, "default", "账号密码登录"),
                ("sys_login_type", "手机验证码", "sms", 2, false, "primary", "手机短信验证码登录"),
                ("sys_login_type", "邮箱验证码", "email", 3, false, "warning", "邮箱验证码登录"),
                // 是否
                ("sys_yes_no", "是", "1", 1, true, "default", "是"),
                ("sys_yes_no", "否", "0", 2, false, "info", "否"),
                // 通用状态
                ("sys_common_status", "启用", "1", 1, true, "success", "启用"),
                ("sys_common_status", "停用", "0", 2, false, "danger", "停用"),
                // 菜单可见
                ("sys_menu_visible", "显示", "1", 1, true, "success", "菜单显示"),
                ("sys_menu_visible", "隐藏", "0", 2, false, "info", "菜单隐藏"),
                // 文件类型
                ("sys_file_type", "图片", "image", 1, true, "primary", "图片文件"),
                ("sys_file_type", "文档", "document", 2, false, "success", "文档文件"),
                ("sys_file_type", "表格", "sheet", 3, false, "warning", "表格文件"),
                ("sys_file_type", "视频", "video", 4, false, "info", "视频文件"),
                ("sys_file_type", "音频", "audio", 5, false, "info", "音频文件"),
                ("sys_file_type", "压缩包", "archive", 6, false, "danger", "压缩文件"),
                ("sys_file_type", "其他", "other", 7, false, "default", "其他类型"),
                // 操作类型
                ("sys_oper_type", "新增", "create", 1, true, "primary", "新增记录"),
                ("sys_oper_type", "修改", "update", 2, false, "warning", "修改记录"),
                ("sys_oper_type", "删除", "delete", 3, false, "danger", "删除记录"),
                ("sys_oper_type", "查询", "query", 4, false, "info", "查询记录"),
                ("sys_oper_type", "导出", "export", 5, false, "success", "导出数据"),
                ("sys_oper_type", "导入", "import", 6, false, "success", "导入数据"),
                ("sys_oper_type", "清空", "clear", 7, false, "danger", "清空数据"),
                ("sys_oper_type", "其他", "other", 8, false, "default", "其他操作"),
                // 终端类型
                ("sys_client_type", "PC 网页", "pc-web", 1, true, "default", "PC 浏览器访问"),
                ("sys_client_type", "H5 网页", "h5", 2, false, "primary", "移动端 H5 访问"),
                ("sys_client_type", "移动端 App", "mobile-app", 3, false, "warning", "移动应用访问"),
                ("sys_client_type", "小程序", "mini-program", 4, false, "success", "小程序访问"),
                ("sys_client_type", "其他", "other", 5, false, "info", "其他终端"),
                // 系统语言
                ("sys_language", "简体中文", "zh-CN", 1, true, "default", "简体中文"),
                ("sys_language", "繁體中文", "zh-TW", 2, false, "warning", "繁體中文"),
                ("sys_language", "English", "en-US", 3, false, "primary", "英语"),
                ("sys_language", "日本語", "ja-JP", 4, false, "info", "日语"),
                // 登录结果
                ("sys_login_result", "成功", "success", 1, true, "success", "登录成功"),
                ("sys_login_result", "失败", "fail", 2, false, "danger", "登录失败"),
                ("sys_login_result", "账号锁定", "locked", 3, false, "warning", "账号被锁定"),
                ("sys_login_result", "账号停用", "disabled", 4, false, "danger", "账号已停用"),
                ("sys_login_result", "验证码错误", "captcha", 5, false, "warning", "验证码校验失败"),
                // 在线状态
                ("sys_online_status", "在线", "online", 1, true, "success", "在线"),
                ("sys_online_status", "离线", "offline", 2, false, "info", "离线"),
                // 操作结果
                ("sys_operation_result", "成功", "success", 1, true, "success", "操作成功"),
                ("sys_operation_result", "失败", "fail", 2, false, "danger", "操作失败"),
                ("sys_operation_result", "异常", "exception", 3, false, "warning", "操作异常"),
                // 任务状态
                ("sys_task_status", "排队中", "pending", 1, true, "info", "等待执行"),
                ("sys_task_status", "运行中", "running", 2, false, "primary", "执行中"),
                ("sys_task_status", "已完成", "completed", 3, false, "success", "执行完成"),
                ("sys_task_status", "失败", "failed", 4, false, "danger", "执行失败"),
                ("sys_task_status", "已取消", "cancelled", 5, false, "warning", "已取消"),
                // 审计结果
                ("sys_audit_result", "通过", "pass", 1, true, "success", "审计通过"),
                ("sys_audit_result", "未通过", "reject", 2, false, "danger", "审计未通过"),
                ("sys_audit_result", "待审", "pending", 3, false, "warning", "待审计"),
            };

            var existingData = await _context.Set<DictData>()
                .Select(x => new { x.TypeCode, x.Value })
                .ToHashSetAsync();

            var toInsertData = data
                .Where(d => !existingData.Contains(new { TypeCode = d.Item1, Value = d.Item3 }))
                .Select(d => new DictData
                {
                    TypeCode = d.Item1,
                    Label = d.Item2,
                    Value = d.Item3,
                    SortOrder = d.Item4,
                    IsDefault = d.Item5,
                    IsActive = true,
                    ListClass = d.Item6,
                    Description = d.Item7,
                })
                .ToList();

            if (toInsertData.Count > 0)
            {
                _context.Set<DictData>().AddRange(toInsertData);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// 种子收敛：清理已移出种子的遗留类型及其数据（幂等，已删则跳过）。
        /// sys_education（学历）为纯演示类型、无业务消费，2026-12-20 起移出种子。
        /// </summary>
        private async Task RemoveDeprecatedAsync()
        {
            const string deprecatedCode = "sys_education";

            var dataExists = await _context.Set<DictData>()
                .AnyAsync(x => x.TypeCode == deprecatedCode);
            if (dataExists)
            {
                await _context.Set<DictData>()
                    .Where(x => x.TypeCode == deprecatedCode)
                    .ExecuteDeleteAsync();
            }

            var typeExists = await _context.Set<DictType>()
                .AnyAsync(x => x.Code == deprecatedCode);
            if (typeExists)
            {
                await _context.Set<DictType>()
                    .Where(x => x.Code == deprecatedCode)
                    .ExecuteDeleteAsync();
            }
        }
    }
}