using System;

namespace Core.Entities;

public class Ingredients : BaseEntity
{
    public required string ItemNumber { get; set; }
    public required string  Name { get; set; }
    public Decimal PricePerKg {get; set; }
    public int SupplierId { get; set; }

    public Supplier? Supplier { get; set; }


}
