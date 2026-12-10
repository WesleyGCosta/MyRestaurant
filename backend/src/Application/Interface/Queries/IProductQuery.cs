using Application.Models.Responses;

namespace Application.Interface.Queries
{
    public interface IProductQuery
    {
        Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken ct = default);
        Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);

    }
}
