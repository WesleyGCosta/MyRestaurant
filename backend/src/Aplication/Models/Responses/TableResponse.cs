using Domain.Enums;

namespace Aplication.Models.Responses
{
    public record TableResponse(Guid Id, int Number, TableStatus Status);
}
