using Gestordeentrega.Domain.Entities;
using Gestordeentrega.Domain.Repository;
using Gestordeentrega.Infrastructure.Models;

namespace Gestordeentrega.Infrastructure.Interfaces;

public interface IOrderRepository : IBaseRepository<Order>
{
    // Sobrecarga: GetAllAsync() viene de la base; esta filtra por estado.
    Task<List<Order>> GetAllAsync(string status);
    Task<List<OrderModel>> GetOrdersAsync();
    Task<OrderModel> CreateOrderAsync(OrderModel model);
}