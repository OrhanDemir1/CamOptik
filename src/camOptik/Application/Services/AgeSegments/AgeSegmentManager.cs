using Application.Features.AgeSegments.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.AgeSegments;

public class AgeSegmentManager : IAgeSegmentService
{
    private readonly IAgeSegmentRepository _ageSegmentRepository;
    private readonly AgeSegmentBusinessRules _ageSegmentBusinessRules;

    public AgeSegmentManager(IAgeSegmentRepository ageSegmentRepository, AgeSegmentBusinessRules ageSegmentBusinessRules)
    {
        _ageSegmentRepository = ageSegmentRepository;
        _ageSegmentBusinessRules = ageSegmentBusinessRules;
    }

    public async Task<AgeSegment?> GetAsync(
        Expression<Func<AgeSegment, bool>> predicate,
        Func<IQueryable<AgeSegment>, IIncludableQueryable<AgeSegment, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        AgeSegment? ageSegment = await _ageSegmentRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return ageSegment;
    }

    public async Task<IPaginate<AgeSegment>?> GetListAsync(
        Expression<Func<AgeSegment, bool>>? predicate = null,
        Func<IQueryable<AgeSegment>, IOrderedQueryable<AgeSegment>>? orderBy = null,
        Func<IQueryable<AgeSegment>, IIncludableQueryable<AgeSegment, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<AgeSegment> ageSegmentList = await _ageSegmentRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return ageSegmentList;
    }

    public async Task<AgeSegment> AddAsync(AgeSegment ageSegment)
    {
        AgeSegment addedAgeSegment = await _ageSegmentRepository.AddAsync(ageSegment);

        return addedAgeSegment;
    }

    public async Task<AgeSegment> UpdateAsync(AgeSegment ageSegment)
    {
        AgeSegment updatedAgeSegment = await _ageSegmentRepository.UpdateAsync(ageSegment);

        return updatedAgeSegment;
    }

    public async Task<AgeSegment> DeleteAsync(AgeSegment ageSegment, bool permanent = false)
    {
        AgeSegment deletedAgeSegment = await _ageSegmentRepository.DeleteAsync(ageSegment);

        return deletedAgeSegment;
    }
}
