using Domain.Entities;

namespace Domain.Interfaces
{
    public interface ITableRepository
    {
        Task<Table> AddAsync(Table table, CancellationToken ct = default);
        Table Update(Table table);
        void Delete(Table table);
        Task<Table?> GetByIdAsync(Guid id, CancellationToken ct = default);
    }
}
