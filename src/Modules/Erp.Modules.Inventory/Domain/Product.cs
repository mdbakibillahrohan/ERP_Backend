using System;
using Erp.Shared.Core.Domain;

namespace Erp.Modules.Inventory.Domain;

public class Product : AggregateRoot
{
    private Product(Guid id, string name, string sku, decimal price, int quantity, DateTime createdAt)
        : base(id)
    {
        Name = name;
        Sku = sku;
        Price = price;
        Quantity = quantity;
        CreatedAt = createdAt;
    }

    // Needed for Dapper/ORM deserialization
    private Product() { }

    public string Name { get; private set; } = string.Empty;
    public string Sku { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int Quantity { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public static Product Create(string name, string sku, decimal price, int quantity)
    {
        return new Product(
            Guid.NewGuid(),
            name,
            sku,
            price,
            quantity,
            DateTime.UtcNow
        );
    }
}
