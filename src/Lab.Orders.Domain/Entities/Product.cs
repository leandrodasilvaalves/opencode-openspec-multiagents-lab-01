using Lab.Orders.Domain.Contracts;
using Lab.Orders.Domain.Commands.Product;
using Lab.Orders.Domain.Events.Product;
using Lab.Orders.Domain.Exceptions;
using Lab.Orders.Domain.ValueObjects;

namespace Lab.Orders.Domain.Entities;

public class Product : Entity
{
    public Sku Sku { get; private set; } = null!;

    public ProductName ProductName { get; private set; } = null!;

    public decimal StockQuantity { get; private set; }

    public decimal CostPrice { get; private set; }

    public decimal SalePrice { get; private set; }

    protected Product() : base() { }

    public void Register(IRegisterProduct command)
    {
        DomainNullException.ThrowIfNull(command);

        Sku = new Sku(command.Sku);
        ProductName = new ProductName(command.ProductName);
        StockQuantity = command.StockQuantity;
        CostPrice = command.CostPrice;
        SalePrice = command.SalePrice;
        UpdatedAt = DateTimeOffset.UtcNow;

        Validate();  // Base class: calls ValidateRules(), throws DomainRuleException if invalid

        AddEvent(new ProductRegistered(this));
    }

    public void Apply(ProductRegistered @event)
    {
        Sku = new Sku(@event.Sku);
        ProductName = new ProductName(@event.ProductName);
        StockQuantity = @event.StockQuantity;
        CostPrice = @event.CostPrice;
        SalePrice = @event.SalePrice;
        UpdatedAt = @event.UpdatedAt;
    }

    protected override void ValidateRules()
    {
        if (SalePrice < CostPrice)
        {
            AddError("Sale price must be greater than or equal to cost price.");
        }
    }

    protected override string ErrorCode() => "PRODUCT";
}