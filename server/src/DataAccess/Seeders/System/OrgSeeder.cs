using DataAccess.Database;
using Microsoft.EntityFrameworkCore;
using Domain.Enums.System;

namespace DataAccess.Seeders.System
{
    public class OrgSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 2; // Run after JsonDataSeeder (Order 1)
        public string Environment => "All";

        public async Task SeedAsync()
        {
            // 幂等补缺：按 Code 判断，已存在跳过、缺失插入（保留既有组织与 ID，不重建、不影响外键引用）
            var existingCodes = await _context.Set<OrgUnit>()
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Select(x => x.Code)
                .ToListAsync();

            var orgs = new List<OrgUnit>
            {
                Create(1000, "示例集团", "ROOT", null, OrgType.Company),

                // 技术线
                Create(1100, "技术中心", "RD_CENTER", 1000, OrgType.Department),
                Create(1110, "平台研发组", "RD_PLATFORM", 1100, OrgType.Department),
                Create(1120, "质量保障组", "QA_CENTER", 1100, OrgType.Department),
                Create(1130, "运维部", "OPS_DEPT", 1100, OrgType.Department),

                // 运营线
                Create(1200, "运营中心", "OPS_CENTER", 1000, OrgType.Department),
                Create(1210, "技术支持组", "SUPPORT_CENTER", 1200, OrgType.Department),
                Create(1220, "市场部", "MARKET_DEPT", 1200, OrgType.Department),
                Create(1230, "销售部", "SALES_DEPT", 1200, OrgType.Department),

                // 职能线
                Create(1400, "财务部", "FIN_DEPT", 1000, OrgType.Department),
                Create(1500, "人事行政部", "HR_DEPT", 1000, OrgType.Department),

                Create(1300, "沙盒环境", "SANDBOX_ENV", 1000, OrgType.Department)
            };

            // 仅保留缺失的组织（按 Code 判断，已存在跳过）
            var missingOrgs = orgs
                .Where(o => !existingCodes.Contains(o.Code, StringComparer.OrdinalIgnoreCase))
                .ToList();

            // 缺失组织的父级可能也是缺失项（如新增部门挂在既有中心下），重新构建完整字典用于路径计算
            var dict = orgs.ToDictionary(x => x.Id);

            string EnsurePath(OrgUnit org)
            {
                if (!string.IsNullOrEmpty(org.Path))
                {
                    return org.Path;
                }

                if (!org.ParentId.HasValue)
                {
                    org.Level = 1;
                    org.Path = $",{org.Id},";
                    return org.Path;
                }

                if (!dict.TryGetValue(org.ParentId.Value, out var parent))
                {
                    org.Level = 1;
                    org.Path = $",{org.Id},";
                    return org.Path;
                }

                var parentPath = EnsurePath(parent);
                org.Level = parent.Level + 1;
                org.Path = $"{parentPath}{org.Id},";
                return org.Path;
            }

            foreach (var org in missingOrgs)
            {
                EnsurePath(org);
            }

            // Insert with Identity Insert（仅缺失项）
            await SeedHelper.InsertWithIdentityAsync(_context, missingOrgs);
        }

        private OrgUnit Create(long id, string name, string code, long? parentId, OrgType type)
        {
            return new OrgUnit
            {
                Id = id,
                Name = name,
                Code = code,
                ParentId = parentId,
                Type = type,
                IsActive = true,
                SortOrder = (int)id, // Simple sort
                Path = string.Empty,
                Level = 0,
                OrgId = id,
                CreateId = 1
            };
        }
    }
}

