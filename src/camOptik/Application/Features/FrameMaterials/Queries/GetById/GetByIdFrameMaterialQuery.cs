using Application.Features.FrameMaterials.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NArchitecture.Core.Application.Pipelines.Authorization;
using static Application.Features.FrameMaterials.Constants.FrameMaterialsOperationClaims;

namespace Application.Features.FrameMaterials.Queries.GetById;

public class GetByIdFrameMaterialQuery : IRequest<GetByIdFrameMaterialResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdFrameMaterialQueryHandler : IRequestHandler<GetByIdFrameMaterialQuery, GetByIdFrameMaterialResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFrameMaterialRepository _frameMaterialRepository;
        private readonly FrameMaterialBusinessRules _frameMaterialBusinessRules;

        public GetByIdFrameMaterialQueryHandler(IMapper mapper, IFrameMaterialRepository frameMaterialRepository, FrameMaterialBusinessRules frameMaterialBusinessRules)
        {
            _mapper = mapper;
            _frameMaterialRepository = frameMaterialRepository;
            _frameMaterialBusinessRules = frameMaterialBusinessRules;
        }

        public async Task<GetByIdFrameMaterialResponse> Handle(GetByIdFrameMaterialQuery request, CancellationToken cancellationToken)
        {
            FrameMaterial? frameMaterial = await _frameMaterialRepository.GetAsync(
                predicate: fm => fm.Id == request.Id,
                include: fm => fm.Include(fm => fm.Material),
                cancellationToken: cancellationToken
            );

            await _frameMaterialBusinessRules.FrameMaterialShouldExistWhenSelected(frameMaterial);

            GetByIdFrameMaterialResponse response = _mapper.Map<GetByIdFrameMaterialResponse>(frameMaterial);
            return response;
        }
    }
}