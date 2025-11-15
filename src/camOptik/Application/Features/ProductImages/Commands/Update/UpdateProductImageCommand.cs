using Application.Features.ProductImages.Constants;
using Application.Features.ProductImages.Rules;
using Application.Services.ProductImages;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using static Application.Features.ProductImages.Constants.ProductImagesOperationClaims;

namespace Application.Features.ProductImages.Commands.Update;

public class UpdateProductImageCommand : IRequest<UpdatedProductImageResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid ProductId { get; set; }
    public required string ImagePath { get; set; }
    public required IFormFile File { get; set; }

    public string[] Roles => [Admin, Write, ProductImagesOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetProductImages"];

    public class UpdateProductImageCommandHandler : IRequestHandler<UpdateProductImageCommand, UpdatedProductImageResponse>
    {
        private readonly IMapper _mapper;
        private readonly IProductImageRepository _productImageRepository;
        private readonly ProductImageBusinessRules _productImageBusinessRules;
        private readonly IProductImageService _productImageService;

        public UpdateProductImageCommandHandler(IMapper mapper, IProductImageRepository productImageRepository,
                                         ProductImageBusinessRules productImageBusinessRules, IProductImageService productImageService)
        {
            _mapper = mapper;
            _productImageRepository = productImageRepository;
            _productImageBusinessRules = productImageBusinessRules;
            _productImageService = productImageService;
        }

        public async Task<UpdatedProductImageResponse> Handle(UpdateProductImageCommand request, CancellationToken cancellationToken)
        {
            ProductImage? productImage = await _productImageRepository.GetAsync(
                predicate: pi => pi.Id == request.Id,
                cancellationToken: cancellationToken
            );

            await _productImageBusinessRules.ProductImageShouldExistWhenSelected(productImage);
            productImage = _mapper.Map(request, productImage);

            await _productImageRepository.UpdateAsync(productImage!);
            //var image = await _productImageService.UpdateAsync(request.File, productImage!);

            UpdatedProductImageResponse response = _mapper.Map<UpdatedProductImageResponse>(productImage);
            return response;
        }
    }
}