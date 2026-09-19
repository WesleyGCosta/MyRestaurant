using Domain.Entities;
using Domain.IRepositories;
using Infra.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infra.Persistences
{
    internal class CashSessionRepository(DataContext dataContext) : ICashSessionRepository
    {
        private readonly DataContext _dataContext = dataContext;

        public async Task AddAsync(CashSession cashSession)
        {
            await _dataContext.CashSessions.AddAsync(cashSession);
        }

        public async Task<CashSession?> GetOpenSessionAsync()
        {
            return await _dataContext.CashSessions.FirstOrDefaultAsync(x => x.ClosedAt == null);
        }   

        public void Update(CashSession cashSession)
        {
            _dataContext.CashSessions.Update(cashSession);
        }   
    }
}
