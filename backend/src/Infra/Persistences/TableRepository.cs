using Domain.Entities;
using Domain.Interfaces;
using System.Linq.Expressions;

namespace Infra.Persistences
{
    internal class TableRepository(IBaseRepository<Table> baseRepository) : ITableRepository
    {
        private readonly IBaseRepository<Table> _baseRepository = baseRepository;
        public async Task<Table> AddAsync(Table table, CancellationToken ct = default)
        {
            await _baseRepository.AddAsync(table, ct);
            return table;
        }

        public void Delete(Table table)
        {
            _baseRepository.Delete(table);
        }

        public async Task<Table?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await _baseRepository.GetByIdAsync(id, ct);
        }

        public Table Update(Table table)
        {
             _baseRepository.Update(table);
            return table;
        }

    }
}
