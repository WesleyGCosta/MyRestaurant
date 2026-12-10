namespace Application.Models.Responses
{
    public record CashSessionCloseResponse(
        Guid Id,
        decimal OpeningAmount,
        decimal ClosingAmount,
        DateTime OpeningDate,
        DateTime ClosingDate
    );
}
