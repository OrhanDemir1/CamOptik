using Application.Features.BrandImages.Constants;
using Application.Features.BrandImages.Rules;
using Application.Services.BrandImages;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using static Application.Features.BrandImages.Constants.BrandImagesOperationClaims;

namespace Application.Features.BrandImages.Commands.Update;

public class UpdateBrandImageCommand : IRequest<UpdatedBrandImageResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid BrandId { get; set; }
    public required string ImagePath { get; set; }

    public string[] Roles => [Admin, Write, BrandImagesOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetBrandImages"];

    public class UpdateBrandImageCommandHandler : IRequestHandler<UpdateBrandImageCommand, UpdatedBrandImageResponse>
    {
        private readonly IMapper _mapper;
        private readonly IBrandImageRepository _brandImageRepository;
        private readonly BrandImageBusinessRules _brandImageBusinessRules;
        private readonly IBrandImageService _brandImageService;

        public UpdateBrandImageCommandHandler(IMapper mapper, IBrandImageRepository brandImageRepository,
                                         BrandImageBusinessRules brandImageBusinessRules, IBrandImageService brandImageService )
        {
            _mapper = mapper;
            _brandImageRepository = brandImageRepository;
            _brandImageBusinessRules = brandImageBusinessRules;
            _brandImageService = brandImageService;
        }

        public async Task<UpdatedBrandImageResponse> Handle(UpdateBrandImageCommand request, CancellationToken cancellationToken)
        {
            BrandImage? brandImage = await _brandImageRepository.GetAsync(
                predicate: bi => bi.Id == request.Id,
                cancellationToken: cancellationToken
            );
            await _brandImageBusinessRules.BrandImageShouldExistWhenSelected(brandImage);
            brandImage = _mapper.Map(request, brandImage);


            //todo resim iþini çöz
            //var image = await _brandImageService.UpdateAsync(request.File, brandImage!);

            await _brandImageRepository.UpdateAsync(brandImage!);

            UpdatedBrandImageResponse response = _mapper.Map<UpdatedBrandImageResponse>(brandImage);
            return response;
        }
    }
}