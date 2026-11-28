using Domain.Entities;
using Domain.Interfaces;

namespace Infra.Persistences
{
    internal class ProductRepository(IBaseRepository<Product> baseRepository) : IProductRepository
    {
        private readonly IBaseRepository<Product> _baseRepository = baseRepository;
        public async Task AddAsync(Product product)
        {
            await _baseRepository.AddAsync(product);
        }

        public void Delete(Product product)
        {
            _baseRepository.Delete(product);
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _baseRepository.GetAllAsync();
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            return await _baseRepository.GetAsync(x => x.Id == id);
        }

        public void Update(Product product)
        {
            _baseRepository.Update(product);
        }
    }
}
