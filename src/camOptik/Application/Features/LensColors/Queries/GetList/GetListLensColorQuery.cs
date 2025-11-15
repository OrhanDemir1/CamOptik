using Application.Features.LensColors.Constants;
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
using static Application.Features.LensColors.Constants.LensColorsOperationClaims;

namespace Application.Features.LensColors.Queries.GetList;

public class GetListLensColorQuery : IRequest<GetListResponse<GetListLensColorListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListLensColors({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetLensColors";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListLensColorQueryHandler : IRequestHandler<GetListLensColorQuery, GetListResponse<GetListLensColorListItemDto>>
    {
        private readonly ILensColorRepository _lensColorRepository;
        private readonly IMapper _mapper;

        public GetListLensColorQueryHandler(ILensColorRepository lensColorRepository, IMapper mapper)
        {
            _lensColorRepository = lensColorRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListLensColorListItemDto>> Handle(GetListLensColorQuery request, CancellationToken cancellationToken)
        {
            IPaginate<LensColor> lensColors = await _lensColorRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: lc => lc.Include(lc => lc.Color),
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListLensColorListItemDto> response = _mapper.Map<GetListResponse<GetListLensColorListItemDto>>(lensColors);
            return response;
        }
    }
}