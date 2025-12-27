using Common.Enums;

namespace DBFactory.Database
{
    public interface IDbContextFactory
    {
        AppDbContext CreateContext(WriteRoRead writeRoRead);
    }
}
