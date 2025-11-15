using Application.Features.FrameShapes.Constants;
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

namespace Application.Features.FrameShapes.Commands.Delete;

public class DeleteFrameShapeCommand : IRequest<DeletedFrameShapeResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, FrameShapesOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetFrameShapes"];

    public class DeleteFrameShapeCommandHandler : IRequestHandler<DeleteFrameShapeCommand, DeletedFrameShapeResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFrameShapeRepository _frameShapeRepository;
        private readonly FrameShapeBusinessRules _frameShapeBusinessRules;

        public DeleteFrameShapeCommandHandler(IMapper mapper, IFrameShapeRepository frameShapeRepository,
                                         FrameShapeBusinessRules frameShapeBusinessRules)
        {
            _mapper = mapper;
            _frameShapeRepository = frameShapeRepository;
            _frameShapeBusinessRules = frameShapeBusinessRules;
        }

        public async Task<DeletedFrameShapeResponse> Handle(DeleteFrameShapeCommand request, CancellationToken cancellationToken)
        {
            FrameShape? frameShape = await _frameShapeRepository.GetAsync(predicate: fs => fs.Id == request.Id, cancellationToken: cancellationToken);
            await _frameShapeBusinessRules.FrameShapeShouldExistWhenSelected(frameShape);

            await _frameShapeRepository.DeleteAsync(frameShape!);

            DeletedFrameShapeResponse response = _mapper.Map<DeletedFrameShapeResponse>(frameShape);
            return response;
        }
    }
}