using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.LensMaterials;

public interface ILensMaterialService
{
    Task<LensMaterial?> GetAsync(
        Expression<Func<LensMaterial, bool>> predicate,
        Func<IQueryable<LensMaterial>, IIncludableQueryable<LensMaterial, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<LensMaterial>?> GetListAsync(
        Expression<Func<LensMaterial, bool>>? predicate = null,
        Func<IQueryable<LensMaterial>, IOrderedQueryable<LensMaterial>>? orderBy = null,
        Func<IQueryable<LensMaterial>, IIncludableQueryable<LensMaterial, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<LensMaterial> AddAsync(LensMaterial lensMaterial);
    Task<LensMaterial> UpdateAsync(LensMaterial lensMaterial);
    Task<LensMaterial> DeleteAsync(LensMaterial lensMaterial, bool permanent = false);
}
