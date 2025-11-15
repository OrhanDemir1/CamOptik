using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.PaymentProviders;

public interface IPaymentProviderService
{
    Task<PaymentProvider?> GetAsync(
        Expression<Func<PaymentProvider, bool>> predicate,
        Func<IQueryable<PaymentProvider>, IIncludableQueryable<PaymentProvider, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<PaymentProvider>?> GetListAsync(
        Expression<Func<PaymentProvider, bool>>? predicate = null,
        Func<IQueryable<PaymentProvider>, IOrderedQueryable<PaymentProvider>>? orderBy = null,
        Func<IQueryable<PaymentProvider>, IIncludableQueryable<PaymentProvider, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<PaymentProvider> AddAsync(PaymentProvider paymentProvider);
    Task<PaymentProvider> UpdateAsync(PaymentProvider paymentProvider);
    Task<PaymentProvider> DeleteAsync(PaymentProvider paymentProvider, bool permanent = false);
}
