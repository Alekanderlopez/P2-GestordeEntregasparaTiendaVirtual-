using Gestordeentrega.Application.Contract;
using Gestordeentrega.Application.Dtos.DeliveryDriver;
using Gestordeentrega.Domain.Entities;
using Gestordeentrega.Infrastructure.Interfaces;

namespace Gestordeentrega.Application.Service;

public class DeliveryDriverService(IDeliveryDriverRepository deliveryDriverRepository) : IDeliveryDriverService
{
    private static DeliveryDriverDto Map(DeliveryDriver e) => new()
    {
        Id = e.Id, Name = e.Name, Phone = e.Phone
    };

    public async Task<List<DeliveryDriverDto>> GetAllAsync() =>
        (await deliveryDriverRepository.GetAllAsync()).Select(Map).ToList();

    public async Task<DeliveryDriverDto?> GetByIdAsync(int id) =>
        await deliveryDriverRepository.GetByIdAsync(id) is { } e ? Map(e) : null;

    public async Task<DeliveryDriverDto> CreateAsync(DeliveryDriverCreateDto d)
    {
        await Validate(new DeliveryDriverUpdateDto { Name = d.Name, Phone = d.Phone });
        var e = new DeliveryDriver();
        e.Name = d.Name;
        e.Phone = d.Phone;
        return Map(await deliveryDriverRepository.AddAsync(e));
    }

    public async Task<bool> UpdateAsync(int id, DeliveryDriverUpdateDto d)
    {
        var e = await deliveryDriverRepository.GetByIdAsync(id);
        if (e is null) return false;
        await Validate(d);
        e.Name = d.Name;
        e.Phone = d.Phone;
        await deliveryDriverRepository.UpdateAsync(e);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (await deliveryDriverRepository.GetByIdAsync(id) is null) return false;
        await deliveryDriverRepository.DeleteAsync(id);
        return true;
    }

    private async Task Validate(DeliveryDriverUpdateDto d)
    {
        if (string.IsNullOrWhiteSpace(d.Name)) throw new ArgumentException("El campo Name es obligatorio.");
        if (string.IsNullOrWhiteSpace(d.Phone)) throw new ArgumentException("El campo Phone es obligatorio.");
        await Task.CompletedTask;
    }
}
