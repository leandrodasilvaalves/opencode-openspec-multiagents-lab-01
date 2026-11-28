namespace Lab.Orders.Domain.Commands.Product;

public interface IRegisterProduct
{
    string Sku { get; }
    string ProductName { get; }
    decimal StockQuantity { get; }
    decimal CostPrice { get; }
    decimal SalePrice { get; }
}