using Application.Features.AgeSegments.Constants;
using Application.Features.AgeSegments.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.AgeSegments.Constants.AgeSegmentsOperationClaims;

namespace Application.Features.AgeSegments.Commands.Create;

public class CreateAgeSegmentCommand : IRequest<CreatedAgeSegmentResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required string Name { get; set; }

    public string[] Roles => [Admin, Write, AgeSegmentsOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetAgeSegments"];

    public class CreateAgeSegmentCommandHandler : IRequestHandler<CreateAgeSegmentCommand, CreatedAgeSegmentResponse>
    {
        private readonly IMapper _mapper;
        private readonly IAgeSegmentRepository _ageSegmentRepository;
        private readonly AgeSegmentBusinessRules _ageSegmentBusinessRules;

        public CreateAgeSegmentCommandHandler(IMapper mapper, IAgeSegmentRepository ageSegmentRepository,
                                         AgeSegmentBusinessRules ageSegmentBusinessRules)
        {
            _mapper = mapper;
            _ageSegmentRepository = ageSegmentRepository;
            _ageSegmentBusinessRules = ageSegmentBusinessRules;
        }

        public async Task<CreatedAgeSegmentResponse> Handle(CreateAgeSegmentCommand request, CancellationToken cancellationToken)
        {
            AgeSegment ageSegment = _mapper.Map<AgeSegment>(request);

            await _ageSegmentRepository.AddAsync(ageSegment);

            CreatedAgeSegmentResponse response = _mapper.Map<CreatedAgeSegmentResponse>(ageSegment);
            return response;
        }
    }
}