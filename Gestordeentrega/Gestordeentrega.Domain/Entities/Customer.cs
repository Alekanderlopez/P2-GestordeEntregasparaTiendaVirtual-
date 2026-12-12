using Gestordeentrega.Domain.Core;

namespace Gestordeentrega.Domain.Entities;

public class Customer : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public Customer() { }

    public Customer(string name, string phone, string email)
    {
        Name = name;
        Phone = phone;
        Email = email;
    }

    public override string Describe() => $"Cliente #{Id}: {Name} ({Phone}, {Email})";
}