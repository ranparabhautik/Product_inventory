using Microsoft.EntityFrameworkCore;
using Product_Inventory.Models.Entities;

namespace Product_Inventory.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options):DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
    public DbSet<Product> Products { get; set; }
    public DbSet<Orders> Orders { get; set; }
    public DbSet<Reservation> Reservations { get; set; }

}
