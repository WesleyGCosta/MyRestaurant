using Domain.Entities;

namespace Domain.IRepositories
{
    public interface ICashSessionRepository
    {
        Task<CashSession?> GetOpenSessionAsync();
        Task AddAsync(CashSession cashSession);
        Task UpdateAsync(CashSession cashSession);
    }
}
