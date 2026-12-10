using Domain.Enums;

namespace Application.Models.Responses
{
    public record ProductResponse(
        Guid Id,
        string Name,
        ProductCategory Category,
        ProductType Type,
        decimal Price,
        string Description,
        ProductUnit Unit
    );
}
