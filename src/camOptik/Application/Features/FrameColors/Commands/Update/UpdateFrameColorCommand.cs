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

namespace Application.Features.FrameColors.Commands.Update;

public class UpdateFrameColorCommand : IRequest<UpdatedFrameColorResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid ColorId { get; set; }

    public string[] Roles => [Admin, Write, FrameColorsOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetFrameColors"];

    public class UpdateFrameColorCommandHandler : IRequestHandler<UpdateFrameColorCommand, UpdatedFrameColorResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFrameColorRepository _frameColorRepository;
        private readonly FrameColorBusinessRules _frameColorBusinessRules;

        public UpdateFrameColorCommandHandler(IMapper mapper, IFrameColorRepository frameColorRepository,
                                         FrameColorBusinessRules frameColorBusinessRules)
        {
            _mapper = mapper;
            _frameColorRepository = frameColorRepository;
            _frameColorBusinessRules = frameColorBusinessRules;
        }

        public async Task<UpdatedFrameColorResponse> Handle(UpdateFrameColorCommand request, CancellationToken cancellationToken)
        {
            FrameColor? frameColor = await _frameColorRepository.GetAsync(predicate: fc => fc.Id == request.Id, cancellationToken: cancellationToken);
            await _frameColorBusinessRules.FrameColorShouldExistWhenSelected(frameColor);
            frameColor = _mapper.Map(request, frameColor);

            await _frameColorRepository.UpdateAsync(frameColor!);

            UpdatedFrameColorResponse response = _mapper.Map<UpdatedFrameColorResponse>(frameColor);
            return response;
        }
    }
}