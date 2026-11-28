using Lab.Orders.Domain.Contracts;
using Lab.Orders.Domain.Exceptions;

namespace Lab.Orders.Domain.ValueObjects;

public class Sku : ValueObject<Sku>
{
    public string Value { get; }

    public Sku(string value)
    {
        DomainNullException.ThrowIfNull(value);

        Value = value.Trim();
        Validate();
    }

    protected override string ErrorCode() => "INVALID_SKU";

    protected override void Validate()
    {
        ClearErrors();

        if (string.IsNullOrEmpty(Value))
        {
            AddError("SKU is required and must not be empty.");
        }
    }

    public override string ToString() => Value;

    public static bool TryParse(string value, out Sku result)
    {
        DomainNullException.ThrowIfNull(value);

        result = new Sku(value);
        return result.IsValid();
    }

    public override bool Equals(Sku? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Value.Equals(other.Value);
    }

    public override bool Equals(object? obj) => Equals(obj as Sku);

    public override int GetHashCode() =>
        (GetType().GetHashCode() * 907) + Value.GetHashCode();
}