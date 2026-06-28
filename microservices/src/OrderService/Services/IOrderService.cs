using OrderService.Models;

namespace OrderService.Services;

public interface IOrderService
{
    Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request);
    Task<OrderResponse?> GetOrderAsync(Guid orderId);
    Task<IEnumerable<OrderResponse>> GetAllOrdersAsync();
}
