using Application.Features.FrameMaterials.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.FrameMaterials;

public class FrameMaterialManager : IFrameMaterialService
{
    private readonly IFrameMaterialRepository _frameMaterialRepository;
    private readonly FrameMaterialBusinessRules _frameMaterialBusinessRules;

    public FrameMaterialManager(IFrameMaterialRepository frameMaterialRepository, FrameMaterialBusinessRules frameMaterialBusinessRules)
    {
        _frameMaterialRepository = frameMaterialRepository;
        _frameMaterialBusinessRules = frameMaterialBusinessRules;
    }

    public async Task<FrameMaterial?> GetAsync(
        Expression<Func<FrameMaterial, bool>> predicate,
        Func<IQueryable<FrameMaterial>, IIncludableQueryable<FrameMaterial, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        FrameMaterial? frameMaterial = await _frameMaterialRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return frameMaterial;
    }

    public async Task<IPaginate<FrameMaterial>?> GetListAsync(
        Expression<Func<FrameMaterial, bool>>? predicate = null,
        Func<IQueryable<FrameMaterial>, IOrderedQueryable<FrameMaterial>>? orderBy = null,
        Func<IQueryable<FrameMaterial>, IIncludableQueryable<FrameMaterial, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<FrameMaterial> frameMaterialList = await _frameMaterialRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return frameMaterialList;
    }

    public async Task<FrameMaterial> AddAsync(FrameMaterial frameMaterial)
    {
        FrameMaterial addedFrameMaterial = await _frameMaterialRepository.AddAsync(frameMaterial);

        return addedFrameMaterial;
    }

    public async Task<FrameMaterial> UpdateAsync(FrameMaterial frameMaterial)
    {
        FrameMaterial updatedFrameMaterial = await _frameMaterialRepository.UpdateAsync(frameMaterial);

        return updatedFrameMaterial;
    }

    public async Task<FrameMaterial> DeleteAsync(FrameMaterial frameMaterial, bool permanent = false)
    {
        FrameMaterial deletedFrameMaterial = await _frameMaterialRepository.DeleteAsync(frameMaterial);

        return deletedFrameMaterial;
    }
}
