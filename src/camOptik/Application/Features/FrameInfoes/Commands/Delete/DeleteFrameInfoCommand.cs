using Application.Features.FrameInfoes.Constants;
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

namespace Application.Features.FrameInfoes.Commands.Delete;

public class DeleteFrameInfoCommand : IRequest<DeletedFrameInfoResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, FrameInfoesOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetFrameInfoes"];

    public class DeleteFrameInfoCommandHandler : IRequestHandler<DeleteFrameInfoCommand, DeletedFrameInfoResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFrameInfoRepository _frameInfoRepository;
        private readonly FrameInfoBusinessRules _frameInfoBusinessRules;

        public DeleteFrameInfoCommandHandler(IMapper mapper, IFrameInfoRepository frameInfoRepository,
                                         FrameInfoBusinessRules frameInfoBusinessRules)
        {
            _mapper = mapper;
            _frameInfoRepository = frameInfoRepository;
            _frameInfoBusinessRules = frameInfoBusinessRules;
        }

        public async Task<DeletedFrameInfoResponse> Handle(DeleteFrameInfoCommand request, CancellationToken cancellationToken)
        {
            FrameInfo? frameInfo = await _frameInfoRepository.GetAsync(predicate: fi => fi.Id == request.Id, cancellationToken: cancellationToken);
            await _frameInfoBusinessRules.FrameInfoShouldExistWhenSelected(frameInfo);

            await _frameInfoRepository.DeleteAsync(frameInfo!);

            DeletedFrameInfoResponse response = _mapper.Map<DeletedFrameInfoResponse>(frameInfo);
            return response;
        }
    }
}