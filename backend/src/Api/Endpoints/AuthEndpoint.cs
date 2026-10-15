using Aplication.Interface;
using Aplication.Models.Requests.Auth;
using Domain.Enums;

namespace Api.Endpoints
{
    public static class AuthEndpoint
    {
        public static void MapAuthEndpoints(this RouteGroupBuilder group)
        {
            var authGroup = group.MapGroup("/auth").WithTags("Authentication");
            authGroup.MapPost("/login", async (LoginRequest request, IAuthService service) =>
            {
                var result = await service.LoginAsync(request);
                return result.IsSuccess
                    ? Results.Ok(result.Data)
                    : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status401Unauthorized);
            });

            authGroup.MapPost("/register", async (RegisterRequest request, IAuthService service) =>
            {
                var result = await service.RegisterAsync(request);
                return result.IsSuccess
                    ? Results.Ok(result.Data)
                    : Results.Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
            }).RequireAuthorization(nameof(ERole.Admin));
        }
    }
}
