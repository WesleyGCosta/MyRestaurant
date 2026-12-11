using Domain.Enums;

namespace Application.Models.Requests.Order
{
    public record CreateOrderRequest(Guid? IdTable, IReadOnlyList<OrderItemRequest> Items);
}
