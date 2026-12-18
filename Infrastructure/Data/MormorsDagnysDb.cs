using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Data;

public class MormorsDagnysDb : DbContext
{
    public DbSet<Supplier> Supplier { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=mormorsdagnys;Username=postgres;Password=postgres");
        optionsBuilder.LogTo(System.Console.WriteLine, LogLevel.Information);
    }

}