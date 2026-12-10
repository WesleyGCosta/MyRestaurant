using Application.Common;
using Application.Interface;
using Application.Mappings;
using Application.Models.Requests;
using Application.Models.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Services
{
    internal class TableService(ITableRepository tableRepository, IUnitOfWork unitOfWork) : ITableService
    {
        public async Task<Result<TableResponse>> AddAsync(CancellationToken ct = default)
        {

            var table = await tableRepository.AddAsync(new Table(0, TableStatus.Available), ct);
            await unitOfWork.CommitAsync(ct);
            return Result<TableResponse>.Success(table.ToResponse());
        }

        public async Task<Result<TableResponse>> DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var table = await tableRepository.GetByIdAsync(id, ct);
            if(table is null)
                return Result<TableResponse>.Failure("Mesa não encontrada");

            tableRepository.Delete(table);
            await unitOfWork.CommitAsync(ct);

            return Result<TableResponse>.Success(table.ToResponse());
        }

        public async Task<Result<IEnumerable<TableResponse>>> GetAllAsync(CancellationToken ct = default)
        {
            IEnumerable<TableResponse> tables = [];
            return Result<IEnumerable<TableResponse>>.Success(tables);
        }

        public async Task<Result<TableResponse>> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var table = await tableRepository.GetByIdAsync(id, ct);
            if(table is null)
                return Result<TableResponse>.Failure("Mesa não encontrada");
            return Result<TableResponse>.Success(table.ToResponse());
        }

        public async Task<Result<TableResponse>> UpdateAsync(TableUpdateRequest request, CancellationToken ct = default)
        {
            var table = await tableRepository.GetByIdAsync(request.Id, ct);
            if(table is null)
                return Result<TableResponse>.Failure("Mesa não encontrada");

            table.Update(request.Status);
            await unitOfWork.CommitAsync(ct);

            return Result<TableResponse>.Success(table.ToResponse());
        }
    }
}
