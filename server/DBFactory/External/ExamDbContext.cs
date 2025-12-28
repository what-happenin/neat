using Common.Enums;
using Microsoft.EntityFrameworkCore;

namespace DBFactory.External
{
    public class ExamDbContext : BaseExternalDbContext
    {
        public ExamDbContext(DBType dbType, string connectionString) : base(dbType, connectionString)
        {
        }

        // TODO: Add Exam System DbSets here
        // public DbSet<ExamPaper> ExamPapers { get; set; }
    }
}
