using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.FrameMaterials;

public interface IFrameMaterialService
{
    Task<FrameMaterial?> GetAsync(
        Expression<Func<FrameMaterial, bool>> predicate,
        Func<IQueryable<FrameMaterial>, IIncludableQueryable<FrameMaterial, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<FrameMaterial>?> GetListAsync(
        Expression<Func<FrameMaterial, bool>>? predicate = null,
        Func<IQueryable<FrameMaterial>, IOrderedQueryable<FrameMaterial>>? orderBy = null,
        Func<IQueryable<FrameMaterial>, IIncludableQueryable<FrameMaterial, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<FrameMaterial> AddAsync(FrameMaterial frameMaterial);
    Task<FrameMaterial> UpdateAsync(FrameMaterial frameMaterial);
    Task<FrameMaterial> DeleteAsync(FrameMaterial frameMaterial, bool permanent = false);
}
