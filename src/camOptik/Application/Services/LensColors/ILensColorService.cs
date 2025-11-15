using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.LensColors;

public interface ILensColorService
{
    Task<LensColor?> GetAsync(
        Expression<Func<LensColor, bool>> predicate,
        Func<IQueryable<LensColor>, IIncludableQueryable<LensColor, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<LensColor>?> GetListAsync(
        Expression<Func<LensColor, bool>>? predicate = null,
        Func<IQueryable<LensColor>, IOrderedQueryable<LensColor>>? orderBy = null,
        Func<IQueryable<LensColor>, IIncludableQueryable<LensColor, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<LensColor> AddAsync(LensColor lensColor);
    Task<LensColor> UpdateAsync(LensColor lensColor);
    Task<LensColor> DeleteAsync(LensColor lensColor, bool permanent = false);
}
