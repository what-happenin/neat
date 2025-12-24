using System.Threading.Tasks;

namespace DBFactory.Seeders
{
    public interface IDataSeeder
    {
        Task SeedAsync();
    }
}
