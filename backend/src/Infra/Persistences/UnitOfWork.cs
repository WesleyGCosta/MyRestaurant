using Domain.Interfaces;
using Infra.Contexts;

namespace Infra.Persistences
{
    internal class UnitOfWork(DataContext dbContext, IProductRepository productRepository, IOrderRepository orderRepository, ICashSessionRepository cashSessionRepository) : IUnitOfWork
    {

        public IProductRepository ProductRepository => productRepository;

        public IOrderRepository OrderRepository => orderRepository;

        public ICashSessionRepository CashSessionRepository => cashSessionRepository;

        public Task<int> CommitAsync(CancellationToken ct = default) =>
            dbContext.SaveChangesAsync(ct);
    }
}
