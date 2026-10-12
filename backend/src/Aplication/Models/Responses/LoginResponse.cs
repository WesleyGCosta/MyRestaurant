namespace Aplication.Models.Responses
{
    public record LoginResponse(
        string Token,
        int ExpirationInMinutes,
        string RefreshToken
    );
}
