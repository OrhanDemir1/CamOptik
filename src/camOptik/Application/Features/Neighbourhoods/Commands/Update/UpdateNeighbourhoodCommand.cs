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

namespace Application.Features.Neighbourhoods.Commands.Update;

public class UpdateNeighbourhoodCommand : IRequest<UpdatedNeighbourhoodResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid CountyId { get; set; }
    public required string Name { get; set; }

    public string[] Roles => [Admin, Write, NeighbourhoodsOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetNeighbourhoods"];

    public class UpdateNeighbourhoodCommandHandler : IRequestHandler<UpdateNeighbourhoodCommand, UpdatedNeighbourhoodResponse>
    {
        private readonly IMapper _mapper;
        private readonly INeighbourhoodRepository _neighbourhoodRepository;
        private readonly NeighbourhoodBusinessRules _neighbourhoodBusinessRules;

        public UpdateNeighbourhoodCommandHandler(IMapper mapper, INeighbourhoodRepository neighbourhoodRepository,
                                         NeighbourhoodBusinessRules neighbourhoodBusinessRules)
        {
            _mapper = mapper;
            _neighbourhoodRepository = neighbourhoodRepository;
            _neighbourhoodBusinessRules = neighbourhoodBusinessRules;
        }

        public async Task<UpdatedNeighbourhoodResponse> Handle(UpdateNeighbourhoodCommand request, CancellationToken cancellationToken)
        {
            Neighbourhood? neighbourhood = await _neighbourhoodRepository.GetAsync(predicate: n => n.Id == request.Id, cancellationToken: cancellationToken);
            await _neighbourhoodBusinessRules.NeighbourhoodShouldExistWhenSelected(neighbourhood);
            neighbourhood = _mapper.Map(request, neighbourhood);

            await _neighbourhoodRepository.UpdateAsync(neighbourhood!);

            UpdatedNeighbourhoodResponse response = _mapper.Map<UpdatedNeighbourhoodResponse>(neighbourhood);
            return response;
        }
    }
}