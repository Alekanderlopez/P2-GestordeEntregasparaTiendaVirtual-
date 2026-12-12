using Gestordeentrega.Application.Contract;
using Gestordeentrega.Application.Dtos.Order;
using Gestordeentrega.Domain.Entities;
using Gestordeentrega.Infrastructure.Interfaces;

namespace Gestordeentrega.Application.Service;

public class OrderService(IOrderRepository orderRepository, ICustomerRepository customerRepository) : IOrderService
{
    private static OrderDto Map(Order e) => new()
    {
        Id = e.Id, Product = e.Product, Status = e.Status, OrderDate = e.OrderDate, CustomerId = e.CustomerId
    };

    public async Task<List<OrderDto>> GetAllAsync() =>
        (await orderRepository.GetAllAsync()).Select(Map).ToList();

    public async Task<List<OrderDto>> GetAllAsync(string status) =>
        (await orderRepository.GetAllAsync(status)).Select(Map).ToList();

    public async Task<OrderDto?> GetByIdAsync(int id) =>
        await orderRepository.GetByIdAsync(id) is { } e ? Map(e) : null;

    public async Task<OrderDto> CreateAsync(OrderCreateDto d)
    {
        await Validate(new OrderUpdateDto { Product = d.Product, Status = d.Status, OrderDate = d.OrderDate, CustomerId = d.CustomerId });
        var e = new Order();
        e.Product = d.Product;
        e.Status = d.Status;
        e.OrderDate = d.OrderDate;
        e.CustomerId = d.CustomerId;
        return Map(await orderRepository.AddAsync(e));
    }

    public async Task<bool> UpdateAsync(int id, OrderUpdateDto d)
    {
        var e = await orderRepository.GetByIdAsync(id);
        if (e is null) return false;
        await Validate(d);
        e.Product = d.Product;
        e.Status = d.Status;
        e.OrderDate = d.OrderDate;
        e.CustomerId = d.CustomerId;
        await orderRepository.UpdateAsync(e);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (await orderRepository.GetByIdAsync(id) is null) return false;
        await orderRepository.DeleteAsync(id);
        return true;
    }

    private async Task Validate(OrderUpdateDto d)
    {
        if (string.IsNullOrWhiteSpace(d.Product)) throw new ArgumentException("El campo Product es obligatorio.");
        if (string.IsNullOrWhiteSpace(d.Status)) throw new ArgumentException("El campo Status es obligatorio.");
        if (await customerRepository.GetByIdAsync(d.CustomerId) is null) throw new ArgumentException("No existe Customer con Id " + d.CustomerId);
        await Task.CompletedTask;
    }
}
