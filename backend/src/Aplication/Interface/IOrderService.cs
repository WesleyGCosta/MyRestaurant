using Aplication.Common;
using Aplication.Models.Requests;
using Domain.Entities;

namespace Aplication.Interface
{
    public interface IOrderService
    {
        Task<Result<Order>> CreateOrderAsync(CreateOrderRequest createOrderRequest);
    }
}
