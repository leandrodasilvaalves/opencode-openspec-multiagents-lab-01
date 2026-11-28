using Lab.Orders.Domain.Contracts;
using Lab.Orders.Domain.Exceptions;
using Lab.Orders.Domain.ValueObjects;

namespace Lab.Orders.Domain.Entities;

public class Order : Entity
{
    public Customer Customer { get; private set; } = null!;

    private List<OrderItem> _orderItems = [];

    public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();

    public decimal Discount { get; private set; }

    public decimal Total => CalculateTotal();

    protected Order() : base() { }

    protected override string ErrorCode() => "ORDER";

    public void SetCustomer(Customer customer)
    {
        Customer = customer;
        Validate();
    }

    public void AddItem(OrderItem item)
    {
        DomainNullException.ThrowIfNull(item);

        var existing = _orderItems.FirstOrDefault(x => x.Product.Equals(item.Product));

        if (existing is not null)
        {
            _orderItems.Remove(existing);
            _orderItems.Add(new OrderItem(existing.Product, existing.Quantity + item.Quantity));
        }
        else
        {
            _orderItems.Add(item);
        }

        Validate();
    }

    public void RemoveItem(Product product)
    {
        DomainNullException.ThrowIfNull(product);

        var item = _orderItems.FirstOrDefault(x => x.Product.Equals(product));

        if (item is not null)
        {
            _orderItems.Remove(item);
        }

        Validate();
    }

    public void ApplyDiscount(decimal discount)
    {
        Discount = discount;

        Validate();
    }

    protected override void ValidateRules()
    {
        if (Customer is null)
        {
            AddError("Customer is required.");
        }

        if (_orderItems.Count == 0)
        {
            AddError("Order must have at least one item.");
        }

        if (Discount < 0)
        {
            AddError("Discount cannot be negative.");
        }

        if (Discount > 0 && Total - Discount < 0)
        {
            AddError("Discount cannot make total negative.");
        }
    }

    private decimal CalculateTotal()
    {
        var subtotal = _orderItems.Sum(x => x.Product.SalePrice * x.Quantity);

        return Discount > 0 ? subtotal - Discount : subtotal;
    }
}