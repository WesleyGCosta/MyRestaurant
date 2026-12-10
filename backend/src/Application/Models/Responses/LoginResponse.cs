namespace Application.Models.Responses
{
    public record LoginResponse(
        string Name,
        string Token,
        DateTime ExpiresAt
    );
}
