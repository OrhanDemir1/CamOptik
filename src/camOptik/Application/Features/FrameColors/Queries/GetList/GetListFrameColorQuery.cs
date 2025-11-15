using Application.Features.FrameColors.Constants;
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
using static Application.Features.FrameColors.Constants.FrameColorsOperationClaims;

namespace Application.Features.FrameColors.Queries.GetList;

public class GetListFrameColorQuery : IRequest<GetListResponse<GetListFrameColorListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListFrameColors({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetFrameColors";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListFrameColorQueryHandler : IRequestHandler<GetListFrameColorQuery, GetListResponse<GetListFrameColorListItemDto>>
    {
        private readonly IFrameColorRepository _frameColorRepository;
        private readonly IMapper _mapper;

        public GetListFrameColorQueryHandler(IFrameColorRepository frameColorRepository, IMapper mapper)
        {
            _frameColorRepository = frameColorRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListFrameColorListItemDto>> Handle(GetListFrameColorQuery request, CancellationToken cancellationToken)
        {
            IPaginate<FrameColor> frameColors = await _frameColorRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: fc => fc.Include(fc => fc.Color),
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListFrameColorListItemDto> response = _mapper.Map<GetListResponse<GetListFrameColorListItemDto>>(frameColors);
            return response;
        }
    }
}