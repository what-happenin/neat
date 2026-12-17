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
    public class DictSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 14;
        public string Environment => "All";

        public async Task SeedAsync()
        {
            // 字典类型种子（Code -> (Name, IsActive, SortOrder)）
            var types = new[]
            {
                ("sys_user_sex", "用户性别", true, 1),
                ("sys_notice_type", "通知类型", true, 2),
                ("sys_user_status", "帐号状态", true, 3),
                ("sys_position_type", "岗位类型", true, 4),
                ("sys_education", "学历", false, 5),
                ("sys_login_type", "登录方式", true, 6),
                ("sys_yes_no", "是否", true, 7),
                ("sys_common_status", "通用状态", true, 8),
                ("sys_menu_visible", "菜单可见", true, 9),
                ("sys_file_type", "文件类型", true, 10),
                ("sys_oper_type", "操作类型", true, 11),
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

            // 字典数据种子（TypeCode, Label, Value, SortOrder, IsDefault, ListClass, Description）——IsActive 固定启用
            var data = new[]
            {
                ("sys_user_sex", "男", "0", 1, true, "default", "男性"),
                ("sys_user_sex", "女", "1", 2, false, "primary", "女性"),
                ("sys_user_sex", "未知", "2", 3, false, "info", "未知性别"),
                ("sys_notice_type", "通知", "0", 1, true, "primary", "普通通知"),
                ("sys_notice_type", "公告", "1", 2, false, "warning", "全站公告"),
                ("sys_notice_type", "紧急", "2", 3, false, "danger", "紧急通知"),
                ("sys_user_status", "正常", "0", 1, true, "success", "正常状态"),
                ("sys_user_status", "停用", "1", 2, false, "info", "停用状态"),
                ("sys_user_status", "锁定", "2", 3, false, "danger", "锁定状态"),
                ("sys_user_status", "注销", "3", 4, false, "danger", "已注销"),
                ("sys_position_type", "管理岗", "0", 1, true, "warning", "管理类岗位"),
                ("sys_position_type", "技术岗", "1", 2, false, "primary", "技术类岗位"),
                ("sys_position_type", "职能岗", "2", 3, false, "info", "职能类岗位"),
                ("sys_education", "本科", "1", 1, true, "primary", "本科学历"),
                ("sys_education", "硕士", "2", 2, false, "success", "硕士学历"),
                ("sys_education", "博士", "3", 3, false, "warning", "博士学历"),
                ("sys_yes_no", "是", "1", 1, true, "default", "是"),
                ("sys_yes_no", "否", "0", 2, false, "info", "否"),
                ("sys_common_status", "启用", "1", 1, true, "success", "启用"),
                ("sys_common_status", "停用", "0", 2, false, "danger", "停用"),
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
    }
}