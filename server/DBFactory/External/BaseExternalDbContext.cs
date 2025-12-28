using Common.Enums;
using Microsoft.EntityFrameworkCore;

namespace DBFactory.External
{
    public abstract class BaseExternalDbContext : DbContext
    {
        private readonly DBType _dbType;
        private readonly string _connectionString;

        protected BaseExternalDbContext(DBType dbType, string connectionString)
        {
            _dbType = dbType;
            _connectionString = connectionString;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured) return;

            switch (_dbType)
            {
                case DBType.MySql:
                    // Requires Pomelo.EntityFrameworkCore.MySql
                    optionsBuilder.UseMySql(_connectionString, ServerVersion.AutoDetect(_connectionString));
                    break;
                case DBType.Oracle:
                    // Requires Oracle.EntityFrameworkCore
                    optionsBuilder.UseOracle(_connectionString);
                    break;
                case DBType.SqlServer:
                default:
                    // SQL Server 2012+ compatibility
                    optionsBuilder.UseSqlServer(_connectionString, o => o.UseCompatibilityLevel(120));
                    break;
            }
        }
    }
}
