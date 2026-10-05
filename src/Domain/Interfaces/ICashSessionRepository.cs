using Domain.Entities;

namespace Domain.Interfaces
{
    public interface ICashSessionRepository
    {
        Task<CashSession?> GetOpenSessionAsync();
        Task AddAsync(CashSession cashSession);
        void Update(CashSession cashSession);
    }
}
