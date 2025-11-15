using Application.Features.Neighbourhoods.Constants;
using Application.Features.Neighbourhoods.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.Neighbourhoods.Constants.NeighbourhoodsOperationClaims;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Neighbourhoods.Queries.GetById;

public class GetByIdNeighbourhoodQuery : IRequest<GetByIdNeighbourhoodResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdNeighbourhoodQueryHandler : IRequestHandler<GetByIdNeighbourhoodQuery, GetByIdNeighbourhoodResponse>
    {
        private readonly IMapper _mapper;
        private readonly INeighbourhoodRepository _neighbourhoodRepository;
        private readonly NeighbourhoodBusinessRules _neighbourhoodBusinessRules;

        public GetByIdNeighbourhoodQueryHandler(IMapper mapper, INeighbourhoodRepository neighbourhoodRepository, NeighbourhoodBusinessRules neighbourhoodBusinessRules)
        {
            _mapper = mapper;
            _neighbourhoodRepository = neighbourhoodRepository;
            _neighbourhoodBusinessRules = neighbourhoodBusinessRules;
        }

        public async Task<GetByIdNeighbourhoodResponse> Handle(GetByIdNeighbourhoodQuery request, CancellationToken cancellationToken)
        {
            Neighbourhood? neighbourhood = await _neighbourhoodRepository.GetAsync(
                predicate: n => n.Id == request.Id,
                include: n => n.Include(n => n.County),
                cancellationToken: cancellationToken
            );

            await _neighbourhoodBusinessRules.NeighbourhoodShouldExistWhenSelected(neighbourhood);

            GetByIdNeighbourhoodResponse response = _mapper.Map<GetByIdNeighbourhoodResponse>(neighbourhood);
            return response;
        }
    }
}