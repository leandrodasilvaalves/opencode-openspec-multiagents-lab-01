using Lab.Orders.Domain.Contracts;
using Lab.Orders.Domain.Exceptions;

namespace Lab.Orders.Domain.ValueObjects;

public class ProductName : ValueObject<ProductName>
{
    public string Value { get; }

    public ProductName(string value)
    {
        DomainNullException.ThrowIfNull(value);

        Value = value.Trim();
        Validate();
    }

    protected override string ErrorCode() => "INVALID_PRODUCT_NAME";

    protected override void Validate()
    {
        ClearErrors();

        if (string.IsNullOrEmpty(Value))
        {
            AddError("Product name is required and must not be empty.");
        }
    }

    public override string ToString() => Value;

    public static bool TryParse(string value, out ProductName result)
    {
        DomainNullException.ThrowIfNull(value);

        result = new ProductName(value);
        return result.IsValid();
    }

    public override bool Equals(ProductName? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Value.Equals(other.Value);
    }

    public override bool Equals(object? obj) => Equals(obj as ProductName);

    public override int GetHashCode() =>
        (GetType().GetHashCode() * 907) + Value.GetHashCode();
}