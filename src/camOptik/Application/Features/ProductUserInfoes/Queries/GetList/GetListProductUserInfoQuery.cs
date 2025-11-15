using Application.Features.ProductUserInfoes.Constants;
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
using static Application.Features.ProductUserInfoes.Constants.ProductUserInfoesOperationClaims;

namespace Application.Features.ProductUserInfoes.Queries.GetList;

public class GetListProductUserInfoQuery : IRequest<GetListResponse<GetListProductUserInfoListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListProductUserInfoes({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetProductUserInfoes";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListProductUserInfoQueryHandler : IRequestHandler<GetListProductUserInfoQuery, GetListResponse<GetListProductUserInfoListItemDto>>
    {
        private readonly IProductUserInfoRepository _productUserInfoRepository;
        private readonly IMapper _mapper;

        public GetListProductUserInfoQueryHandler(IProductUserInfoRepository productUserInfoRepository, IMapper mapper)
        {
            _productUserInfoRepository = productUserInfoRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListProductUserInfoListItemDto>> Handle(GetListProductUserInfoQuery request, CancellationToken cancellationToken)
        {
            IPaginate<ProductUserInfo> productUserInfoes = await _productUserInfoRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: pui => pui.Include(pui => pui.Product),
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListProductUserInfoListItemDto> response = _mapper.Map<GetListResponse<GetListProductUserInfoListItemDto>>(productUserInfoes);
            return response;
        }
    }
}