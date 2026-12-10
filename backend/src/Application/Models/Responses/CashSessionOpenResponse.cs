namespace Application.Models.Responses
{
    public record CashSessionOpenResponse(
        Guid Id,
        decimal OpeningAmount,
        DateTime OpeningDate
    );
}
