using Core.Enums;

namespace DataAccess.Database
{
    public class DbContextOption
    {
        /// <summary>
        /// 数据库类型
        /// </summary>
        public DBType DBType { get; set; }
        /// <summary>
        /// 数据库连接字符串（单库主连接）
        /// </summary>
        /// <remarks>
        /// 当前阶段为单库部署，仅维护一个主连接。未来如需读写分离（多实例/读库从库），
        /// 再在此扩展读库连接列表与连接策略（IConnectionStrategy），AppDbContext 按需建读库，
        /// 本字段保持为主库写连接语义不变。
        /// </remarks>
        public string WriteConnection { get; set; } = string.Empty;
    }
}

