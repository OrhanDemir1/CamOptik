using Application.Features.FrameColors.Constants;
using Application.Features.FrameColors.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.FrameColors.Constants.FrameColorsOperationClaims;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.FrameColors.Queries.GetById;

public class GetByIdFrameColorQuery : IRequest<GetByIdFrameColorResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdFrameColorQueryHandler : IRequestHandler<GetByIdFrameColorQuery, GetByIdFrameColorResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFrameColorRepository _frameColorRepository;
        private readonly FrameColorBusinessRules _frameColorBusinessRules;

        public GetByIdFrameColorQueryHandler(IMapper mapper, IFrameColorRepository frameColorRepository, FrameColorBusinessRules frameColorBusinessRules)
        {
            _mapper = mapper;
            _frameColorRepository = frameColorRepository;
            _frameColorBusinessRules = frameColorBusinessRules;
        }

        public async Task<GetByIdFrameColorResponse> Handle(GetByIdFrameColorQuery request, CancellationToken cancellationToken)
        {
            FrameColor? frameColor = await _frameColorRepository.GetAsync(
                predicate: fc => fc.Id == request.Id,
                include: fc => fc.Include(fc => fc.Color),
                cancellationToken: cancellationToken);
            await _frameColorBusinessRules.FrameColorShouldExistWhenSelected(frameColor);

            GetByIdFrameColorResponse response = _mapper.Map<GetByIdFrameColorResponse>(frameColor);
            return response;
        }
    }
}