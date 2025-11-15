using Application.Features.Origins.Constants;
using Application.Features.Origins.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.Origins.Constants.OriginsOperationClaims;

namespace Application.Features.Origins.Commands.Create;

public class CreateOriginCommand : IRequest<CreatedOriginResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required string Name { get; set; }

    public string[] Roles => [Admin, Write, OriginsOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetOrigins"];

    public class CreateOriginCommandHandler : IRequestHandler<CreateOriginCommand, CreatedOriginResponse>
    {
        private readonly IMapper _mapper;
        private readonly IOriginRepository _originRepository;
        private readonly OriginBusinessRules _originBusinessRules;

        public CreateOriginCommandHandler(IMapper mapper, IOriginRepository originRepository,
                                         OriginBusinessRules originBusinessRules)
        {
            _mapper = mapper;
            _originRepository = originRepository;
            _originBusinessRules = originBusinessRules;
        }

        public async Task<CreatedOriginResponse> Handle(CreateOriginCommand request, CancellationToken cancellationToken)
        {
            Origin origin = _mapper.Map<Origin>(request);

            await _originRepository.AddAsync(origin);

            CreatedOriginResponse response = _mapper.Map<CreatedOriginResponse>(origin);
            return response;
        }
    }
}