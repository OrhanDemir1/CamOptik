using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Query;
using NArchitecture.Core.Persistence.Paging;
using System.Linq.Expressions;

namespace Application.Services.BrandImages;

public interface IBrandImageService
{
    Task<BrandImage?> GetAsync(
        Expression<Func<BrandImage, bool>> predicate,
        Func<IQueryable<BrandImage>, IIncludableQueryable<BrandImage, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<BrandImage>?> GetListAsync(
        Expression<Func<BrandImage, bool>>? predicate = null,
        Func<IQueryable<BrandImage>, IOrderedQueryable<BrandImage>>? orderBy = null,
        Func<IQueryable<BrandImage>, IIncludableQueryable<BrandImage, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<BrandImage> AddAsync(IFormFile formFile, BrandImage brandImage);
    Task<BrandImage> UpdateAsync(IFormFile formFile, BrandImage brandImage);
    Task<BrandImage> DeleteAsync(BrandImage brandImage, bool permanent = false);
}
