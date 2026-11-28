using Lab.Orders.Domain.Contracts;
using Lab.Orders.Domain.Entities;
using Lab.Orders.Domain.ValueObjects;

namespace Lab.Orders.Domain.Events.Product;

public class ProductRegistered(Lab.Orders.Domain.Entities.Product entity) : Event<Guid>(entity)
{
    public override string Key => "PRODUCT_REGISTERED";

    public string Sku { get; } = entity.Sku.Value;

    public string ProductName { get; } = entity.ProductName.Value;

    public decimal StockQuantity { get; } = entity.StockQuantity;

    public decimal CostPrice { get; } = entity.CostPrice;

    public decimal SalePrice { get; } = entity.SalePrice;

    public new DateTimeOffset UpdatedAt { get; } = entity.UpdatedAt;
}