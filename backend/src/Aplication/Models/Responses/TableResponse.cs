using Domain.Enums;

namespace Application.Models.Responses
{
    public record TableResponse(Guid Id, int Number, TableStatus Status);
}
