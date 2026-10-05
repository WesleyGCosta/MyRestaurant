using Aplication.Models.Requests;
using Domain.Common;
using Domain.Entities;

namespace Aplication.Interface
{
    public interface IOrderService
    {
        Task<Result<Order>> CreateOrderAsync(CreateOrderRequest createOrderRequest);
    }
}
