using System;
using Core.Entities;
using Infrasturcture.Interface;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repo;

public class SupplierRepo(MormorsDagnysDbContext context) : ISupplierRepo
{
    private readonly MormorsDagnysDbContext _context = context;

    public async Task<List<Supplier>> ListAllAsync()
    {
        return await _context.Supplier.ToListAsync();
    }
}
