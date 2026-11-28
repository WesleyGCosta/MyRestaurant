using Aplication.Common;
using Aplication.Interface;
using Aplication.Mappings;
using Aplication.Models.Requests;
using Aplication.Models.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using System.Linq.Expressions;

namespace Aplication.Services
{
    internal class TableService(ITableRepository tableRepository, IUnitOfWork unitOfWork) : ITableService
    {
        private readonly ITableRepository _tableRepositoty = tableRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<Result<TableResponse>> AddAsync()
        {

            var table = await _tableRepositoty.AddAsync(new Table(0, TableStatus.Available));
            await _unitOfWork.CommitAsync();
            return Result<TableResponse>.Success(table.ToResponse());
        }

        public async Task<Result<TableResponse>> DeleteAsync(Guid id)
        {
            var table = await _tableRepositoty.GetAsync(t => t.Id == id);
            if(table is null)
                return Result<TableResponse>.Failure("Mesa não encontrada");

            _tableRepositoty.Delete(table);
            await _unitOfWork.CommitAsync();

            return Result<TableResponse>.Success(table.ToResponse());
        }

        public async Task<Result<IEnumerable<TableResponse>>> GetAllAsync()
        {
            var tables = await _tableRepositoty.GetAllAsync();
            return Result<IEnumerable<TableResponse>>.Success(tables.Select(t => t.ToResponse()));
        }

        async Task<Result<TableResponse>> ITableService.GetAsync(Expression<Func<Table, bool>> filter)
        {
            var table = await _tableRepositoty.GetAsync(filter);
            if(table is null)
                return Result<TableResponse>.Failure("Mesa não encontrada");
            return Result<TableResponse>.Success(table.ToResponse());
        }

        public async Task<Result<TableResponse>> UpdateAsync(TableUpdateRequest request)
        {
            var table = await _tableRepositoty.GetAsync(t => t.Id == request.Id);
            if(table is null)
                return Result<TableResponse>.Failure("Mesa não encontrada");

            table.Update(request.Status);
            _tableRepositoty.Update(table);
            await _unitOfWork.CommitAsync();

            return Result<TableResponse>.Success(table.ToResponse());
        }
    }
}
