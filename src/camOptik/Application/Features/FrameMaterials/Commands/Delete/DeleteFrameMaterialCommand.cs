using Application.Features.FrameMaterials.Constants;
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

namespace Application.Features.FrameMaterials.Commands.Delete;

public class DeleteFrameMaterialCommand : IRequest<DeletedFrameMaterialResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, FrameMaterialsOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetFrameMaterials"];

    public class DeleteFrameMaterialCommandHandler : IRequestHandler<DeleteFrameMaterialCommand, DeletedFrameMaterialResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFrameMaterialRepository _frameMaterialRepository;
        private readonly FrameMaterialBusinessRules _frameMaterialBusinessRules;

        public DeleteFrameMaterialCommandHandler(IMapper mapper, IFrameMaterialRepository frameMaterialRepository,
                                         FrameMaterialBusinessRules frameMaterialBusinessRules)
        {
            _mapper = mapper;
            _frameMaterialRepository = frameMaterialRepository;
            _frameMaterialBusinessRules = frameMaterialBusinessRules;
        }

        public async Task<DeletedFrameMaterialResponse> Handle(DeleteFrameMaterialCommand request, CancellationToken cancellationToken)
        {
            FrameMaterial? frameMaterial = await _frameMaterialRepository.GetAsync(predicate: fm => fm.Id == request.Id, cancellationToken: cancellationToken);
            await _frameMaterialBusinessRules.FrameMaterialShouldExistWhenSelected(frameMaterial);

            await _frameMaterialRepository.DeleteAsync(frameMaterial!);

            DeletedFrameMaterialResponse response = _mapper.Map<DeletedFrameMaterialResponse>(frameMaterial);
            return response;
        }
    }
}