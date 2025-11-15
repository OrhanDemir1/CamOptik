using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.AgeSegments;

public interface IAgeSegmentService
{
    Task<AgeSegment?> GetAsync(
        Expression<Func<AgeSegment, bool>> predicate,
        Func<IQueryable<AgeSegment>, IIncludableQueryable<AgeSegment, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<AgeSegment>?> GetListAsync(
        Expression<Func<AgeSegment, bool>>? predicate = null,
        Func<IQueryable<AgeSegment>, IOrderedQueryable<AgeSegment>>? orderBy = null,
        Func<IQueryable<AgeSegment>, IIncludableQueryable<AgeSegment, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<AgeSegment> AddAsync(AgeSegment ageSegment);
    Task<AgeSegment> UpdateAsync(AgeSegment ageSegment);
    Task<AgeSegment> DeleteAsync(AgeSegment ageSegment, bool permanent = false);
}
