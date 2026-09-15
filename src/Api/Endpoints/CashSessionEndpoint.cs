namespace Api.Endpoints
{
    public static class CashSessionEndpoint
    {
        public static void MapCashSessionEndpoints(this RouteGroupBuilder group)
        {
            var cashSession = group.MapGroup("/cash-session").WithTags("CashSession");

            cashSession.MapGet("/", async () =>
            {
                return Results.Ok(new { Message = "CashSession endpoint is working!" });
            });

            cashSession.MapPost("/", async () =>
            {
                return Results.Ok(new { Message = "CashSession POST endpoint is working!" });
            });
        }
    }
}
