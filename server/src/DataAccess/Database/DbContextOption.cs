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
        /// 数据库默认连接字符串（主库，读写共用）
        /// </summary>
        /// <remarks>
        /// 当前阶段为单库部署，读写都走这一个默认（主）连接，故取名为 DefaultConnection 而非 WriteConnection，
        /// 避免“只能写”的误导。未来如需读写分离（多实例/读库从库），再扩展读库连接列表与连接策略（IConnectionStrategy），
        /// 本字段保持为主库（写）连接语义不变，读写分离时 AppDbContext 按其需求另建读库连接。
        /// </remarks>
        public string DefaultConnection { get; set; } = string.Empty;
    }
}

