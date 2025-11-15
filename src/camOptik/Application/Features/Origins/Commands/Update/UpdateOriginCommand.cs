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

namespace Application.Features.Origins.Commands.Update;

public class UpdateOriginCommand : IRequest<UpdatedOriginResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required string Name { get; set; }

    public string[] Roles => [Admin, Write, OriginsOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetOrigins"];

    public class UpdateOriginCommandHandler : IRequestHandler<UpdateOriginCommand, UpdatedOriginResponse>
    {
        private readonly IMapper _mapper;
        private readonly IOriginRepository _originRepository;
        private readonly OriginBusinessRules _originBusinessRules;

        public UpdateOriginCommandHandler(IMapper mapper, IOriginRepository originRepository,
                                         OriginBusinessRules originBusinessRules)
        {
            _mapper = mapper;
            _originRepository = originRepository;
            _originBusinessRules = originBusinessRules;
        }

        public async Task<UpdatedOriginResponse> Handle(UpdateOriginCommand request, CancellationToken cancellationToken)
        {
            Origin? origin = await _originRepository.GetAsync(predicate: o => o.Id == request.Id, cancellationToken: cancellationToken);
            await _originBusinessRules.OriginShouldExistWhenSelected(origin);
            origin = _mapper.Map(request, origin);

            await _originRepository.UpdateAsync(origin!);

            UpdatedOriginResponse response = _mapper.Map<UpdatedOriginResponse>(origin);
            return response;
        }
    }
}