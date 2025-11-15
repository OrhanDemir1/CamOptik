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

namespace Application.Features.Neighbourhoods.Commands.Create;

public class CreateNeighbourhoodCommand : IRequest<CreatedNeighbourhoodResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid CountyId { get; set; }
    public required string Name { get; set; }

    public string[] Roles => [Admin, Write, NeighbourhoodsOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetNeighbourhoods"];

    public class CreateNeighbourhoodCommandHandler : IRequestHandler<CreateNeighbourhoodCommand, CreatedNeighbourhoodResponse>
    {
        private readonly IMapper _mapper;
        private readonly INeighbourhoodRepository _neighbourhoodRepository;
        private readonly NeighbourhoodBusinessRules _neighbourhoodBusinessRules;

        public CreateNeighbourhoodCommandHandler(IMapper mapper, INeighbourhoodRepository neighbourhoodRepository,
                                         NeighbourhoodBusinessRules neighbourhoodBusinessRules)
        {
            _mapper = mapper;
            _neighbourhoodRepository = neighbourhoodRepository;
            _neighbourhoodBusinessRules = neighbourhoodBusinessRules;
        }

        public async Task<CreatedNeighbourhoodResponse> Handle(CreateNeighbourhoodCommand request, CancellationToken cancellationToken)
        {
            Neighbourhood neighbourhood = _mapper.Map<Neighbourhood>(request);

            await _neighbourhoodRepository.AddAsync(neighbourhood);

            CreatedNeighbourhoodResponse response = _mapper.Map<CreatedNeighbourhoodResponse>(neighbourhood);
            return response;
        }
    }
}