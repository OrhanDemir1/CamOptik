using Application.Features.FrameShapes.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.FrameShapes;

public class FrameShapeManager : IFrameShapeService
{
    private readonly IFrameShapeRepository _frameShapeRepository;
    private readonly FrameShapeBusinessRules _frameShapeBusinessRules;

    public FrameShapeManager(IFrameShapeRepository frameShapeRepository, FrameShapeBusinessRules frameShapeBusinessRules)
    {
        _frameShapeRepository = frameShapeRepository;
        _frameShapeBusinessRules = frameShapeBusinessRules;
    }

    public async Task<FrameShape?> GetAsync(
        Expression<Func<FrameShape, bool>> predicate,
        Func<IQueryable<FrameShape>, IIncludableQueryable<FrameShape, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        FrameShape? frameShape = await _frameShapeRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return frameShape;
    }

    public async Task<IPaginate<FrameShape>?> GetListAsync(
        Expression<Func<FrameShape, bool>>? predicate = null,
        Func<IQueryable<FrameShape>, IOrderedQueryable<FrameShape>>? orderBy = null,
        Func<IQueryable<FrameShape>, IIncludableQueryable<FrameShape, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<FrameShape> frameShapeList = await _frameShapeRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return frameShapeList;
    }

    public async Task<FrameShape> AddAsync(FrameShape frameShape)
    {
        FrameShape addedFrameShape = await _frameShapeRepository.AddAsync(frameShape);

        return addedFrameShape;
    }

    public async Task<FrameShape> UpdateAsync(FrameShape frameShape)
    {
        FrameShape updatedFrameShape = await _frameShapeRepository.UpdateAsync(frameShape);

        return updatedFrameShape;
    }

    public async Task<FrameShape> DeleteAsync(FrameShape frameShape, bool permanent = false)
    {
        FrameShape deletedFrameShape = await _frameShapeRepository.DeleteAsync(frameShape);

        return deletedFrameShape;
    }
}
