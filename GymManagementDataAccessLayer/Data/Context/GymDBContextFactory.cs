using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GymManagementDataAccessLayer.Data.Context;

public class GymDBContextFactory : IDesignTimeDbContextFactory<GymDBContext>
{
    public GymDBContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<GymDBContext>();
        optionsBuilder.UseSqlServer(
            "Server=localhost\\MSSQLSERVER01;Database=GymManagment;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;");

        return new GymDBContext(optionsBuilder.Options);
    }
}
