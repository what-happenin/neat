namespace DataAccess.Extensions
{
    public static class QueryableExtensions
    {
        /// <summary>
        /// 过滤已删除的数据（软删除）
        /// </summary>
        public static IQueryable<T> WhereNotDeleted<T>(this IQueryable<T> query) where T : class, ISoftDeletable
        {
            return query.Where(static x => !x.IsDeleted);
        }





    }
}
