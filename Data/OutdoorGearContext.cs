using Assignment11._3_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment11._3_API.Data
{
    public class OutdoorGearContext : DbContext
    {
        public DbSet<OutdoorGear> OutdoorGears { get; set; }
        
        public OutdoorGearContext(DbContextOptions<OutdoorGearContext> options)
            : base(options)
        {
            //Database.EnsureCreated();
        }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OutdoorGear>().HasData(GetGear());
            base.OnModelCreating(modelBuilder);
        }
        private OutdoorGear[] GetGear()
        {
            return new OutdoorGear[]
            {
                new OutdoorGear
                {
                    Id = Guid.NewGuid(),
                    Name = "Mountain Tent",
                    Type = GearType.Shelter,
                    Quantity = 2,
                    Season = SeasonType.All,
                    Condition = ConditionType.Good,
                    IsDurable = true,
                    Price = 299.99m,
                    WeightInPounds = 5.5,
                    Notes = "Lightweight and waterproof tent suitable for all seasons.",
                    PurchaseYear = 2022,
                    SerialNumber = "MT20220515"
                }
            };
        }
    }
}
