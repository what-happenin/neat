using Model.Entities.System;
using Model.Dtos.Manager;
using System.Linq;

namespace DBFactory.Extensions
{
    public static class ManagerRoleExtensions
    {
        public static IQueryable<ApplicationRole> ApplyFilters(this IQueryable<ApplicationRole> query, ManagerRoleParameter? searchParam)
        {
            if (searchParam == null) return query;

            if (searchParam.IsActive.HasValue)
            {
                query = query.Where(x => x.IsActive == searchParam.IsActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword.Trim();
                query = query.Where(x => (x.Name != null && x.Name.Contains(kw)) 
                                      || (x.Title != null && x.Title.Contains(kw)));
            }

            return query;
        }
    }
}
