namespace Aplication.Models.Responses
{
    public record LoginResponse(
        string Token,
        DateTime Expiration
    );
}
