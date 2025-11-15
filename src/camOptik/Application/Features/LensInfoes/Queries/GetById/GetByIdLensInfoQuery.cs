using Application.Features.LensInfoes.Constants;
using Application.Features.LensInfoes.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.LensInfoes.Constants.LensInfoesOperationClaims;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.LensInfoes.Queries.GetById;

public class GetByIdLensInfoQuery : IRequest<GetByIdLensInfoResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdLensInfoQueryHandler : IRequestHandler<GetByIdLensInfoQuery, GetByIdLensInfoResponse>
    {
        private readonly IMapper _mapper;
        private readonly ILensInfoRepository _lensInfoRepository;
        private readonly LensInfoBusinessRules _lensInfoBusinessRules;

        public GetByIdLensInfoQueryHandler(IMapper mapper, ILensInfoRepository lensInfoRepository, LensInfoBusinessRules lensInfoBusinessRules)
        {
            _mapper = mapper;
            _lensInfoRepository = lensInfoRepository;
            _lensInfoBusinessRules = lensInfoBusinessRules;
        }

        public async Task<GetByIdLensInfoResponse> Handle(GetByIdLensInfoQuery request, CancellationToken cancellationToken)
        {
            LensInfo? lensInfo = await _lensInfoRepository.GetAsync(
                predicate: li => li.Id == request.Id,
                include: li => li.Include(li => li.LensColor).ThenInclude(lc => lc.Color).Include(li => li.LensMaterial).ThenInclude(lm => lm.Material),
                cancellationToken: cancellationToken
            );

            await _lensInfoBusinessRules.LensInfoShouldExistWhenSelected(lensInfo);

            GetByIdLensInfoResponse response = _mapper.Map<GetByIdLensInfoResponse>(lensInfo);
            return response;
        }
    }
}