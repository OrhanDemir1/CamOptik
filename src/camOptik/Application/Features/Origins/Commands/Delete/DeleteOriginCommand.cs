using Application.Features.Origins.Constants;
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

namespace Application.Features.Origins.Commands.Delete;

public class DeleteOriginCommand : IRequest<DeletedOriginResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, OriginsOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetOrigins"];

    public class DeleteOriginCommandHandler : IRequestHandler<DeleteOriginCommand, DeletedOriginResponse>
    {
        private readonly IMapper _mapper;
        private readonly IOriginRepository _originRepository;
        private readonly OriginBusinessRules _originBusinessRules;

        public DeleteOriginCommandHandler(IMapper mapper, IOriginRepository originRepository,
                                         OriginBusinessRules originBusinessRules)
        {
            _mapper = mapper;
            _originRepository = originRepository;
            _originBusinessRules = originBusinessRules;
        }

        public async Task<DeletedOriginResponse> Handle(DeleteOriginCommand request, CancellationToken cancellationToken)
        {
            Origin? origin = await _originRepository.GetAsync(predicate: o => o.Id == request.Id, cancellationToken: cancellationToken);
            await _originBusinessRules.OriginShouldExistWhenSelected(origin);

            await _originRepository.DeleteAsync(origin!);

            DeletedOriginResponse response = _mapper.Map<DeletedOriginResponse>(origin);
            return response;
        }
    }
}