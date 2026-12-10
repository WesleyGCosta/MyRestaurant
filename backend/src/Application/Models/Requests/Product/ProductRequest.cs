using Domain.Enums;

namespace Application.Models.Requests.Product
{
    public record ProductRequest(
        string Name,
        string Description,
        decimal Price,
        ProductUnit Unit,
        ProductType Type,
        ProductCategory Category
    );
}
