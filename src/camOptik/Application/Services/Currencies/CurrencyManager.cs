using Application.Features.Currencies.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.Currencies;

public class CurrencyManager : ICurrencyService
{
    private readonly ICurrencyRepository _currencyRepository;
    private readonly CurrencyBusinessRules _currencyBusinessRules;

    public CurrencyManager(ICurrencyRepository currencyRepository, CurrencyBusinessRules currencyBusinessRules)
    {
        _currencyRepository = currencyRepository;
        _currencyBusinessRules = currencyBusinessRules;
    }

    public async Task<Currency?> GetAsync(
        Expression<Func<Currency, bool>> predicate,
        Func<IQueryable<Currency>, IIncludableQueryable<Currency, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        Currency? currency = await _currencyRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return currency;
    }

    public async Task<IPaginate<Currency>?> GetListAsync(
        Expression<Func<Currency, bool>>? predicate = null,
        Func<IQueryable<Currency>, IOrderedQueryable<Currency>>? orderBy = null,
        Func<IQueryable<Currency>, IIncludableQueryable<Currency, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<Currency> currencyList = await _currencyRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return currencyList;
    }

    public async Task<Currency> AddAsync(Currency currency)
    {
        Currency addedCurrency = await _currencyRepository.AddAsync(currency);

        return addedCurrency;
    }

    public async Task<Currency> UpdateAsync(Currency currency)
    {
        Currency updatedCurrency = await _currencyRepository.UpdateAsync(currency);

        return updatedCurrency;
    }

    public async Task<Currency> DeleteAsync(Currency currency, bool permanent = false)
    {
        Currency deletedCurrency = await _currencyRepository.DeleteAsync(currency);

        return deletedCurrency;
    }
}
