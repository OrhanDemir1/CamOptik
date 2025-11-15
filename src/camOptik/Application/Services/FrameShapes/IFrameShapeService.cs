using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.FrameShapes;

public interface IFrameShapeService
{
    Task<FrameShape?> GetAsync(
        Expression<Func<FrameShape, bool>> predicate,
        Func<IQueryable<FrameShape>, IIncludableQueryable<FrameShape, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<FrameShape>?> GetListAsync(
        Expression<Func<FrameShape, bool>>? predicate = null,
        Func<IQueryable<FrameShape>, IOrderedQueryable<FrameShape>>? orderBy = null,
        Func<IQueryable<FrameShape>, IIncludableQueryable<FrameShape, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<FrameShape> AddAsync(FrameShape frameShape);
    Task<FrameShape> UpdateAsync(FrameShape frameShape);
    Task<FrameShape> DeleteAsync(FrameShape frameShape, bool permanent = false);
}
