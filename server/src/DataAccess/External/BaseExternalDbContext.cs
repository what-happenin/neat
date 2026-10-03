using Core.Enums;
using Microsoft.EntityFrameworkCore;
using DataAccess.Abstractions;
using System.Reflection;

namespace DataAccess.External
{
    public abstract class BaseExternalDbContext : DbContext, IDataPermissionContext
    {
        private readonly DBType _dbType;
        private readonly string _connectionString;

        #region 数据权限上下文属性
        public int CurrentUserId { get; set; }
        public bool IsSuperAdmin { get; set; }
        public string? CurrentUserName { get; set; }
        public List<string>? CurrentRoles { get; set; } = new();
        public List<string>? CurrentRoleClaims { get; set; } = new();
        public long? CurrentOrgId { get; set; }
        public List<long> AllowedOrgIds { get; set; } = new();
        public bool BypassQueryFilters { get; set; }
        public DataScopeMode ScopeMode { get; set; } = DataScopeMode.Self;
        #endregion

        protected BaseExternalDbContext(DBType dbType, string connectionString)
        {
            _dbType = dbType;
            _connectionString = connectionString;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured)
            {
                return;
            }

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
                    optionsBuilder.UseSqlServer(_connectionString, static o => o.UseCompatibilityLevel(120));
                    break;
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            ConfigureDataScopeFilters(modelBuilder);
        }

        #region 数据权限过滤器配置
        private void ConfigureDataScopeFilters(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(IDataScoped).IsAssignableFrom(entityType.ClrType))
                {
                    var method = typeof(BaseExternalDbContext)
                        .GetMethod(nameof(SetDataScopeFilter), BindingFlags.NonPublic | BindingFlags.Instance)
                        .MakeGenericMethod(entityType.ClrType);
                    method.Invoke(this, new object[] { modelBuilder });
                }
            }
        }

        private void SetDataScopeFilter<TEntity>(ModelBuilder modelBuilder) where TEntity : class, IDataScoped
        {
            modelBuilder.Entity<TEntity>().HasQueryFilter(e =>
                BypassQueryFilters
                || IsSuperAdmin
                || ScopeMode == DataScopeMode.All
                || (ScopeMode == DataScopeMode.Self && e.CreateId == CurrentUserId)
                || (
                    (ScopeMode == DataScopeMode.OrgOnly || ScopeMode == DataScopeMode.OrgAndChild || ScopeMode == DataScopeMode.Custom)
                    && e.OrgId.HasValue
                    && AllowedOrgIds.Contains(e.OrgId.Value)
                   )
            );
        }
        #endregion
    }
}
