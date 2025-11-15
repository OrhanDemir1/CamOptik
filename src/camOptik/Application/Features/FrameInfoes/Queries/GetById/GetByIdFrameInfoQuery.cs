using Application.Features.FrameInfoes.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NArchitecture.Core.Application.Pipelines.Authorization;
using static Application.Features.FrameInfoes.Constants.FrameInfoesOperationClaims;

namespace Application.Features.FrameInfoes.Queries.GetById;

public class GetByIdFrameInfoQuery : IRequest<GetByIdFrameInfoResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdFrameInfoQueryHandler : IRequestHandler<GetByIdFrameInfoQuery, GetByIdFrameInfoResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFrameInfoRepository _frameInfoRepository;
        private readonly FrameInfoBusinessRules _frameInfoBusinessRules;

        public GetByIdFrameInfoQueryHandler(IMapper mapper, IFrameInfoRepository frameInfoRepository, FrameInfoBusinessRules frameInfoBusinessRules)
        {
            _mapper = mapper;
            _frameInfoRepository = frameInfoRepository;
            _frameInfoBusinessRules = frameInfoBusinessRules;
        }

        public async Task<GetByIdFrameInfoResponse> Handle(GetByIdFrameInfoQuery request, CancellationToken cancellationToken)
        {
            FrameInfo? frameInfo = await _frameInfoRepository.GetAsync(
                predicate: fi => fi.Id == request.Id,
                include: fi => fi.Include(fi => fi.FrameMaterial).ThenInclude(fm => fm.Material).Include(fi => fi.FrameColor).ThenInclude(fc => fc.Color).Include(fi => fi.FrameShape),
                cancellationToken: cancellationToken);
            await _frameInfoBusinessRules.FrameInfoShouldExistWhenSelected(frameInfo);

            GetByIdFrameInfoResponse response = _mapper.Map<GetByIdFrameInfoResponse>(frameInfo);
            return response;
        }
    }
}