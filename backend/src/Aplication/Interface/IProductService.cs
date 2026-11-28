using Aplication.Common;
using Aplication.Models.Requests.Product;
using Aplication.Models.Responses;

namespace Aplication.Interface
{
    public interface IProductService
    {
        Task<Result<ProductResponse>> AddAsync(ProductRequest request);
        Task<Result<ProductResponse>> UpdateAsync(ProductUpdateRequest request);
        Task<Result<ProductResponse>> DeleteAsync(Guid id);
        Task<Result<ProductResponse>> GetByIdAsync(Guid id);
        Task<Result<IEnumerable<ProductResponse>>> GetAllAsync();
    }
}
