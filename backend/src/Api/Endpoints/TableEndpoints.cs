using Aplication.Interface;
using Aplication.Models.Requests;

namespace Api.Endpoints
{
    public static class TableEndpoints
    {
        public static void MapTableEndpoints(this RouteGroupBuilder group)
        {
            var tableGroup = group.MapGroup("/tables").WithTags("Tables").RequireAuthorization();

            tableGroup.MapGet("/", async (ITableService service) =>
            {
                var result = await service.GetAllAsync();
                return Results.Ok(result.Data);
            });

            tableGroup.MapGet("/{id:guid}", async (Guid id, CancellationToken ct, ITableService service) =>
            {
                var result = await service.GetByIdAsync(id, ct);
                return result.IsSuccess 
                    ? Results.Ok(result.Data) 
                    : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status404NotFound);
            });

            tableGroup.MapPost("/", async (ITableService service, CancellationToken ct) =>
            {
                var result = await service.AddAsync(ct);
                if(result.IsFailure)
                    return Results.BadRequest(result.Message);


                return Results.Created($"/api/tables/{result.Data!.Id}", result.Data);
            });

            tableGroup.MapPut("/", async (TableUpdateRequest updatedTable, ITableService service, CancellationToken ct) =>
            {
                var result = await service.UpdateAsync(updatedTable, ct);
                return result.IsSuccess 
                    ? Results.Ok(result.Data) 
                    : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
            });

            tableGroup.MapDelete("/{id:guid}", async (Guid id, ITableService service, CancellationToken ct) =>
            {
                var result = await service.DeleteAsync(id, ct);
                return result.IsSuccess 
                    ? Results.NoContent() 
                    : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status404NotFound);
            });
        }
    }
}
