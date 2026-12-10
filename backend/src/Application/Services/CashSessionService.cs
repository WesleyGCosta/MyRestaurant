using Application.Common;
using Application.Interface;
using Application.Mappings;
using Application.Models.Requests;
using Application.Models.Responses;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    internal class CashSessionService(ICashSessionRepository cashSessionRepository, IUnitOfWork unitOfWork) : ICashSessionService
    {
        private readonly ICashSessionRepository _cashSessionRepository = cashSessionRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Result<CashSessionCloseResponse>>  CloseCashSessionAsync(Guid userId, decimal closingAmount)
        {
            var openSession = await _cashSessionRepository.GetOpenSessionAsync();

            if (openSession is null)
                return Result<CashSessionCloseResponse>.Failure("Não existe uma sessão de caixa aberta.");

            openSession.CloseSession(userId, closingAmount);

            _cashSessionRepository.Update(openSession);
            await _unitOfWork.CommitAsync();
            return Result<CashSessionCloseResponse>.Success(openSession.ToCashSessionCloseResponse());
        }

        public async Task<Result<CashSessionOpenResponse>> OpenCashSessionAsync(Guid userId, OpenCashSessionRequest openCashSessionRequest)
        {
            var openSession = await _cashSessionRepository.GetOpenSessionAsync();

            if(openSession is not null)
                return Result<CashSessionOpenResponse>.Failure("Já existe uma sessão de caixa aberta.");

            var cashSession = new CashSession(
                userId,
                openCashSessionRequest.OpeningAmount
            );

            await _cashSessionRepository.AddAsync(cashSession);
            await _unitOfWork.CommitAsync();
            return Result<CashSessionOpenResponse>.Success(cashSession.ToCashSessionOpenResponse());
        }
    }
}
