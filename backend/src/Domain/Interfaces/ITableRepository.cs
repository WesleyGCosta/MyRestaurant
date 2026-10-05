using Domain.Entities;
using Domain.Enums;
using System.Linq.Expressions;

namespace Domain.Interfaces
{
    public interface ITableRepository
    {
        Task<Table> AddAsync(Table table);
        Table Update(Table table);
        void Delete(Table table);
        Task<Table?> GetAsync(Expression<Func<Table, bool>> filter, bool asNoTracking = false);
        Task<IEnumerable<Table>> GetAllAsync(Expression<Func<Table, bool>>? filter = null);
    }
}
