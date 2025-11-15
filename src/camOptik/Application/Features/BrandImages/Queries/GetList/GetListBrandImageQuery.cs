using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using static Application.Features.BrandImages.Constants.BrandImagesOperationClaims;

namespace Application.Features.BrandImages.Queries.GetList;

public class GetListBrandImageQuery : IRequest<GetListResponse<GetListBrandImageListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListBrandImages({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetBrandImages";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListBrandImageQueryHandler : IRequestHandler<GetListBrandImageQuery, GetListResponse<GetListBrandImageListItemDto>>
    {
        private readonly IBrandImageRepository _brandImageRepository;
        private readonly IMapper _mapper;

        public GetListBrandImageQueryHandler(IBrandImageRepository brandImageRepository, IMapper mapper)
        {
            _brandImageRepository = brandImageRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListBrandImageListItemDto>> Handle(GetListBrandImageQuery request, CancellationToken cancellationToken)
        {
            IPaginate<BrandImage> brandImages = await _brandImageRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: bi => bi.Include(bi => bi.Brand),
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListBrandImageListItemDto> response = _mapper.Map<GetListResponse<GetListBrandImageListItemDto>>(brandImages);
            return response;
        }
    }
}