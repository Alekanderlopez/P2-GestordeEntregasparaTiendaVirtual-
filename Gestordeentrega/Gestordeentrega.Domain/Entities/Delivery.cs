using Gestordeentrega.Domain.Core;

namespace Gestordeentrega.Domain.Entities;

public class Delivery : BaseEntity
{
    public string Address { get; set; } = string.Empty;
    public DateTime DeliveryDate { get; set; }
    public int OrderId { get; set; }
    public int DeliveryDriverId { get; set; }

    public Delivery() { }

    public Delivery(string address, DateTime deliveryDate, int orderId, int deliveryDriverId)
    {
        Address = address;
        DeliveryDate = deliveryDate;
        OrderId = orderId;
        DeliveryDriverId = deliveryDriverId;
    }

    public override string Describe() => $"Entrega #{Id}: {Address} ({DeliveryDate:yyyy-MM-dd})";
}