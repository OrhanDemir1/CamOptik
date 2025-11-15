using Application.Features.LensMaterials.Constants;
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
using static Application.Features.LensMaterials.Constants.LensMaterialsOperationClaims;

namespace Application.Features.LensMaterials.Queries.GetList;

public class GetListLensMaterialQuery : IRequest<GetListResponse<GetListLensMaterialListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListLensMaterials({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetLensMaterials";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListLensMaterialQueryHandler : IRequestHandler<GetListLensMaterialQuery, GetListResponse<GetListLensMaterialListItemDto>>
    {
        private readonly ILensMaterialRepository _lensMaterialRepository;
        private readonly IMapper _mapper;

        public GetListLensMaterialQueryHandler(ILensMaterialRepository lensMaterialRepository, IMapper mapper)
        {
            _lensMaterialRepository = lensMaterialRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListLensMaterialListItemDto>> Handle(GetListLensMaterialQuery request, CancellationToken cancellationToken)
        {
            IPaginate<LensMaterial> lensMaterials = await _lensMaterialRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: lm => lm.Include(lm => lm.Material),
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListLensMaterialListItemDto> response = _mapper.Map<GetListResponse<GetListLensMaterialListItemDto>>(lensMaterials);
            return response;
        }
    }
}