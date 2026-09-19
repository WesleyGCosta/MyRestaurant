using Aplication.Interface;
using Aplication.Requests;
using Domain.Entities;
using Infra.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints
{
    public static class CashSessionEndpoint
    {
        public static void MapCashSessionEndpoints(this RouteGroupBuilder group)
        {
            var cashSession = group.MapGroup("/cash-session").WithTags("CashSession");

            cashSession.MapGet("/", async (DataContext dataContext) =>
            {
                return Results.Ok(await dataContext.CashSessions.ToListAsync());
            });

            cashSession.MapPost("/open", async (ICashSessionService cashSessionService, OpenCashSessionRequest request) =>
            {

                var casshSession = new CashSession(Guid.CreateVersion7(), 100);
                var result = await cashSessionService.OpenCashSessionAsync(Guid.CreateVersion7(), request);

                return Results.Ok(result);
            });
        }
    }
}
