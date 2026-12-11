using Application.Common;
using Application.Models.Requests.Order;
using Application.Models.Responses;
using Domain.Entities;

namespace Application.Interface
{
    public interface IOrderService
    {
        Task<Result<OrderResponse>> CreateOrderAsync(CreateOrderRequest createOrderRequest,  CancellationToken ct = default);
    }
}
