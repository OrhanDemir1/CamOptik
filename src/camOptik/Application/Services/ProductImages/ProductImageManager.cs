using Application.Features.ProductImages.Rules;
using Application.Services.ImageService;
using Application.Services.Repositories;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Query;
using NArchitecture.Core.Persistence.Paging;
using System.Linq.Expressions;

namespace Application.Services.ProductImages;

public class ProductImageManager : IProductImageService
{
    private readonly IProductImageRepository _productImageRepository;
    private readonly ProductImageBusinessRules _productImageBusinessRules;
    private readonly ImageServiceBase _imageServiceBase;

    public ProductImageManager(IProductImageRepository productImageRepository, ProductImageBusinessRules productImageBusinessRules, ImageServiceBase imageServiceBase)
    {
        _productImageRepository = productImageRepository;
        _productImageBusinessRules = productImageBusinessRules;
        _imageServiceBase = imageServiceBase;
    }

    public async Task<ProductImage?> GetAsync(
        Expression<Func<ProductImage, bool>> predicate,
        Func<IQueryable<ProductImage>, IIncludableQueryable<ProductImage, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        ProductImage? productImage = await _productImageRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return productImage;
    }

    public async Task<IPaginate<ProductImage>?> GetListAsync(
        Expression<Func<ProductImage, bool>>? predicate = null,
        Func<IQueryable<ProductImage>, IOrderedQueryable<ProductImage>>? orderBy = null,
        Func<IQueryable<ProductImage>, IIncludableQueryable<ProductImage, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<ProductImage> productImageList = await _productImageRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return productImageList;
    }

    public async Task<ProductImage> AddAsync(IFormFile file, ProductImage productImage)
    {
        ProductImage Image = new()
        {
            ProductId = productImage.ProductId,
            ImagePath = productImage.ImagePath
        };
        Image.ImagePath = await _imageServiceBase.UploadAsync(file);

        return await _productImageRepository.AddAsync(Image);
    }

    public async Task<ProductImage> UpdateAsync(IFormFile file, ProductImage productImage)
    {
        productImage.ImagePath = await _imageServiceBase.UpdateAsync(file, productImage.ImagePath);
        ProductImage updatedProductImage = await _productImageRepository.UpdateAsync(productImage);

        return updatedProductImage;
    }

    public async Task<ProductImage> DeleteAsync(ProductImage productImage, bool permanent = false)
    {
        ProductImage deletedProductImage = await _productImageRepository.DeleteAsync(productImage);

        return deletedProductImage;
    }
}


//public async Task<ProductImage> AddByFormFileAsync(IFormFile formFile, ProductImage productImage)
//{
//    ProductImage image = new()
//    {
//        ProductId = productImage.ProductId,
//        ImagePath = productImage.ImagePath
//    };
//    image.ImagePath = await _imageServiceBase.UploadAsync(formFile);

//    //ProductImage addedProductImage = await _productImageRepository.AddAsync(productImage);

//    return await _productImageRepository.AddAsync(image);
//}

//public async Task<ProductImage> UpdateByFormFileAsync(IFormFile formFile, ProductImage productImage)
//{
//    productImage.ImagePath = await _imageServiceBase.UpdateAsync(formFile, productImage.ImagePath);
//    ProductImage updatedProductImage = await _productImageRepository.UpdateAsync(productImage);

//    return updatedProductImage;
//}
