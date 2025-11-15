using Application.Features.BrandImages.Constants;
using Application.Features.BrandImages.Rules;
using Application.Services.BrandImages;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using static Application.Features.BrandImages.Constants.BrandImagesOperationClaims;

namespace Application.Features.BrandImages.Commands.Create;

public class CreateBrandImageCommand : IRequest<CreatedBrandImageResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid BrandId { get; set; }
    public required string ImagePath { get; set; }

    public string[] Roles => [Admin, Write, BrandImagesOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetBrandImages"];

    public class CreateBrandImageCommandHandler : IRequestHandler<CreateBrandImageCommand, CreatedBrandImageResponse>
    {
        private readonly IMapper _mapper;
        private readonly IBrandImageRepository _brandImageRepository;
        private readonly BrandImageBusinessRules _brandImageBusinessRules;
        private readonly IBrandImageService _brandImageService;

        public CreateBrandImageCommandHandler(IMapper mapper, IBrandImageRepository brandImageRepository,
                                         BrandImageBusinessRules brandImageBusinessRules, IBrandImageService brandImageService)
        {
            _mapper = mapper;
            _brandImageRepository = brandImageRepository;
            _brandImageBusinessRules = brandImageBusinessRules;
            _brandImageService = brandImageService;
        }

        public async Task<CreatedBrandImageResponse> Handle(CreateBrandImageCommand request, CancellationToken cancellationToken)
        {
            BrandImage brandImage = _mapper.Map<BrandImage>(request);

            //todo resim iþini çöz
            //var image = await _brandImageService.AddAsync(request.File, brandImage);

            await _brandImageRepository.AddAsync(brandImage);

            CreatedBrandImageResponse response = _mapper.Map<CreatedBrandImageResponse>(brandImage);
            return response;
        }
    }
}