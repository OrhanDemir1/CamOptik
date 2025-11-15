using Application.Features.FrameColors.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.FrameColors;

public class FrameColorManager : IFrameColorService
{
    private readonly IFrameColorRepository _frameColorRepository;
    private readonly FrameColorBusinessRules _frameColorBusinessRules;

    public FrameColorManager(IFrameColorRepository frameColorRepository, FrameColorBusinessRules frameColorBusinessRules)
    {
        _frameColorRepository = frameColorRepository;
        _frameColorBusinessRules = frameColorBusinessRules;
    }

    public async Task<FrameColor?> GetAsync(
        Expression<Func<FrameColor, bool>> predicate,
        Func<IQueryable<FrameColor>, IIncludableQueryable<FrameColor, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        FrameColor? frameColor = await _frameColorRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return frameColor;
    }

    public async Task<IPaginate<FrameColor>?> GetListAsync(
        Expression<Func<FrameColor, bool>>? predicate = null,
        Func<IQueryable<FrameColor>, IOrderedQueryable<FrameColor>>? orderBy = null,
        Func<IQueryable<FrameColor>, IIncludableQueryable<FrameColor, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<FrameColor> frameColorList = await _frameColorRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return frameColorList;
    }

    public async Task<FrameColor> AddAsync(FrameColor frameColor)
    {
        FrameColor addedFrameColor = await _frameColorRepository.AddAsync(frameColor);

        return addedFrameColor;
    }

    public async Task<FrameColor> UpdateAsync(FrameColor frameColor)
    {
        FrameColor updatedFrameColor = await _frameColorRepository.UpdateAsync(frameColor);

        return updatedFrameColor;
    }

    public async Task<FrameColor> DeleteAsync(FrameColor frameColor, bool permanent = false)
    {
        FrameColor deletedFrameColor = await _frameColorRepository.DeleteAsync(frameColor);

        return deletedFrameColor;
    }
}
