using Lab.Orders.Domain.Contracts;
using Lab.Orders.Domain.Entities;
using Lab.Orders.Domain.ValueObjects;

namespace Lab.Orders.Domain.ValueObjects;

public class OrderItem : ValueObject<OrderItem>
{
    public Product Product { get; }

    public int Quantity { get; private set; }

    public OrderItem(Product product, int quantity)
    {
        Product = product;
        Quantity = quantity;

        Validate();
    }

    protected override string ErrorCode() => "INVALID_ORDER_ITEM";

    protected override void Validate()
    {
        ClearErrors();

        if (Product is null)
        {
            AddError("Product is required.");
            return;
        }

        if (Quantity <= 0)
        {
            AddError("Quantity must be greater than zero.");
            return;
        }

        if (Quantity > Product.StockQuantity)
        {
            AddError("Quantity cannot exceed product stock quantity.");
        }
    }

    public override bool Equals(OrderItem? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Product.Equals(other.Product) && Quantity == other.Quantity;
    }

    public override bool Equals(object? obj) => Equals(obj as OrderItem);

    public override int GetHashCode() =>
        (GetType().GetHashCode() * 907) + Product.GetHashCode() * 31 + Quantity.GetHashCode();

    public override string ToString() => $"Product: {Product.Sku.Value}, Quantity: {Quantity}";
}