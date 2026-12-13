using Application.Common;
using Application.Models.Responses;

namespace Application.Interface
{
    public interface IPixChargeService
    {
        Task<Result<PixChargeResponse>> CreateAsync(Guid idOrder, CancellationToken ct = default);
    }
}
