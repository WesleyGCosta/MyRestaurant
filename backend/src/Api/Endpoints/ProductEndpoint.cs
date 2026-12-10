using Aplication.Interface;
using Aplication.Models.Requests.Product;
using Aplication.Models.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Api.Endpoints;

public static class ProductEndpoint
{
    public static void MapProductEndpoints(this RouteGroupBuilder group)
    {
        var products = group.MapGroup("/products")
            .WithTags("Products")
            .RequireAuthorization();

        products.MapGet("/{id:guid}", GetById)
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound);

        products.MapGet("/", GetAll)
            .Produces<IEnumerable<ProductResponse>>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound);

        products.MapPost("/", Create)
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);

        products.MapPut("/{id}", Update)
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);

        products.MapDelete("/{id:guid}", Delete)
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);
    }

    private static async Task<IResult> GetById(Guid id, IProductService service)
    {
        var result = await service.GetByIdAsync(id);
        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> GetAll(IProductService service)
    {
        var result = await service.GetAllAsync();
        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> Create(ProductRequest request, IProductService service)
    {
        var result = await service.AddAsync(request);
        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
    }

    private static async Task<IResult> Update(Guid id, ProductUpdateRequest request, IProductService service)
    {
        var result = await service.UpdateAsync(id, request);
        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
    }

    private static async Task<IResult> Delete(Guid id, IProductService service)
    {
        var result = await service.DeleteAsync(id);
        return result.IsSuccess
            ? Results.NoContent()
            : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
    }
}