using Application.Features.PaymentProviders.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.PaymentProviders;

public class PaymentProviderManager : IPaymentProviderService
{
    private readonly IPaymentProviderRepository _paymentProviderRepository;
    private readonly PaymentProviderBusinessRules _paymentProviderBusinessRules;

    public PaymentProviderManager(IPaymentProviderRepository paymentProviderRepository, PaymentProviderBusinessRules paymentProviderBusinessRules)
    {
        _paymentProviderRepository = paymentProviderRepository;
        _paymentProviderBusinessRules = paymentProviderBusinessRules;
    }

    public async Task<PaymentProvider?> GetAsync(
        Expression<Func<PaymentProvider, bool>> predicate,
        Func<IQueryable<PaymentProvider>, IIncludableQueryable<PaymentProvider, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        PaymentProvider? paymentProvider = await _paymentProviderRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return paymentProvider;
    }

    public async Task<IPaginate<PaymentProvider>?> GetListAsync(
        Expression<Func<PaymentProvider, bool>>? predicate = null,
        Func<IQueryable<PaymentProvider>, IOrderedQueryable<PaymentProvider>>? orderBy = null,
        Func<IQueryable<PaymentProvider>, IIncludableQueryable<PaymentProvider, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<PaymentProvider> paymentProviderList = await _paymentProviderRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return paymentProviderList;
    }

    public async Task<PaymentProvider> AddAsync(PaymentProvider paymentProvider)
    {
        PaymentProvider addedPaymentProvider = await _paymentProviderRepository.AddAsync(paymentProvider);

        return addedPaymentProvider;
    }

    public async Task<PaymentProvider> UpdateAsync(PaymentProvider paymentProvider)
    {
        PaymentProvider updatedPaymentProvider = await _paymentProviderRepository.UpdateAsync(paymentProvider);

        return updatedPaymentProvider;
    }

    public async Task<PaymentProvider> DeleteAsync(PaymentProvider paymentProvider, bool permanent = false)
    {
        PaymentProvider deletedPaymentProvider = await _paymentProviderRepository.DeleteAsync(paymentProvider);

        return deletedPaymentProvider;
    }
}
