using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Http;

namespace Application.Services.ProductImages;

public interface IProductImageService
{
    Task<ProductImage?> GetAsync(
        Expression<Func<ProductImage, bool>> predicate,
        Func<IQueryable<ProductImage>, IIncludableQueryable<ProductImage, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<ProductImage>?> GetListAsync(
        Expression<Func<ProductImage, bool>>? predicate = null,
        Func<IQueryable<ProductImage>, IOrderedQueryable<ProductImage>>? orderBy = null,
        Func<IQueryable<ProductImage>, IIncludableQueryable<ProductImage, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<ProductImage> AddAsync(IFormFile formFile, ProductImage productImage);
    Task<ProductImage> UpdateAsync(IFormFile formFile, ProductImage productImage);
    Task<ProductImage> DeleteAsync(ProductImage productImage, bool permanent = false);
}
