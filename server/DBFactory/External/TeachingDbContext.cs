using Common.Enums;
using Microsoft.EntityFrameworkCore;

namespace DBFactory.External
{
    public class TeachingDbContext : BaseExternalDbContext
    {
        public TeachingDbContext(DBType dbType, string connectionString) : base(dbType, connectionString)
        {
        }

        // TODO: Add Teaching System DbSets here
        // public DbSet<Student> Students { get; set; }
    }
}
