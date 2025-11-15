using Application.Features.ProductUserInfoes.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.ProductUserInfoes;

public class ProductUserInfoManager : IProductUserInfoService
{
    private readonly IProductUserInfoRepository _productUserInfoRepository;
    private readonly ProductUserInfoBusinessRules _productUserInfoBusinessRules;

    public ProductUserInfoManager(IProductUserInfoRepository productUserInfoRepository, ProductUserInfoBusinessRules productUserInfoBusinessRules)
    {
        _productUserInfoRepository = productUserInfoRepository;
        _productUserInfoBusinessRules = productUserInfoBusinessRules;
    }

    public async Task<ProductUserInfo?> GetAsync(
        Expression<Func<ProductUserInfo, bool>> predicate,
        Func<IQueryable<ProductUserInfo>, IIncludableQueryable<ProductUserInfo, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        ProductUserInfo? productUserInfo = await _productUserInfoRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return productUserInfo;
    }

    public async Task<IPaginate<ProductUserInfo>?> GetListAsync(
        Expression<Func<ProductUserInfo, bool>>? predicate = null,
        Func<IQueryable<ProductUserInfo>, IOrderedQueryable<ProductUserInfo>>? orderBy = null,
        Func<IQueryable<ProductUserInfo>, IIncludableQueryable<ProductUserInfo, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<ProductUserInfo> productUserInfoList = await _productUserInfoRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return productUserInfoList;
    }

    public async Task<ProductUserInfo> AddAsync(ProductUserInfo productUserInfo)
    {
        ProductUserInfo addedProductUserInfo = await _productUserInfoRepository.AddAsync(productUserInfo);

        return addedProductUserInfo;
    }

    public async Task<ProductUserInfo> UpdateAsync(ProductUserInfo productUserInfo)
    {
        ProductUserInfo updatedProductUserInfo = await _productUserInfoRepository.UpdateAsync(productUserInfo);

        return updatedProductUserInfo;
    }

    public async Task<ProductUserInfo> DeleteAsync(ProductUserInfo productUserInfo, bool permanent = false)
    {
        ProductUserInfo deletedProductUserInfo = await _productUserInfoRepository.DeleteAsync(productUserInfo);

        return deletedProductUserInfo;
    }
}
