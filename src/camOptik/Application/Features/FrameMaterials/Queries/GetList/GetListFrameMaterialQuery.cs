using Application.Features.FrameMaterials.Constants;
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
using static Application.Features.FrameMaterials.Constants.FrameMaterialsOperationClaims;

namespace Application.Features.FrameMaterials.Queries.GetList;

public class GetListFrameMaterialQuery : IRequest<GetListResponse<GetListFrameMaterialListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListFrameMaterials({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetFrameMaterials";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListFrameMaterialQueryHandler : IRequestHandler<GetListFrameMaterialQuery, GetListResponse<GetListFrameMaterialListItemDto>>
    {
        private readonly IFrameMaterialRepository _frameMaterialRepository;
        private readonly IMapper _mapper;

        public GetListFrameMaterialQueryHandler(IFrameMaterialRepository frameMaterialRepository, IMapper mapper)
        {
            _frameMaterialRepository = frameMaterialRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListFrameMaterialListItemDto>> Handle(GetListFrameMaterialQuery request, CancellationToken cancellationToken)
        {
            IPaginate<FrameMaterial> frameMaterials = await _frameMaterialRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: fm => fm.Include(fm => fm.Material),
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListFrameMaterialListItemDto> response = _mapper.Map<GetListResponse<GetListFrameMaterialListItemDto>>(frameMaterials);
            return response;
        }
    }
}