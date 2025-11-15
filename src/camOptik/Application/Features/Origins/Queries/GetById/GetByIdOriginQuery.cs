using Application.Features.Origins.Constants;
using Application.Features.Origins.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.Origins.Constants.OriginsOperationClaims;

namespace Application.Features.Origins.Queries.GetById;

public class GetByIdOriginQuery : IRequest<GetByIdOriginResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdOriginQueryHandler : IRequestHandler<GetByIdOriginQuery, GetByIdOriginResponse>
    {
        private readonly IMapper _mapper;
        private readonly IOriginRepository _originRepository;
        private readonly OriginBusinessRules _originBusinessRules;

        public GetByIdOriginQueryHandler(IMapper mapper, IOriginRepository originRepository, OriginBusinessRules originBusinessRules)
        {
            _mapper = mapper;
            _originRepository = originRepository;
            _originBusinessRules = originBusinessRules;
        }

        public async Task<GetByIdOriginResponse> Handle(GetByIdOriginQuery request, CancellationToken cancellationToken)
        {
            Origin? origin = await _originRepository.GetAsync(predicate: o => o.Id == request.Id, cancellationToken: cancellationToken);
            await _originBusinessRules.OriginShouldExistWhenSelected(origin);

            GetByIdOriginResponse response = _mapper.Map<GetByIdOriginResponse>(origin);
            return response;
        }
    }
}