using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.PaymentLogs;

public interface IPaymentLogService
{
    Task<PaymentLog?> GetAsync(
        Expression<Func<PaymentLog, bool>> predicate,
        Func<IQueryable<PaymentLog>, IIncludableQueryable<PaymentLog, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<PaymentLog>?> GetListAsync(
        Expression<Func<PaymentLog, bool>>? predicate = null,
        Func<IQueryable<PaymentLog>, IOrderedQueryable<PaymentLog>>? orderBy = null,
        Func<IQueryable<PaymentLog>, IIncludableQueryable<PaymentLog, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<PaymentLog> AddAsync(PaymentLog paymentLog);
    Task<PaymentLog> UpdateAsync(PaymentLog paymentLog);
    Task<PaymentLog> DeleteAsync(PaymentLog paymentLog, bool permanent = false);
}
