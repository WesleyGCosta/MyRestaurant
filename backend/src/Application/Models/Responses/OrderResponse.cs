namespace Application.Models.Responses
{
    public record OrderResponse(
        Guid Id,
        decimal Total
    );
}
