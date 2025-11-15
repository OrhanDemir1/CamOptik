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

namespace Application.Features.AgeSegments.Commands.Update;

public class UpdateAgeSegmentCommand : IRequest<UpdatedAgeSegmentResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required string Name { get; set; }

    public string[] Roles => [Admin, Write, AgeSegmentsOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetAgeSegments"];

    public class UpdateAgeSegmentCommandHandler : IRequestHandler<UpdateAgeSegmentCommand, UpdatedAgeSegmentResponse>
    {
        private readonly IMapper _mapper;
        private readonly IAgeSegmentRepository _ageSegmentRepository;
        private readonly AgeSegmentBusinessRules _ageSegmentBusinessRules;

        public UpdateAgeSegmentCommandHandler(IMapper mapper, IAgeSegmentRepository ageSegmentRepository,
                                         AgeSegmentBusinessRules ageSegmentBusinessRules)
        {
            _mapper = mapper;
            _ageSegmentRepository = ageSegmentRepository;
            _ageSegmentBusinessRules = ageSegmentBusinessRules;
        }

        public async Task<UpdatedAgeSegmentResponse> Handle(UpdateAgeSegmentCommand request, CancellationToken cancellationToken)
        {
            AgeSegment? ageSegment = await _ageSegmentRepository.GetAsync(predicate: ages => ages.Id == request.Id, cancellationToken: cancellationToken);
            await _ageSegmentBusinessRules.AgeSegmentShouldExistWhenSelected(ageSegment);
            ageSegment = _mapper.Map(request, ageSegment);

            await _ageSegmentRepository.UpdateAsync(ageSegment!);

            UpdatedAgeSegmentResponse response = _mapper.Map<UpdatedAgeSegmentResponse>(ageSegment);
            return response;
        }
    }
}