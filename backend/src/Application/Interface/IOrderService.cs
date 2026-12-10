using Application.Common;
using Application.Models.Requests;
using Domain.Entities;

namespace Application.Interface
{
    public interface IOrderService
    {
        Task<Result<Order>> CreateOrderAsync(CreateOrderRequest createOrderRequest);
    }
}
