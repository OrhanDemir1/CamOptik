using Application.Features.Counties.Constants;
using Application.Features.Counties.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.Counties.Constants.CountiesOperationClaims;

namespace Application.Features.Counties.Commands.Create;

public class CreateCountyCommand : IRequest<CreatedCountyResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid CityId { get; set; }
    public required string Name { get; set; }

    public string[] Roles => [Admin, Write, CountiesOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCounties"];

    public class CreateCountyCommandHandler : IRequestHandler<CreateCountyCommand, CreatedCountyResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICountyRepository _countyRepository;
        private readonly CountyBusinessRules _countyBusinessRules;

        public CreateCountyCommandHandler(IMapper mapper, ICountyRepository countyRepository,
                                         CountyBusinessRules countyBusinessRules)
        {
            _mapper = mapper;
            _countyRepository = countyRepository;
            _countyBusinessRules = countyBusinessRules;
        }

        public async Task<CreatedCountyResponse> Handle(CreateCountyCommand request, CancellationToken cancellationToken)
        {
            County county = _mapper.Map<County>(request);

            await _countyRepository.AddAsync(county);

            CreatedCountyResponse response = _mapper.Map<CreatedCountyResponse>(county);
            return response;
        }
    }
}