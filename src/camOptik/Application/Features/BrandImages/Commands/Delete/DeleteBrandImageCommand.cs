using Application.Features.BrandImages.Constants;
using Application.Features.BrandImages.Constants;
using Application.Features.BrandImages.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.BrandImages.Constants.BrandImagesOperationClaims;

namespace Application.Features.BrandImages.Commands.Delete;

public class DeleteBrandImageCommand : IRequest<DeletedBrandImageResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, BrandImagesOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetBrandImages"];

    public class DeleteBrandImageCommandHandler : IRequestHandler<DeleteBrandImageCommand, DeletedBrandImageResponse>
    {
        private readonly IMapper _mapper;
        private readonly IBrandImageRepository _brandImageRepository;
        private readonly BrandImageBusinessRules _brandImageBusinessRules;

        public DeleteBrandImageCommandHandler(IMapper mapper, IBrandImageRepository brandImageRepository,
                                         BrandImageBusinessRules brandImageBusinessRules)
        {
            _mapper = mapper;
            _brandImageRepository = brandImageRepository;
            _brandImageBusinessRules = brandImageBusinessRules;
        }

        public async Task<DeletedBrandImageResponse> Handle(DeleteBrandImageCommand request, CancellationToken cancellationToken)
        {
            BrandImage? brandImage = await _brandImageRepository.GetAsync(predicate: bi => bi.Id == request.Id, cancellationToken: cancellationToken);
            await _brandImageBusinessRules.BrandImageShouldExistWhenSelected(brandImage);

            await _brandImageRepository.DeleteAsync(brandImage!);

            DeletedBrandImageResponse response = _mapper.Map<DeletedBrandImageResponse>(brandImage);
            return response;
        }
    }
}