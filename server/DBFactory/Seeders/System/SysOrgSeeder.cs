using DBFactory.Database;
using Microsoft.EntityFrameworkCore;
using Model.Entities.System;
using Model.Enums.System;

namespace DBFactory.Seeders.System
{
    public class SysOrgSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 2; // Run after JsonDataSeeder (Order 1)
        public string Environment => "All";

        public async Task SeedAsync()
        {
            if (await _context.Set<SysOrg>().AnyAsync())
            {
                return;
            }

            var orgs = new List<SysOrg>();

            // --- A. Education ---
            
            // 1. Neat 示范实验小学
            var school1 = Create(100, "Neat 示范实验小学", "SCH001", null, OrgType.School);
            orgs.Add(school1);

            var s1_grade1 = Create(110, "一年级", "SCH001_G1", 100, OrgType.Department);
            orgs.Add(s1_grade1);

            orgs.Add(Create(111, "一年级1班", "SCH001_G1_C1", 110, OrgType.Class));
            orgs.Add(Create(112, "一年级2班", "SCH001_G1_C2", 110, OrgType.Class));

            // 2. 未来科技大学
            var school2 = Create(200, "未来科技大学", "SCH002", null, OrgType.School);
            orgs.Add(school2);
            
            orgs.Add(Create(201, "电气1班", "SCH002_C1", 200, OrgType.Class));
            orgs.Add(Create(202, "电气2班", "SCH002_C2", 200, OrgType.Class));

            // 3. 光明职业技术学院
            var school3 = Create(300, "光明职业技术学院", "SCH003", null, OrgType.School);
            orgs.Add(school3);

            var s3_dept1 = Create(310, "计算机系", "SCH003_D1", 300, OrgType.Department);
            orgs.Add(s3_dept1);

            orgs.Add(Create(311, "软件1班", "SCH003_D1_C1", 310, OrgType.Class));
            orgs.Add(Create(312, "软件2班", "SCH003_D1_C2", 310, OrgType.Class));

            // --- B. Enterprise ---

            // 1. 简序科技
            var comp1 = Create(1000, "简序科技", "COMP001", null, OrgType.Company);
            orgs.Add(comp1);

            orgs.Add(Create(1010, "总经办", "COMP001_GM", 1000, OrgType.Department));

            var comp1_tech = Create(1020, "技术中心", "COMP001_TECH", 1000, OrgType.Department);
            orgs.Add(comp1_tech);
            orgs.Add(Create(1021, "研发部", "COMP001_DEV", 1020, OrgType.Department));
            orgs.Add(Create(1022, "测试部", "COMP001_QA", 1020, OrgType.Department));

            var comp1_market = Create(1030, "营销中心", "COMP001_MKT", 1000, OrgType.Department);
            orgs.Add(comp1_market);

            var comp1_east = Create(1031, "华东大区", "COMP001_EAST", 1030, OrgType.Department);
            orgs.Add(comp1_east);
            orgs.Add(Create(10311, "杭州分部", "COMP001_HZ", 1031, OrgType.Department));
            orgs.Add(Create(10312, "宁波分部", "COMP001_NB", 1031, OrgType.Department));

            var comp1_north = Create(1032, "北方大区", "COMP001_NORTH", 1030, OrgType.Department);
            orgs.Add(comp1_north);
            orgs.Add(Create(10321, "东北办事处", "COMP001_NE", 1032, OrgType.Department));

            var dict = orgs.ToDictionary(x => x.Id);

            string EnsurePath(SysOrg org)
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

            foreach (var org in orgs)
            {
                EnsurePath(org);
            }

            // Insert with Identity Insert
            await SeedHelper.InsertWithIdentityAsync(_context, orgs);
        }

        private SysOrg Create(long id, string name, string code, long? parentId, OrgType type)
        {
            // Path calculation is simplified here. In real app, use TreeHelper.
            // Assuming standard seed data, we can construct it if needed, or leave it empty and let logic fix it later.
            // But for materialized path queries to work, we should populate it.
            // Logic: parentPath + id + ","
            
            // Note: Since we are creating in order, we can't easily lookup parent path without a dictionary or DB query.
            // For simplicity in seeding, I'll omit Path calculation logic here as it requires state.
            // BUT, if the app relies on Path, this is bad.
            // I'll assume for now that Path will be updated by a maintenance task or I can hardcode it for these specific items if crucial.
            // Given the requirement for "Materialized Path", I should ideally fill it.
            // I'll try to do a simple lookup since I have the list in memory? No, I'm building it.
            
            // Let's rely on a helper if I had one, but I don't want to overcomplicate.
            // I'll set Path to empty for now. Or better: run a "FixPath" routine after insert?
            // Or just hardcode since I know the IDs.
            
            return new SysOrg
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
