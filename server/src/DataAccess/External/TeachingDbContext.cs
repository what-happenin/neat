using Core.Enums;

namespace DataAccess.External
{
    public class TeachingDbContext : BaseExternalDbContext
    {
        public TeachingDbContext(DBType dbType, string connectionString) : base(dbType, connectionString)
        {
        }

        // public DbSet<Student> Students { get; set; }
    }
}
