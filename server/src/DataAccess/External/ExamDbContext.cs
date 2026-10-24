using Core.Enums;

namespace DataAccess.External
{
    public class ExamDbContext : BaseExternalDbContext
    {
        public ExamDbContext(DBType dbType, string connectionString) : base(dbType, connectionString)
        {
        }

        // public DbSet<ExamPaper> ExamPapers { get; set; }
    }
}
