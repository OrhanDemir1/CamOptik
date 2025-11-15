using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.Neighbourhoods;

public interface INeighbourhoodService
{
    Task<Neighbourhood?> GetAsync(
        Expression<Func<Neighbourhood, bool>> predicate,
        Func<IQueryable<Neighbourhood>, IIncludableQueryable<Neighbourhood, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<Neighbourhood>?> GetListAsync(
        Expression<Func<Neighbourhood, bool>>? predicate = null,
        Func<IQueryable<Neighbourhood>, IOrderedQueryable<Neighbourhood>>? orderBy = null,
        Func<IQueryable<Neighbourhood>, IIncludableQueryable<Neighbourhood, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<Neighbourhood> AddAsync(Neighbourhood neighbourhood);
    Task<Neighbourhood> UpdateAsync(Neighbourhood neighbourhood);
    Task<Neighbourhood> DeleteAsync(Neighbourhood neighbourhood, bool permanent = false);
}
