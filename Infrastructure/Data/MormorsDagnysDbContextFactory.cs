using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Data;

public class MormorsDagnysDbContextFactory : IDesignTimeDbContextFactory<MormorsDagnysDbContext>
{
    public MormorsDagnysDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<MormorsDagnysDbContext>();

        options.UseNpgsql("Host=localhost;Port=5432;Database=mormorsdagnys;Username=postgres;Password=postgres");

        return new MormorsDagnysDbContext(options.Options);
    }
}
