using Application.Features.LensMaterials.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.LensMaterials;

public class LensMaterialManager : ILensMaterialService
{
    private readonly ILensMaterialRepository _lensMaterialRepository;
    private readonly LensMaterialBusinessRules _lensMaterialBusinessRules;

    public LensMaterialManager(ILensMaterialRepository lensMaterialRepository, LensMaterialBusinessRules lensMaterialBusinessRules)
    {
        _lensMaterialRepository = lensMaterialRepository;
        _lensMaterialBusinessRules = lensMaterialBusinessRules;
    }

    public async Task<LensMaterial?> GetAsync(
        Expression<Func<LensMaterial, bool>> predicate,
        Func<IQueryable<LensMaterial>, IIncludableQueryable<LensMaterial, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        LensMaterial? lensMaterial = await _lensMaterialRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return lensMaterial;
    }

    public async Task<IPaginate<LensMaterial>?> GetListAsync(
        Expression<Func<LensMaterial, bool>>? predicate = null,
        Func<IQueryable<LensMaterial>, IOrderedQueryable<LensMaterial>>? orderBy = null,
        Func<IQueryable<LensMaterial>, IIncludableQueryable<LensMaterial, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<LensMaterial> lensMaterialList = await _lensMaterialRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return lensMaterialList;
    }

    public async Task<LensMaterial> AddAsync(LensMaterial lensMaterial)
    {
        LensMaterial addedLensMaterial = await _lensMaterialRepository.AddAsync(lensMaterial);

        return addedLensMaterial;
    }

    public async Task<LensMaterial> UpdateAsync(LensMaterial lensMaterial)
    {
        LensMaterial updatedLensMaterial = await _lensMaterialRepository.UpdateAsync(lensMaterial);

        return updatedLensMaterial;
    }

    public async Task<LensMaterial> DeleteAsync(LensMaterial lensMaterial, bool permanent = false)
    {
        LensMaterial deletedLensMaterial = await _lensMaterialRepository.DeleteAsync(lensMaterial);

        return deletedLensMaterial;
    }
}
