using Application.Features.FrameInfoes.Constants;
using Application.Features.FrameInfoes.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.FrameInfoes.Constants.FrameInfoesOperationClaims;

namespace Application.Features.FrameInfoes.Commands.Update;

public class UpdateFrameInfoCommand : IRequest<UpdatedFrameInfoResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid FrameColorId { get; set; }
    public required Guid FrameShapeId { get; set; }
    public required Guid FrameMaterialId { get; set; }

    public string[] Roles => [Admin, Write, FrameInfoesOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetFrameInfoes"];

    public class UpdateFrameInfoCommandHandler : IRequestHandler<UpdateFrameInfoCommand, UpdatedFrameInfoResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFrameInfoRepository _frameInfoRepository;
        private readonly FrameInfoBusinessRules _frameInfoBusinessRules;

        public UpdateFrameInfoCommandHandler(IMapper mapper, IFrameInfoRepository frameInfoRepository,
                                         FrameInfoBusinessRules frameInfoBusinessRules)
        {
            _mapper = mapper;
            _frameInfoRepository = frameInfoRepository;
            _frameInfoBusinessRules = frameInfoBusinessRules;
        }

        public async Task<UpdatedFrameInfoResponse> Handle(UpdateFrameInfoCommand request, CancellationToken cancellationToken)
        {
            FrameInfo? frameInfo = await _frameInfoRepository.GetAsync(predicate: fi => fi.Id == request.Id, cancellationToken: cancellationToken);
            await _frameInfoBusinessRules.FrameInfoShouldExistWhenSelected(frameInfo);
            frameInfo = _mapper.Map(request, frameInfo);

            await _frameInfoRepository.UpdateAsync(frameInfo!);

            UpdatedFrameInfoResponse response = _mapper.Map<UpdatedFrameInfoResponse>(frameInfo);
            return response;
        }
    }
}