using Domain.Entities;
using Domain.Interfaces;

namespace Infra.Persistences
{
    internal class ProductRepository(IBaseRepository<Product> baseRepository) : IProductRepository
    {
        private readonly IBaseRepository<Product> _baseRepository = baseRepository;
        public async Task AddAsync(Product product, CancellationToken ct = default)
        {
            await _baseRepository.AddAsync(product, ct);
        }

        public void Delete(Product product)
        {
            _baseRepository.Delete(product);
        }

        public async Task<IEnumerable<Product>> GetAllByIds(List<Guid> idsProducts, CancellationToken ct)
        {
            return await _baseRepository.GetListAsync(p => idsProducts.Contains(p.Id),  ct:ct);
        }

        public async Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await _baseRepository.GetByIdAsync(id, ct);
        }

        public void Update(Product product)
        {
            _baseRepository.Update(product);
        }
    }
}
