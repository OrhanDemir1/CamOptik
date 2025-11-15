using Application.Features.FrameShapes.Constants;
using Application.Features.FrameShapes.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.FrameShapes.Constants.FrameShapesOperationClaims;

namespace Application.Features.FrameShapes.Queries.GetById;

public class GetByIdFrameShapeQuery : IRequest<GetByIdFrameShapeResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdFrameShapeQueryHandler : IRequestHandler<GetByIdFrameShapeQuery, GetByIdFrameShapeResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFrameShapeRepository _frameShapeRepository;
        private readonly FrameShapeBusinessRules _frameShapeBusinessRules;

        public GetByIdFrameShapeQueryHandler(IMapper mapper, IFrameShapeRepository frameShapeRepository, FrameShapeBusinessRules frameShapeBusinessRules)
        {
            _mapper = mapper;
            _frameShapeRepository = frameShapeRepository;
            _frameShapeBusinessRules = frameShapeBusinessRules;
        }

        public async Task<GetByIdFrameShapeResponse> Handle(GetByIdFrameShapeQuery request, CancellationToken cancellationToken)
        {
            FrameShape? frameShape = await _frameShapeRepository.GetAsync(predicate: fs => fs.Id == request.Id, cancellationToken: cancellationToken);
            await _frameShapeBusinessRules.FrameShapeShouldExistWhenSelected(frameShape);

            GetByIdFrameShapeResponse response = _mapper.Map<GetByIdFrameShapeResponse>(frameShape);
            return response;
        }
    }
}