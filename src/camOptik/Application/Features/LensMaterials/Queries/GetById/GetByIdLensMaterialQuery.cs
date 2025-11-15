using Application.Features.LensMaterials.Constants;
using Application.Features.LensMaterials.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.LensMaterials.Constants.LensMaterialsOperationClaims;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.LensMaterials.Queries.GetById;

public class GetByIdLensMaterialQuery : IRequest<GetByIdLensMaterialResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdLensMaterialQueryHandler : IRequestHandler<GetByIdLensMaterialQuery, GetByIdLensMaterialResponse>
    {
        private readonly IMapper _mapper;
        private readonly ILensMaterialRepository _lensMaterialRepository;
        private readonly LensMaterialBusinessRules _lensMaterialBusinessRules;

        public GetByIdLensMaterialQueryHandler(IMapper mapper, ILensMaterialRepository lensMaterialRepository, LensMaterialBusinessRules lensMaterialBusinessRules)
        {
            _mapper = mapper;
            _lensMaterialRepository = lensMaterialRepository;
            _lensMaterialBusinessRules = lensMaterialBusinessRules;
        }

        public async Task<GetByIdLensMaterialResponse> Handle(GetByIdLensMaterialQuery request, CancellationToken cancellationToken)
        {
            LensMaterial? lensMaterial = await _lensMaterialRepository.GetAsync(
                predicate: lm => lm.Id == request.Id,
                include: lm => lm.Include(lm => lm.Material),
                cancellationToken: cancellationToken
            );

            await _lensMaterialBusinessRules.LensMaterialShouldExistWhenSelected(lensMaterial);

            GetByIdLensMaterialResponse response = _mapper.Map<GetByIdLensMaterialResponse>(lensMaterial);
            return response;
        }
    }
}