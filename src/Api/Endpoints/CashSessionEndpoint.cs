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

            cashSession.MapPost("/", async (DataContext dataContext) =>
            {

                var casshSession = new CashSession(Guid.CreateVersion7(), 100);
                dataContext.CashSessions.Add(casshSession);
                await dataContext.SaveChangesAsync();


                return Results.Ok(casshSession);
            });
        }
    }
}
