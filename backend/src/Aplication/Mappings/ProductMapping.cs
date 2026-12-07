using Aplication.Models.Requests.Product;
using Aplication.Models.Responses;
using Domain.Entities;
using Domain.ValueObjects;

namespace Aplication.Mappings
{
    internal static class ProductMapping
    {
        public static ProductResponse ToResponse(this Product product)
        {
            return new ProductResponse(
                product.Id,
                product.Name,
                product.Category,
                product.Type,
                product.Price.Amount,
                product.Description,
                product.Unit
            );
        }

        public static Product ToEntity(this ProductRequest request)
        {
            return new Product(
                request.Name,
                request.Category,
                request.Type,
                new Money(request.Price),
                request.Description,
                request.Unit
            );
        }
    }
}
