using Domain.Enums;

namespace Aplication.Models.Requests
{
    public record TableUpdateRequest(Guid Id, TableStatus Status);
}
