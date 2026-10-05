using Aplication.Interface;
using Domain.Entities;
using Domain.Interfaces;
using System.Linq.Expressions;

namespace Infra.Persistences
{
    internal class TableRepository(IBaseRepository<Table> baseRepository) : ITableRepository
    {
        private readonly IBaseRepository<Table> _baseRepository = baseRepository;
        public async Task<Table> AddAsync(Table table)
        {
            await _baseRepository.AddAsync(table);
            return table;
        }

        public void Delete(Table table)
        {
            _baseRepository.Delete(table);
        }

        public async Task<IEnumerable<Table>> GetAllAsync(Expression<Func<Table, bool>> filter)
        {
            return await _baseRepository.GetAllAsync(filter);
        }

        public async Task<Table?> GetAsync(Expression<Func<Table, bool>> filter, bool asNoTracking = false)
        {
            return await _baseRepository.GetAsync(filter, asNoTracking);
        }

        public Table Update(Table table)
        {
             _baseRepository.Update(table);
            return table;
        }

    }
}
