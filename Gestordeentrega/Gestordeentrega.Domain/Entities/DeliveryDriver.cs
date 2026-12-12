using Gestordeentrega.Domain.Core;

namespace Gestordeentrega.Domain.Entities;

public class DeliveryDriver : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    public DeliveryDriver() { }

    public DeliveryDriver(string name, string phone)
    {
        Name = name;
        Phone = phone;
    }

    public override string Describe() => $"Repartidor #{Id}: {Name} ({Phone})";
}