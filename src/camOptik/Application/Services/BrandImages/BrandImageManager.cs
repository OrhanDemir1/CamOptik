using Application.Features.BrandImages.Rules;
using Application.Services.ImageService;
using Application.Services.Repositories;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Query;
using NArchitecture.Core.Persistence.Paging;
using System.Linq.Expressions;

namespace Application.Services.BrandImages;

public class BrandImageManager : IBrandImageService
{
    private readonly IBrandImageRepository _brandImageRepository;
    private readonly BrandImageBusinessRules _brandImageBusinessRules;
    private readonly ImageServiceBase _imageServiceBase;

    public BrandImageManager(IBrandImageRepository brandImageRepository, BrandImageBusinessRules brandImageBusinessRules, ImageServiceBase imageServiceBase)
    {
        _brandImageRepository = brandImageRepository;
        _brandImageBusinessRules = brandImageBusinessRules;
        _imageServiceBase = imageServiceBase;
    }

    public async Task<BrandImage?> GetAsync(
        Expression<Func<BrandImage, bool>> predicate,
        Func<IQueryable<BrandImage>, IIncludableQueryable<BrandImage, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        BrandImage? brandImage = await _brandImageRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return brandImage;
    }

    public async Task<IPaginate<BrandImage>?> GetListAsync(
        Expression<Func<BrandImage, bool>>? predicate = null,
        Func<IQueryable<BrandImage>, IOrderedQueryable<BrandImage>>? orderBy = null,
        Func<IQueryable<BrandImage>, IIncludableQueryable<BrandImage, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<BrandImage> brandImageList = await _brandImageRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return brandImageList;
    }

    public async Task<BrandImage> AddAsync(IFormFile formFile, BrandImage brandImage)
    {
        BrandImage image = new()
        {
            BrandId = brandImage.BrandId,
            ImagePath = brandImage.ImagePath
        };
        image.ImagePath = await _imageServiceBase.UploadAsync(formFile);

        //BrandImage addedBrandImage = await _brandImageRepository.AddAsync(brandImage);

        return await _brandImageRepository.AddAsync(image);
    }

    public async Task<BrandImage> UpdateAsync(IFormFile formFile, BrandImage brandImage)
    {
        brandImage.ImagePath = await _imageServiceBase.UpdateAsync(formFile, brandImage.ImagePath);
        BrandImage updatedBrandImage = await _brandImageRepository.UpdateAsync(brandImage);

        return updatedBrandImage;
    }

    public async Task<BrandImage> DeleteAsync(BrandImage brandImage, bool permanent = false)
    {
        BrandImage deletedBrandImage = await _brandImageRepository.DeleteAsync(brandImage);

        return deletedBrandImage;
    }
}
