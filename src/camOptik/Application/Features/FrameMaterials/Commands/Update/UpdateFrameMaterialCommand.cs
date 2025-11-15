using Application.Features.FrameMaterials.Constants;
using Application.Features.FrameMaterials.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.FrameMaterials.Constants.FrameMaterialsOperationClaims;

namespace Application.Features.FrameMaterials.Commands.Update;

public class UpdateFrameMaterialCommand : IRequest<UpdatedFrameMaterialResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid MaterialId { get; set; }

    public string[] Roles => [Admin, Write, FrameMaterialsOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetFrameMaterials"];

    public class UpdateFrameMaterialCommandHandler : IRequestHandler<UpdateFrameMaterialCommand, UpdatedFrameMaterialResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFrameMaterialRepository _frameMaterialRepository;
        private readonly FrameMaterialBusinessRules _frameMaterialBusinessRules;

        public UpdateFrameMaterialCommandHandler(IMapper mapper, IFrameMaterialRepository frameMaterialRepository,
                                         FrameMaterialBusinessRules frameMaterialBusinessRules)
        {
            _mapper = mapper;
            _frameMaterialRepository = frameMaterialRepository;
            _frameMaterialBusinessRules = frameMaterialBusinessRules;
        }

        public async Task<UpdatedFrameMaterialResponse> Handle(UpdateFrameMaterialCommand request, CancellationToken cancellationToken)
        {
            FrameMaterial? frameMaterial = await _frameMaterialRepository.GetAsync(predicate: fm => fm.Id == request.Id, cancellationToken: cancellationToken);
            await _frameMaterialBusinessRules.FrameMaterialShouldExistWhenSelected(frameMaterial);
            frameMaterial = _mapper.Map(request, frameMaterial);

            await _frameMaterialRepository.UpdateAsync(frameMaterial!);

            UpdatedFrameMaterialResponse response = _mapper.Map<UpdatedFrameMaterialResponse>(frameMaterial);
            return response;
        }
    }
}