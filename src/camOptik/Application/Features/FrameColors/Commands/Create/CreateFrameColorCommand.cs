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

namespace Application.Features.FrameColors.Commands.Create;

public class CreateFrameColorCommand : IRequest<CreatedFrameColorResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid ColorId { get; set; }

    public string[] Roles => [Admin, Write, FrameColorsOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetFrameColors"];

    public class CreateFrameColorCommandHandler : IRequestHandler<CreateFrameColorCommand, CreatedFrameColorResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFrameColorRepository _frameColorRepository;
        private readonly FrameColorBusinessRules _frameColorBusinessRules;

        public CreateFrameColorCommandHandler(IMapper mapper, IFrameColorRepository frameColorRepository,
                                         FrameColorBusinessRules frameColorBusinessRules)
        {
            _mapper = mapper;
            _frameColorRepository = frameColorRepository;
            _frameColorBusinessRules = frameColorBusinessRules;
        }

        public async Task<CreatedFrameColorResponse> Handle(CreateFrameColorCommand request, CancellationToken cancellationToken)
        {
            FrameColor frameColor = _mapper.Map<FrameColor>(request);

            await _frameColorRepository.AddAsync(frameColor);

            CreatedFrameColorResponse response = _mapper.Map<CreatedFrameColorResponse>(frameColor);
            return response;
        }
    }
}