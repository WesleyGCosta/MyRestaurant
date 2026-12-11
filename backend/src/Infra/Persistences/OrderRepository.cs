using Domain.Entities;
using Domain.Interfaces;

namespace Infra.Persistences
{
    internal class OrderRepository(IBaseRepository<Order> baseRepository) : IOrderRepository
    {
        public async Task AddAsync(Order order, CancellationToken ct = default)
        {
            await baseRepository.AddAsync(order, ct);
        }
    }
}
