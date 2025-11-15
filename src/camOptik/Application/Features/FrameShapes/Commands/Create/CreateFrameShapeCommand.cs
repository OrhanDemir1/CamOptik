using Application.Features.FrameShapes.Constants;
using Application.Features.FrameShapes.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.FrameShapes.Constants.FrameShapesOperationClaims;

namespace Application.Features.FrameShapes.Commands.Create;

public class CreateFrameShapeCommand : IRequest<CreatedFrameShapeResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required string Name { get; set; }

    public string[] Roles => [Admin, Write, FrameShapesOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetFrameShapes"];

    public class CreateFrameShapeCommandHandler : IRequestHandler<CreateFrameShapeCommand, CreatedFrameShapeResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFrameShapeRepository _frameShapeRepository;
        private readonly FrameShapeBusinessRules _frameShapeBusinessRules;

        public CreateFrameShapeCommandHandler(IMapper mapper, IFrameShapeRepository frameShapeRepository,
                                         FrameShapeBusinessRules frameShapeBusinessRules)
        {
            _mapper = mapper;
            _frameShapeRepository = frameShapeRepository;
            _frameShapeBusinessRules = frameShapeBusinessRules;
        }

        public async Task<CreatedFrameShapeResponse> Handle(CreateFrameShapeCommand request, CancellationToken cancellationToken)
        {
            FrameShape frameShape = _mapper.Map<FrameShape>(request);

            await _frameShapeRepository.AddAsync(frameShape);

            CreatedFrameShapeResponse response = _mapper.Map<CreatedFrameShapeResponse>(frameShape);
            return response;
        }
    }
}