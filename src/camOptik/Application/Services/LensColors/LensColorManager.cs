using Application.Features.LensColors.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.LensColors;

public class LensColorManager : ILensColorService
{
    private readonly ILensColorRepository _lensColorRepository;
    private readonly LensColorBusinessRules _lensColorBusinessRules;

    public LensColorManager(ILensColorRepository lensColorRepository, LensColorBusinessRules lensColorBusinessRules)
    {
        _lensColorRepository = lensColorRepository;
        _lensColorBusinessRules = lensColorBusinessRules;
    }

    public async Task<LensColor?> GetAsync(
        Expression<Func<LensColor, bool>> predicate,
        Func<IQueryable<LensColor>, IIncludableQueryable<LensColor, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        LensColor? lensColor = await _lensColorRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return lensColor;
    }

    public async Task<IPaginate<LensColor>?> GetListAsync(
        Expression<Func<LensColor, bool>>? predicate = null,
        Func<IQueryable<LensColor>, IOrderedQueryable<LensColor>>? orderBy = null,
        Func<IQueryable<LensColor>, IIncludableQueryable<LensColor, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<LensColor> lensColorList = await _lensColorRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return lensColorList;
    }

    public async Task<LensColor> AddAsync(LensColor lensColor)
    {
        LensColor addedLensColor = await _lensColorRepository.AddAsync(lensColor);

        return addedLensColor;
    }

    public async Task<LensColor> UpdateAsync(LensColor lensColor)
    {
        LensColor updatedLensColor = await _lensColorRepository.UpdateAsync(lensColor);

        return updatedLensColor;
    }

    public async Task<LensColor> DeleteAsync(LensColor lensColor, bool permanent = false)
    {
        LensColor deletedLensColor = await _lensColorRepository.DeleteAsync(lensColor);

        return deletedLensColor;
    }
}
