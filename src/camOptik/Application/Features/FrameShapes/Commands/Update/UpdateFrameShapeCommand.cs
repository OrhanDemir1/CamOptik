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

namespace Application.Features.FrameShapes.Commands.Update;

public class UpdateFrameShapeCommand : IRequest<UpdatedFrameShapeResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required string Name { get; set; }

    public string[] Roles => [Admin, Write, FrameShapesOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetFrameShapes"];

    public class UpdateFrameShapeCommandHandler : IRequestHandler<UpdateFrameShapeCommand, UpdatedFrameShapeResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFrameShapeRepository _frameShapeRepository;
        private readonly FrameShapeBusinessRules _frameShapeBusinessRules;

        public UpdateFrameShapeCommandHandler(IMapper mapper, IFrameShapeRepository frameShapeRepository,
                                         FrameShapeBusinessRules frameShapeBusinessRules)
        {
            _mapper = mapper;
            _frameShapeRepository = frameShapeRepository;
            _frameShapeBusinessRules = frameShapeBusinessRules;
        }

        public async Task<UpdatedFrameShapeResponse> Handle(UpdateFrameShapeCommand request, CancellationToken cancellationToken)
        {
            FrameShape? frameShape = await _frameShapeRepository.GetAsync(predicate: fs => fs.Id == request.Id, cancellationToken: cancellationToken);
            await _frameShapeBusinessRules.FrameShapeShouldExistWhenSelected(frameShape);
            frameShape = _mapper.Map(request, frameShape);

            await _frameShapeRepository.UpdateAsync(frameShape!);

            UpdatedFrameShapeResponse response = _mapper.Map<UpdatedFrameShapeResponse>(frameShape);
            return response;
        }
    }
}