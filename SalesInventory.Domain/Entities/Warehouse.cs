using System;
using System.Collections.Generic;

namespace SalesInventory.Domain.Entities;

public class Warehouse
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string? Address { get; set; }

    public ICollection<WarehouseStock> WarehouseStocks { get; set; }
        = new List<WarehouseStock>();
}