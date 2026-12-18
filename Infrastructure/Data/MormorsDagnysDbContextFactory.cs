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

        options.UseNpgsql("Npsql");

        return new MormorsDagnysDbContext(options.Options);
    }
}
