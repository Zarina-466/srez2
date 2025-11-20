using System;
using System.Collections.Generic;

namespace srez2.Data;

public partial class Device
{
    public int Id { get; set; }

    public string SerialNumber { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int CategoryId { get; set; }

    public string Manufacturer { get; set; } = null!;

    public string Model { get; set; } = null!;

    public decimal PurchasePrice { get; set; }

    public decimal RetailPrice { get; set; }

    public string Status { get; set; } = null!;

    public string? TechnicalSpecifications { get; set; }

    public int? WarrantyMonths { get; set; }

    public DateOnly ArrivalDate { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Category Category { get; set; } = null!;
}
