using Application.Features.AgeSegments.Constants;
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

namespace Application.Features.AgeSegments.Commands.Delete;

public class DeleteAgeSegmentCommand : IRequest<DeletedAgeSegmentResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, AgeSegmentsOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetAgeSegments"];

    public class DeleteAgeSegmentCommandHandler : IRequestHandler<DeleteAgeSegmentCommand, DeletedAgeSegmentResponse>
    {
        private readonly IMapper _mapper;
        private readonly IAgeSegmentRepository _ageSegmentRepository;
        private readonly AgeSegmentBusinessRules _ageSegmentBusinessRules;

        public DeleteAgeSegmentCommandHandler(IMapper mapper, IAgeSegmentRepository ageSegmentRepository,
                                         AgeSegmentBusinessRules ageSegmentBusinessRules)
        {
            _mapper = mapper;
            _ageSegmentRepository = ageSegmentRepository;
            _ageSegmentBusinessRules = ageSegmentBusinessRules;
        }

        public async Task<DeletedAgeSegmentResponse> Handle(DeleteAgeSegmentCommand request, CancellationToken cancellationToken)
        {
            AgeSegment? ageSegment = await _ageSegmentRepository.GetAsync(predicate: ages => ages.Id == request.Id, cancellationToken: cancellationToken);
            await _ageSegmentBusinessRules.AgeSegmentShouldExistWhenSelected(ageSegment);

            await _ageSegmentRepository.DeleteAsync(ageSegment!);

            DeletedAgeSegmentResponse response = _mapper.Map<DeletedAgeSegmentResponse>(ageSegment);
            return response;
        }
    }
}