using Domain.Entities.System;
using Domain.Dtos.Manager;
using System.Linq;

namespace DataAccess.Extensions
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
                var kw = searchParam.Keyword.Trim().ToLower();
                query = query.Where(x => (x.Name != null && x.Name.ToLower().Contains(kw)) 
                                      || (x.Title != null && x.Title.ToLower().Contains(kw)));
            }

            return query;
        }
    }
}
