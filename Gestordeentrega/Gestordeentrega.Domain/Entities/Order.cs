using Gestordeentrega.Domain.Core;

namespace Gestordeentrega.Domain.Entities;

public class Order : BaseEntity
{
    public string Product { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public int CustomerId { get; set; }

    public Order() { }

    public Order(string product, string status, DateTime orderDate, int customerId)
    {
        Product = product;
        Status = status;
        OrderDate = orderDate;
        CustomerId = customerId;
    }

    public override string Describe() => $"Pedido #{Id}: {Product} - {Status} ({OrderDate:yyyy-MM-dd})";
}