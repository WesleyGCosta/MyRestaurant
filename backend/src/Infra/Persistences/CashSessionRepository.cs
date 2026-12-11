using Domain.Entities;
using Domain.Interfaces;

namespace Infra.Persistences
{
    internal class CashSessionRepository(IBaseRepository<CashSession> baseRepository) : ICashSessionRepository
    {
        private readonly IBaseRepository<CashSession> _baseRepository = baseRepository;

        public async Task AddAsync(CashSession cashSession)
        {
            await _baseRepository.AddAsync(cashSession);
        }

        public async Task<CashSession?> GetOpenSessionAsync(CancellationToken ct = default)
        {
            return await _baseRepository.GetAsync(s => s.ClosedBy == null, ct: ct);
        }   

        public void Update(CashSession cashSession)
        {
            _baseRepository.Update(cashSession);
        }   
    }
}
