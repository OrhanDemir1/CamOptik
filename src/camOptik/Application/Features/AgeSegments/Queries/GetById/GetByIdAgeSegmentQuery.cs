using Application.Features.AgeSegments.Constants;
using Application.Features.AgeSegments.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.AgeSegments.Constants.AgeSegmentsOperationClaims;

namespace Application.Features.AgeSegments.Queries.GetById;

public class GetByIdAgeSegmentQuery : IRequest<GetByIdAgeSegmentResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdAgeSegmentQueryHandler : IRequestHandler<GetByIdAgeSegmentQuery, GetByIdAgeSegmentResponse>
    {
        private readonly IMapper _mapper;
        private readonly IAgeSegmentRepository _ageSegmentRepository;
        private readonly AgeSegmentBusinessRules _ageSegmentBusinessRules;

        public GetByIdAgeSegmentQueryHandler(IMapper mapper, IAgeSegmentRepository ageSegmentRepository, AgeSegmentBusinessRules ageSegmentBusinessRules)
        {
            _mapper = mapper;
            _ageSegmentRepository = ageSegmentRepository;
            _ageSegmentBusinessRules = ageSegmentBusinessRules;
        }

        public async Task<GetByIdAgeSegmentResponse> Handle(GetByIdAgeSegmentQuery request, CancellationToken cancellationToken)
        {
            AgeSegment? ageSegment = await _ageSegmentRepository.GetAsync(predicate: ages => ages.Id == request.Id, cancellationToken: cancellationToken);
            await _ageSegmentBusinessRules.AgeSegmentShouldExistWhenSelected(ageSegment);

            GetByIdAgeSegmentResponse response = _mapper.Map<GetByIdAgeSegmentResponse>(ageSegment);
            return response;
        }
    }
}