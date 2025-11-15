using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.Currencies;

public interface ICurrencyService
{
    Task<Currency?> GetAsync(
        Expression<Func<Currency, bool>> predicate,
        Func<IQueryable<Currency>, IIncludableQueryable<Currency, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<Currency>?> GetListAsync(
        Expression<Func<Currency, bool>>? predicate = null,
        Func<IQueryable<Currency>, IOrderedQueryable<Currency>>? orderBy = null,
        Func<IQueryable<Currency>, IIncludableQueryable<Currency, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<Currency> AddAsync(Currency currency);
    Task<Currency> UpdateAsync(Currency currency);
    Task<Currency> DeleteAsync(Currency currency, bool permanent = false);
}
