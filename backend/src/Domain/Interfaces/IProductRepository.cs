using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task AddAsync(Product product, CancellationToken ct = default);
        void Update(Product product);
        void Delete(Product product);
        Task<IEnumerable<Product>> GetAllByIds(List<Guid> idsProducts, CancellationToken ct);
    }
}
