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

namespace Application.Features.FrameInfoes.Commands.Create;

public class CreateFrameInfoCommand : IRequest<CreatedFrameInfoResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid FrameColorId { get; set; }
    public required Guid FrameShapeId { get; set; }
    public required Guid FrameMaterialId { get; set; }

    public string[] Roles => [Admin, Write, FrameInfoesOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetFrameInfoes"];

    public class CreateFrameInfoCommandHandler : IRequestHandler<CreateFrameInfoCommand, CreatedFrameInfoResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFrameInfoRepository _frameInfoRepository;
        private readonly FrameInfoBusinessRules _frameInfoBusinessRules;

        public CreateFrameInfoCommandHandler(IMapper mapper, IFrameInfoRepository frameInfoRepository,
                                         FrameInfoBusinessRules frameInfoBusinessRules)
        {
            _mapper = mapper;
            _frameInfoRepository = frameInfoRepository;
            _frameInfoBusinessRules = frameInfoBusinessRules;
        }

        public async Task<CreatedFrameInfoResponse> Handle(CreateFrameInfoCommand request, CancellationToken cancellationToken)
        {
            FrameInfo frameInfo = _mapper.Map<FrameInfo>(request);

            await _frameInfoRepository.AddAsync(frameInfo);

            CreatedFrameInfoResponse response = _mapper.Map<CreatedFrameInfoResponse>(frameInfo);
            return response;
        }
    }
}