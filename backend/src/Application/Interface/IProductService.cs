using Application.Common;
using Application.Models.Requests.Product;
using Application.Models.Responses;

namespace Application.Interface
{
    public interface IProductService
    {
        Task<Result<ProductResponse>> AddAsync(ProductRequest request, CancellationToken ct = default);
        Task<Result<ProductResponse>> UpdateAsync(Guid id, ProductUpdateRequest request, CancellationToken ct = default);
        Task<Result<ProductResponse>> DeactivateAsync(Guid id, CancellationToken ct = default);
        Task<Result<ProductResponse>> ActivateAsync(Guid id, CancellationToken ct = default);
        Task<Result<ProductResponse>> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<Result<IEnumerable<ProductResponse>>> GetAllAsync(CancellationToken ct = default);
    }
}
