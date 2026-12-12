using Gestordeentrega.Application.Contract;
using Gestordeentrega.Application.Dtos.Delivery;
using Gestordeentrega.Domain.Entities;
using Gestordeentrega.Infrastructure.Interfaces;

namespace Gestordeentrega.Application.Service;

public class DeliveryService(IDeliveryRepository deliveryRepository, IOrderRepository orderRepository, IDeliveryDriverRepository deliveryDriverRepository) : IDeliveryService
{
    private static DeliveryDto Map(Delivery e) => new()
    {
        Id = e.Id, Address = e.Address, DeliveryDate = e.DeliveryDate, OrderId = e.OrderId, DeliveryDriverId = e.DeliveryDriverId
    };

    public async Task<List<DeliveryDto>> GetAllAsync() =>
        (await deliveryRepository.GetAllAsync()).Select(Map).ToList();

    public async Task<DeliveryDto?> GetByIdAsync(int id) =>
        await deliveryRepository.GetByIdAsync(id) is { } e ? Map(e) : null;

    public async Task<DeliveryDto> CreateAsync(DeliveryCreateDto d)
    {
        await Validate(new DeliveryUpdateDto { Address = d.Address, DeliveryDate = d.DeliveryDate, OrderId = d.OrderId, DeliveryDriverId = d.DeliveryDriverId });
        var e = new Delivery();
        e.Address = d.Address;
        e.DeliveryDate = d.DeliveryDate;
        e.OrderId = d.OrderId;
        e.DeliveryDriverId = d.DeliveryDriverId;
        return Map(await deliveryRepository.AddAsync(e));
    }

    public async Task<bool> UpdateAsync(int id, DeliveryUpdateDto d)
    {
        var e = await deliveryRepository.GetByIdAsync(id);
        if (e is null) return false;
        await Validate(d);
        e.Address = d.Address;
        e.DeliveryDate = d.DeliveryDate;
        e.OrderId = d.OrderId;
        e.DeliveryDriverId = d.DeliveryDriverId;
        await deliveryRepository.UpdateAsync(e);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (await deliveryRepository.GetByIdAsync(id) is null) return false;
        await deliveryRepository.DeleteAsync(id);
        return true;
    }

    private async Task Validate(DeliveryUpdateDto d)
    {
        if (string.IsNullOrWhiteSpace(d.Address)) throw new ArgumentException("El campo Address es obligatorio.");
        if (await orderRepository.GetByIdAsync(d.OrderId) is null) throw new ArgumentException("No existe Order con Id " + d.OrderId);
        if (await deliveryDriverRepository.GetByIdAsync(d.DeliveryDriverId) is null) throw new ArgumentException("No existe DeliveryDriver con Id " + d.DeliveryDriverId);
        await Task.CompletedTask;
    }
}
