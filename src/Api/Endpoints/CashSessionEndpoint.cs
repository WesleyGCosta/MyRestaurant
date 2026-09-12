namespace Api.Endpoints
{
    public static class CashSessionEndpoint
    {
        public static void MapCashSessionEndpoints(this RouteGroupBuilder group)
        {
            group.WithTags("CashSession");

            group.MapGet("/", async () =>
            {
                return Results.Ok(new { Message = "CashSession endpoint is working!" });
            });

            group.MapPost("/", async () =>
            {
                return Results.Ok(new { Message = "CashSession POST endpoint is working!" });
            });
        }
    }
}
