using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Data;

public class MormorsDagnysDbContext : DbContext
{
    public MormorsDagnysDbContext(DbContextOptions<MormorsDagnysDbContext> options): base(options) { }
    public DbSet<Supplier> Supplier { get; set; }

    public DbSet<Ingredients> Ingredients { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.LogTo(System.Console.WriteLine, LogLevel.Information);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Supplier>().HasData(
        new Supplier { Id = 1, Name = "Bakery Supplies AB",  ContactInformation = "Anna Svensson",  Phone = "070-111 11 11", Email = "anna@bakerysupplies.se", AddressId = 1 },
        new Supplier { Id = 2, Name = "Nordic Flour Co",     ContactInformation = "Erik Lindberg",  Phone = "070-222 22 22", Email = "erik@nordicflour.se",    AddressId = 2 },
        new Supplier { Id = 3, Name = "Sweet Sugar HB",      ContactInformation = "Maria Olsson",   Phone = "070-333 33 33", Email = "maria@sweetsugar.se",    AddressId = 3 },
        new Supplier { Id = 4, Name = "Dairy Fresh AB",      ContactInformation = "Johan Berg",     Phone = "070-444 44 44", Email = "johan@dairyfresh.se",    AddressId = 4 },
        new Supplier { Id = 5, Name = "Berry Farm Sverige",  ContactInformation = "Lena Nilsson",   Phone = "070-555 55 55", Email = "lena@berryfarm.se",      AddressId = 5 }
        );

        modelBuilder.Entity<Ingredients>()
        .HasOne(c => c.Supplier)
        .WithMany(s => s.Ingredients)
        .HasForeignKey(i => i.SupplierId);
    }


}