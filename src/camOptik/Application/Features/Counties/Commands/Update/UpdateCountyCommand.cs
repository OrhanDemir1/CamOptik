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

namespace Application.Features.Counties.Commands.Update;

public class UpdateCountyCommand : IRequest<UpdatedCountyResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid CityId { get; set; }
    public required string Name { get; set; }

    public string[] Roles => [Admin, Write, CountiesOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCounties"];

    public class UpdateCountyCommandHandler : IRequestHandler<UpdateCountyCommand, UpdatedCountyResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICountyRepository _countyRepository;
        private readonly CountyBusinessRules _countyBusinessRules;

        public UpdateCountyCommandHandler(IMapper mapper, ICountyRepository countyRepository,
                                         CountyBusinessRules countyBusinessRules)
        {
            _mapper = mapper;
            _countyRepository = countyRepository;
            _countyBusinessRules = countyBusinessRules;
        }

        public async Task<UpdatedCountyResponse> Handle(UpdateCountyCommand request, CancellationToken cancellationToken)
        {
            County? county = await _countyRepository.GetAsync(predicate: c => c.Id == request.Id, cancellationToken: cancellationToken);
            await _countyBusinessRules.CountyShouldExistWhenSelected(county);
            county = _mapper.Map(request, county);

            await _countyRepository.UpdateAsync(county!);

            UpdatedCountyResponse response = _mapper.Map<UpdatedCountyResponse>(county);
            return response;
        }
    }
}