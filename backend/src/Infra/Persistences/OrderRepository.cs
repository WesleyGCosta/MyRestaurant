using Domain.Entities;
using Domain.Interfaces;
using Infra.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infra.Persistences
{
    internal class OrderRepository(IBaseRepository<Order> baseRepository, DataContext context) : IOrderRepository
    {
        public async Task AddAsync(Order order, CancellationToken ct = default)
        {
            await baseRepository.AddAsync(order, ct);
        }

        public Task<Order?> GetByIdWithItemsAsync(Guid id, CancellationToken ct = default) =>
            context.Orders
                .Include(order => order.OrderItems)
                .FirstOrDefaultAsync(order => order.Id == id, ct);
    }
}
