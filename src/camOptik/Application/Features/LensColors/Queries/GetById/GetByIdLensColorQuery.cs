using Application.Features.LensColors.Constants;
using Application.Features.LensColors.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.LensColors.Constants.LensColorsOperationClaims;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.LensColors.Queries.GetById;

public class GetByIdLensColorQuery : IRequest<GetByIdLensColorResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdLensColorQueryHandler : IRequestHandler<GetByIdLensColorQuery, GetByIdLensColorResponse>
    {
        private readonly IMapper _mapper;
        private readonly ILensColorRepository _lensColorRepository;
        private readonly LensColorBusinessRules _lensColorBusinessRules;

        public GetByIdLensColorQueryHandler(IMapper mapper, ILensColorRepository lensColorRepository, LensColorBusinessRules lensColorBusinessRules)
        {
            _mapper = mapper;
            _lensColorRepository = lensColorRepository;
            _lensColorBusinessRules = lensColorBusinessRules;
        }

        public async Task<GetByIdLensColorResponse> Handle(GetByIdLensColorQuery request, CancellationToken cancellationToken)
        {
            LensColor? lensColor = await _lensColorRepository.GetAsync(
                predicate: lc => lc.Id == request.Id,
                include: lc => lc.Include(lc => lc.Color),
                cancellationToken: cancellationToken
            );

            await _lensColorBusinessRules.LensColorShouldExistWhenSelected(lensColor);

            GetByIdLensColorResponse response = _mapper.Map<GetByIdLensColorResponse>(lensColor);
            return response;
        }
    }
}