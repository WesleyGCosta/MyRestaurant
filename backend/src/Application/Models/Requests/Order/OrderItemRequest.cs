namespace Application.Models.Requests.Order
{
    public record OrderItemRequest(Guid IdProduct, decimal Quantity);
}
