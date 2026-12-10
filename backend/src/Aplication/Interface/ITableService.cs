using Application.Common;
using Application.Models.Requests;
using Application.Models.Responses;
using Domain.Entities;
using Domain.Enums;
using System.Linq.Expressions;

namespace Application.Interface
{
    public interface ITableService
    {
        Task<Result<TableResponse>> AddAsync(CancellationToken ct = default);
        Task<Result<TableResponse>> UpdateAsync(TableUpdateRequest request, CancellationToken ct = default);
        Task<Result<TableResponse>> DeleteAsync(Guid id, CancellationToken ct = default);
        Task<Result<TableResponse>> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<Result<IEnumerable<TableResponse>>> GetAllAsync(CancellationToken ct = default);
    }
}
