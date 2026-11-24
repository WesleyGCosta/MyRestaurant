using Aplication.Interface;
using Aplication.Models.Requests;
using Domain.Entities;

namespace Api.Endpoints
{
    public static class CashSessionEndpoint
    {
        public static void MapCashSessionEndpoints(this RouteGroupBuilder group)
        {
            var cashSession = group.MapGroup("/cash-sessions").WithTags("CashSession").RequireAuthorization();

            cashSession.MapPost("/open", async (ICashSessionService cashSessionService, ICurrentUser currentUser, OpenCashSessionRequest request) =>
            {
                var casshSession = new CashSession(currentUser.Id, request.OpeningAmount);
                var result = await cashSessionService.OpenCashSessionAsync(Guid.CreateVersion7(), request);

                return result.IsSuccess
                     ? Results.Ok(result.Data)
                     : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
            });

            cashSession.MapPut("/close", async (ICashSessionService cashSessionService, ICurrentUser currentUser, OpenCashSessionRequest request) =>
            {
                var result = await cashSessionService.CloseCashSessionAsync(currentUser.Id, request.OpeningAmount);

                return result.IsSuccess
                     ? Results.Ok(result.Data)
                     : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
            });
        }
    }
}
