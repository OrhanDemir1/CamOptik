using Application.Features.FrameShapes.Constants;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using MediatR;
using static Application.Features.FrameShapes.Constants.FrameShapesOperationClaims;

namespace Application.Features.FrameShapes.Queries.GetList;

public class GetListFrameShapeQuery : IRequest<GetListResponse<GetListFrameShapeListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListFrameShapes({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetFrameShapes";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListFrameShapeQueryHandler : IRequestHandler<GetListFrameShapeQuery, GetListResponse<GetListFrameShapeListItemDto>>
    {
        private readonly IFrameShapeRepository _frameShapeRepository;
        private readonly IMapper _mapper;

        public GetListFrameShapeQueryHandler(IFrameShapeRepository frameShapeRepository, IMapper mapper)
        {
            _frameShapeRepository = frameShapeRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListFrameShapeListItemDto>> Handle(GetListFrameShapeQuery request, CancellationToken cancellationToken)
        {
            IPaginate<FrameShape> frameShapes = await _frameShapeRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize, 
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListFrameShapeListItemDto> response = _mapper.Map<GetListResponse<GetListFrameShapeListItemDto>>(frameShapes);
            return response;
        }
    }
}