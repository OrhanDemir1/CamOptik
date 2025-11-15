using Application.Features.Neighbourhoods.Constants;
using Application.Features.Neighbourhoods.Constants;
using Application.Features.Neighbourhoods.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.Neighbourhoods.Constants.NeighbourhoodsOperationClaims;

namespace Application.Features.Neighbourhoods.Commands.Delete;

public class DeleteNeighbourhoodCommand : IRequest<DeletedNeighbourhoodResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, NeighbourhoodsOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetNeighbourhoods"];

    public class DeleteNeighbourhoodCommandHandler : IRequestHandler<DeleteNeighbourhoodCommand, DeletedNeighbourhoodResponse>
    {
        private readonly IMapper _mapper;
        private readonly INeighbourhoodRepository _neighbourhoodRepository;
        private readonly NeighbourhoodBusinessRules _neighbourhoodBusinessRules;

        public DeleteNeighbourhoodCommandHandler(IMapper mapper, INeighbourhoodRepository neighbourhoodRepository,
                                         NeighbourhoodBusinessRules neighbourhoodBusinessRules)
        {
            _mapper = mapper;
            _neighbourhoodRepository = neighbourhoodRepository;
            _neighbourhoodBusinessRules = neighbourhoodBusinessRules;
        }

        public async Task<DeletedNeighbourhoodResponse> Handle(DeleteNeighbourhoodCommand request, CancellationToken cancellationToken)
        {
            Neighbourhood? neighbourhood = await _neighbourhoodRepository.GetAsync(predicate: n => n.Id == request.Id, cancellationToken: cancellationToken);
            await _neighbourhoodBusinessRules.NeighbourhoodShouldExistWhenSelected(neighbourhood);

            await _neighbourhoodRepository.DeleteAsync(neighbourhood!);

            DeletedNeighbourhoodResponse response = _mapper.Map<DeletedNeighbourhoodResponse>(neighbourhood);
            return response;
        }
    }
}