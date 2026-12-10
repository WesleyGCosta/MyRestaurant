using Domain.Enums;

namespace Application.Models.Requests
{
    public record TableUpdateRequest(Guid Id, TableStatus Status);
}
