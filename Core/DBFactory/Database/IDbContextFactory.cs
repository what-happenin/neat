using Common.Emums;

namespace DBFactory.Database
{
    public interface IDbContextFactory
    {
        AppDbContext CreateContext(WriteRoRead writeRoRead);
    }
}
