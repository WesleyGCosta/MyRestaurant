using Application.Models.Requests.Product;
using Application.Models.Responses;
using Domain.Entities;
using Domain.Parameters;
using Domain.ValueObjects;

namespace Application.Mappings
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
            return new Product(new ProductData
            {
                Name = request.Name,
                Description = request.Description,
                Price = new Money(request.Price),
                Category = request.Category,
                Type = request.Type,
                Unit = request.Unit
            });
        }
    }
}
