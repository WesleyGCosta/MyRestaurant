using Aplication.Interface;
using Aplication.Requests;
using Domain.Common;
using Domain.Entities;
using Domain.IRepositories;

namespace Aplication.Services
{
    internal class CashSessionService(ICashSessionRepository cashSessionRepository, IUnitOfWork unitOfWork) : ICashSessionService
    {
        private readonly ICashSessionRepository _cashSessionRepository = cashSessionRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public Task CloseCashSessionAsync(Guid userId, decimal closingAmount)
        {
            throw new NotImplementedException();
        }

        public async Task<Result<CashSession>> OpenCashSessionAsync(Guid userId, OpenCashSessionRequest openCashSessionRequest)
        {
            var openSession = await _cashSessionRepository.GetOpenSessionAsync();

            if(openSession is not null)
                return Result<CashSession>.Failure("Já existe uma sessão de caixa aberta.");

            var cashSession = new CashSession(
                userId,
                openCashSessionRequest.OpeningAmount
            );

            await _cashSessionRepository.AddAsync(cashSession);
            await _unitOfWork.CommitAsync();
            return Result<CashSession>.Success(cashSession);
        }
    }
}
