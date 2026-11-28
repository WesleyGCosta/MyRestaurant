using Domain.Enums;

namespace Aplication.Models.Requests.Product
{
    public record ProductUpdateRequest(
             Guid Id,
            string Name,
            ProductCategory Category,
            ProductType Type,
            decimal Price,
            string Description,
            ProductUnit Unit
        );
}
