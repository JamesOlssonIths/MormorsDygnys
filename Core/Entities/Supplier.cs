using System;

namespace Core.Entities;

public class Supplier : BaseEntity
{
    public required string Name { get; set; }
    public required string ContactInformation { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public int AddressId { get; set; }
}
