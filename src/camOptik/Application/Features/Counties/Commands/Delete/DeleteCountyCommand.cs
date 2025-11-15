using Application.Features.Counties.Constants;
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

namespace Application.Features.Counties.Commands.Delete;

public class DeleteCountyCommand : IRequest<DeletedCountyResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, CountiesOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCounties"];

    public class DeleteCountyCommandHandler : IRequestHandler<DeleteCountyCommand, DeletedCountyResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICountyRepository _countyRepository;
        private readonly CountyBusinessRules _countyBusinessRules;

        public DeleteCountyCommandHandler(IMapper mapper, ICountyRepository countyRepository,
                                         CountyBusinessRules countyBusinessRules)
        {
            _mapper = mapper;
            _countyRepository = countyRepository;
            _countyBusinessRules = countyBusinessRules;
        }

        public async Task<DeletedCountyResponse> Handle(DeleteCountyCommand request, CancellationToken cancellationToken)
        {
            County? county = await _countyRepository.GetAsync(predicate: c => c.Id == request.Id, cancellationToken: cancellationToken);
            await _countyBusinessRules.CountyShouldExistWhenSelected(county);

            await _countyRepository.DeleteAsync(county!);

            DeletedCountyResponse response = _mapper.Map<DeletedCountyResponse>(county);
            return response;
        }
    }
}