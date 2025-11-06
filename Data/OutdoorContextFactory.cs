using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Assignment11._3_API.Data
{
    public class OutdoorGearContextFactory : IDesignTimeDbContextFactory<OutdoorGearContext>
    {
        public OutdoorGearContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<OutdoorGearContext>()
                .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=OutdoorGearDb;Trusted_Connection=True;MultipleActiveResultSets=true")
                .Options;

            return new OutdoorGearContext(options);
        }
    }
}

