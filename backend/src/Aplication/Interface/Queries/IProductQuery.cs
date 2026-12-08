using Aplication.Common;
using Aplication.Models.Responses;

namespace Aplication.Interface.Queries
{
    public interface IProductQuery
    {
        Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken ct = default);
        Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);

    }
}
