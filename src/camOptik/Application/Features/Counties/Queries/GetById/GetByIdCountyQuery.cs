using Application.Features.Counties.Constants;
using Application.Features.Counties.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.Counties.Constants.CountiesOperationClaims;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Counties.Queries.GetById;

public class GetByIdCountyQuery : IRequest<GetByIdCountyResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdCountyQueryHandler : IRequestHandler<GetByIdCountyQuery, GetByIdCountyResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICountyRepository _countyRepository;
        private readonly CountyBusinessRules _countyBusinessRules;

        public GetByIdCountyQueryHandler(IMapper mapper, ICountyRepository countyRepository, CountyBusinessRules countyBusinessRules)
        {
            _mapper = mapper;
            _countyRepository = countyRepository;
            _countyBusinessRules = countyBusinessRules;
        }

        public async Task<GetByIdCountyResponse> Handle(GetByIdCountyQuery request, CancellationToken cancellationToken)
        {
            County? county = await _countyRepository.GetAsync(
                predicate: c => c.Id == request.Id,
                include: c => c.Include(c => c.City),
                cancellationToken: cancellationToken
            );

            await _countyBusinessRules.CountyShouldExistWhenSelected(county);

            GetByIdCountyResponse response = _mapper.Map<GetByIdCountyResponse>(county);
            return response;
        }
    }
}