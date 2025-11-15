using Application.Features.PaymentLogs.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.PaymentLogs;

public class PaymentLogManager : IPaymentLogService
{
    private readonly IPaymentLogRepository _paymentLogRepository;
    private readonly PaymentLogBusinessRules _paymentLogBusinessRules;

    public PaymentLogManager(IPaymentLogRepository paymentLogRepository, PaymentLogBusinessRules paymentLogBusinessRules)
    {
        _paymentLogRepository = paymentLogRepository;
        _paymentLogBusinessRules = paymentLogBusinessRules;
    }

    public async Task<PaymentLog?> GetAsync(
        Expression<Func<PaymentLog, bool>> predicate,
        Func<IQueryable<PaymentLog>, IIncludableQueryable<PaymentLog, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        PaymentLog? paymentLog = await _paymentLogRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return paymentLog;
    }

    public async Task<IPaginate<PaymentLog>?> GetListAsync(
        Expression<Func<PaymentLog, bool>>? predicate = null,
        Func<IQueryable<PaymentLog>, IOrderedQueryable<PaymentLog>>? orderBy = null,
        Func<IQueryable<PaymentLog>, IIncludableQueryable<PaymentLog, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<PaymentLog> paymentLogList = await _paymentLogRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return paymentLogList;
    }

    public async Task<PaymentLog> AddAsync(PaymentLog paymentLog)
    {
        PaymentLog addedPaymentLog = await _paymentLogRepository.AddAsync(paymentLog);

        return addedPaymentLog;
    }

    public async Task<PaymentLog> UpdateAsync(PaymentLog paymentLog)
    {
        PaymentLog updatedPaymentLog = await _paymentLogRepository.UpdateAsync(paymentLog);

        return updatedPaymentLog;
    }

    public async Task<PaymentLog> DeleteAsync(PaymentLog paymentLog, bool permanent = false)
    {
        PaymentLog deletedPaymentLog = await _paymentLogRepository.DeleteAsync(paymentLog);

        return deletedPaymentLog;
    }
}
