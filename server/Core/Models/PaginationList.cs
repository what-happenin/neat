using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;

namespace Core.Models
{
    /// <summary>
    /// 分页帮助类
    /// </summary>
    [SuppressMessage("Design", "CA1000:Do not declare static members on generic types",
        Justification = "泛型分页类型的静态工厂方法 Create/CreateAsync 是其唯一创建入口，语义清晰且便于链式使用。")]
    public class PaginationList<T>
    {
        /// <summary>
        /// 分页列表
        /// </summary>
        public List<T> Items { get; set; } = [];
        /// <summary>
        /// 总页数
        /// </summary>  
        public int TotalPages { get; private set; }
        /// <summary>
        /// 总记录数
        /// </summary>
        public int TotalCount { get; private set; }
        /// <summary>
        /// 是否有上一页
        /// </summary>
        public bool HasPrevious => PageIndex > 1;
        /// <summary>
        /// 是否有下一页
        /// </summary>  
        public bool HasNext => PageIndex < TotalPages;
        /// <summary>
        /// 当前页索引
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 每页记录数
        /// </summary>  
        public int PageSize { get; set; }

        /// <summary>
        /// 分页列表构造函数
        /// </summary>
        /// <param name="totalCount">总记录数</param>
        /// <param name="currentPage">当前页索引</param>
        /// <param name="pageSize">每页记录数</param>
        /// <param name="items">分页列表</param>
        public PaginationList(int totalCount, int currentPage, int pageSize, List<T> items)
        {
            PageIndex = currentPage;
            PageSize = pageSize;
            Items.AddRange(items);
            TotalCount = totalCount;
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        }
        /// <summary>
        /// 异步创建分页列表
        /// </summary>
        /// <param name="currentPage">当前页索引</param>
        /// <param name="pageSize">每页记录数</param>
        /// <param name="result">查询结果</param>
        /// <returns>分页列表</returns>
        public static async Task<PaginationList<T>> CreateAsync(int currentPage, int pageSize, IQueryable<T> result)
        {
            var totalCount = await result.CountAsync();
            var skip = (currentPage - 1) * pageSize;
            result = result.Skip(skip);
            result = result.Take(pageSize);


            var items = await result.ToListAsync();

            return new PaginationList<T>(totalCount, currentPage, pageSize, items);
        }
        /// <summary>
        /// 创建分页列表
        /// </summary>
        /// <param name="pageIndex">当前页索引</param>
        /// <param name="pageSize">每页记录数</param>
        /// <param name="totalCount">总记录数</param>
        /// <param name="result">分页列表</param>
        /// <returns>分页列表</returns>
        public static PaginationList<T> Create(int pageIndex, int pageSize, int totalCount, List<T> result)
        {
            return new PaginationList<T>(totalCount, pageIndex, pageSize, result);
        }
    }
}
