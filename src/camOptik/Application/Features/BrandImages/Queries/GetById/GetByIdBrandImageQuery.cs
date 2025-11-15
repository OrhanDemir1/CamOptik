using Application.Features.BrandImages.Constants;
using Application.Features.BrandImages.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.BrandImages.Constants.BrandImagesOperationClaims;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.BrandImages.Queries.GetById;

public class GetByIdBrandImageQuery : IRequest<GetByIdBrandImageResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdBrandImageQueryHandler : IRequestHandler<GetByIdBrandImageQuery, GetByIdBrandImageResponse>
    {
        private readonly IMapper _mapper;
        private readonly IBrandImageRepository _brandImageRepository;
        private readonly BrandImageBusinessRules _brandImageBusinessRules;

        public GetByIdBrandImageQueryHandler(IMapper mapper, IBrandImageRepository brandImageRepository, BrandImageBusinessRules brandImageBusinessRules)
        {
            _mapper = mapper;
            _brandImageRepository = brandImageRepository;
            _brandImageBusinessRules = brandImageBusinessRules;
        }

        public async Task<GetByIdBrandImageResponse> Handle(GetByIdBrandImageQuery request, CancellationToken cancellationToken)
        {
            BrandImage? brandImage = await _brandImageRepository.GetAsync(
                predicate: bi => bi.Id == request.Id,
                include: bi => bi.Include(bi => bi.Brand),
                cancellationToken: cancellationToken
            );
            await _brandImageBusinessRules.BrandImageShouldExistWhenSelected(brandImage);

            GetByIdBrandImageResponse response = _mapper.Map<GetByIdBrandImageResponse>(brandImage);
            return response;
        }
    }
}