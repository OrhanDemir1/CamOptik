using Application.Features.FrameColors.Constants;
using Application.Features.FrameColors.Constants;
using Application.Features.FrameColors.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.FrameColors.Constants.FrameColorsOperationClaims;

namespace Application.Features.FrameColors.Commands.Delete;

public class DeleteFrameColorCommand : IRequest<DeletedFrameColorResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, FrameColorsOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetFrameColors"];

    public class DeleteFrameColorCommandHandler : IRequestHandler<DeleteFrameColorCommand, DeletedFrameColorResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFrameColorRepository _frameColorRepository;
        private readonly FrameColorBusinessRules _frameColorBusinessRules;

        public DeleteFrameColorCommandHandler(IMapper mapper, IFrameColorRepository frameColorRepository,
                                         FrameColorBusinessRules frameColorBusinessRules)
        {
            _mapper = mapper;
            _frameColorRepository = frameColorRepository;
            _frameColorBusinessRules = frameColorBusinessRules;
        }

        public async Task<DeletedFrameColorResponse> Handle(DeleteFrameColorCommand request, CancellationToken cancellationToken)
        {
            FrameColor? frameColor = await _frameColorRepository.GetAsync(predicate: fc => fc.Id == request.Id, cancellationToken: cancellationToken);
            await _frameColorBusinessRules.FrameColorShouldExistWhenSelected(frameColor);

            await _frameColorRepository.DeleteAsync(frameColor!);

            DeletedFrameColorResponse response = _mapper.Map<DeletedFrameColorResponse>(frameColor);
            return response;
        }
    }
}