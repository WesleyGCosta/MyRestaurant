using Aplication.Interface;
using Aplication.Models.Requests.Product;

namespace Api.Endpoints
{
    public static class ProductEndpoint 
    {
        public static void MapProductEndpoints(this RouteGroupBuilder group)
        {
            var productGroup = group.MapGroup("/products").WithTags("Products").RequireAuthorization();

            productGroup.MapGet("/{id:guid}", async (Guid id, IProductService productService) =>
            {
                var result = await productService.GetByIdAsync(id);
                return result.IsSuccess
                    ? Results.Ok(result.Data)
                    : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status404NotFound);
            });

            productGroup.MapGet("/", async (IProductService productService) =>
            {
                var result = await productService.GetAllAsync();
                return result.IsSuccess
                    ? Results.Ok(result.Data)
                    : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status404NotFound);
            });

            productGroup.MapPost("/", async (ProductRequest request, IProductService productService) =>
            {
                var result = await productService.AddAsync(request);
                return result.IsSuccess
                    ? Results.Ok(result.Data)
                    : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
            });

            productGroup.MapPut("/", async (ProductUpdateRequest request, IProductService productService) =>
            {
                var result = await productService.UpdateAsync(request);
                return result.IsSuccess
                    ? Results.Ok(result.Data)
                    : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
            });

            productGroup.MapDelete("/{id:guid}", async (Guid id, IProductService productService) =>
            {
                var result = await productService.DeleteAsync(id);
                return result.IsSuccess
                    ? Results.NoContent()
                    : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
            });


        }
    }
}
