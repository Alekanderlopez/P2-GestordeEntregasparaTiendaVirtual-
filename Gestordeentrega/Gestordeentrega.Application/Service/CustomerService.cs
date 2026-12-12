using Gestordeentrega.Application.Contract;
using Gestordeentrega.Application.Dtos.Customer;
using Gestordeentrega.Domain.Entities;
using Gestordeentrega.Infrastructure.Interfaces;

namespace Gestordeentrega.Application.Service;

public class CustomerService(ICustomerRepository customerRepository) : ICustomerService
{
    private static CustomerDto Map(Customer e) => new()
    {
        Id = e.Id, Name = e.Name, Phone = e.Phone, Email = e.Email
    };

    public async Task<List<CustomerDto>> GetAllAsync() =>
        (await customerRepository.GetAllAsync()).Select(Map).ToList();

    public async Task<CustomerDto?> GetByIdAsync(int id) =>
        await customerRepository.GetByIdAsync(id) is { } e ? Map(e) : null;

    public async Task<CustomerDto> CreateAsync(CustomerCreateDto d)
    {
        await Validate(new CustomerUpdateDto { Name = d.Name, Phone = d.Phone, Email = d.Email });
        var e = new Customer();
        e.Name = d.Name;
        e.Phone = d.Phone;
        e.Email = d.Email;
        return Map(await customerRepository.AddAsync(e));
    }

    public async Task<bool> UpdateAsync(int id, CustomerUpdateDto d)
    {
        var e = await customerRepository.GetByIdAsync(id);
        if (e is null) return false;
        await Validate(d);
        e.Name = d.Name;
        e.Phone = d.Phone;
        e.Email = d.Email;
        await customerRepository.UpdateAsync(e);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (await customerRepository.GetByIdAsync(id) is null) return false;
        await customerRepository.DeleteAsync(id);
        return true;
    }

    private async Task Validate(CustomerUpdateDto d)
    {
        if (string.IsNullOrWhiteSpace(d.Name)) throw new ArgumentException("El campo Name es obligatorio.");
        if (string.IsNullOrWhiteSpace(d.Phone)) throw new ArgumentException("El campo Phone es obligatorio.");
        if (string.IsNullOrWhiteSpace(d.Email)) throw new ArgumentException("El campo Email es obligatorio.");
        await Task.CompletedTask;
    }
}
