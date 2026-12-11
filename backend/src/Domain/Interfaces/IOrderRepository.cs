using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order, CancellationToken ct = default);
        Task<Order?> GetByIdWithItemsAsync(Guid idOrder, CancellationToken ct);
    }
}
