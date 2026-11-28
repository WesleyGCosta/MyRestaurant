using Aplication.Common;
using Aplication.Models.Requests;
using Aplication.Models.Responses;
using Domain.Entities;
using Domain.Enums;
using System.Linq.Expressions;

namespace Aplication.Interface
{
    public interface ITableService
    {
        Task<Result<TableResponse>> AddAsync();
        Task<Result<TableResponse>> UpdateAsync(TableUpdateRequest request);
        Task<Result<TableResponse>> DeleteAsync(Guid id);
        Task<Result<TableResponse>> GetAsync(Expression<Func<Table, bool>> filter);
        Task<Result<IEnumerable<TableResponse>>> GetAllAsync();
    }
}
