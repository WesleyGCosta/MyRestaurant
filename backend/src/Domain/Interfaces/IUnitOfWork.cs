namespace Domain.Interfaces
{
    public interface IUnitOfWork
    {
        public IProductRepository ProductRepository { get; }
        public IOrderRepository OrderRepository { get; }
        public ICashSessionRepository CashSessionRepository { get; }
        Task<int> CommitAsync(CancellationToken ct = default);
    }
}
