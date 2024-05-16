using Microsoft.EntityFrameworkCore;
using inventory.core.Models;

namespace inventory.services
{
    public class AppDBContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(connectionString: AppSettings.Settings().DatabaseConfiguration.ConnectionString);
        }
       public DbSet<User> Users { get; set; } 
       public DbSet<Store> Stores { get; set; }
       public DbSet<Unit> Units { get; set; }
       public DbSet<Category> Categories { get; set; }
       public DbSet<ItemUnit> ItemUnits { get; set; }
       public DbSet<Item> Items { get; set; }
       public DbSet<Price> Prices { get; set; }
       public DbSet<PriceName> PriceNames { get; set; }
       public DbSet<ItemColor> ItemColors { get; set; }
       public DbSet<ItemSize> ItemSizes { get; set; }
       public DbSet<Company> Companies { get; set; }
       public DbSet<Origin> Origins { get; set; }

        public async Task Migrate()
        {
            using (var _db = new AppDBContext())
            {

                await _db.Database.MigrateAsync();
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Unit>().
                HasMany(n => n.ItemUnits).
                WithOne(unt => unt.Unit).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
