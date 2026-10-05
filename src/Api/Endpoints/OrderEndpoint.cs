using Aplication.Interface;
using Aplication.Models.Requests;

namespace Api.Endpoints
{
    public static class OrderEndpoint
    {
        public static void MapCOrderEndpoints(this RouteGroupBuilder group)
        {
            var order = group.MapGroup("/orders").WithTags("Orders");

            order.MapPost("/create", async (IOrderService orderService, CreateOrderRequest request) =>
            {
                var result = await orderService.CreateOrderAsync(request);
                return result.IsSuccess
                     ? Results.Ok(result.Data)
                     : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
            });
        }
    }
}
