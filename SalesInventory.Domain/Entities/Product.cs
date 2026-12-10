using System;
using System.Collections.Generic;

namespace SalesInventory.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }

    public string SKU { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal UnitPrice { get; set; }

    public Guid CategoryId { get; set; }

    public Guid BrandId { get; set; }

    public bool IsActive { get; set; } = true;

    public Category Category { get; set; } = null!;

    public Brand Brand { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; }
        = new List<OrderItem>();

    public ICollection<WarehouseStock> WarehouseStocks { get; set; }
        = new List<WarehouseStock>();
}