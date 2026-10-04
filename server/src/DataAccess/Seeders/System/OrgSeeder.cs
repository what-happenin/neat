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
            // Use IgnoreQueryFilters to check if ANY data exists (including soft-deleted), to avoid PK conflicts
            if (await _context.Set<Domain.Entities.Identity.Org>().IgnoreQueryFilters().AnyAsync())
            {
                return;
            }

            var orgs = new List<Domain.Entities.Identity.Org>
            {
                Create(1000, "NEAT Platform", "NEAT_ROOT", null, OrgType.Company),
                Create(1100, "Engineering", "NEAT_ENG", 1000, OrgType.Department),
                Create(1110, "Platform Team", "NEAT_PLATFORM", 1100, OrgType.Department),
                Create(1120, "Quality Team", "NEAT_QA", 1100, OrgType.Department),
                Create(1200, "Operations", "NEAT_OPS", 1000, OrgType.Department),
                Create(1210, "Support", "NEAT_SUPPORT", 1200, OrgType.Department),
                Create(1300, "Sandbox", "NEAT_SANDBOX", 1000, OrgType.Department)
            };

            var dict = orgs.ToDictionary(x => x.Id);

            string EnsurePath(Domain.Entities.Identity.Org org)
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

        private Domain.Entities.Identity.Org Create(long id, string name, string code, long? parentId, OrgType type)
        {
            return new Domain.Entities.Identity.Org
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

