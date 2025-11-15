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

namespace Application.Features.FrameMaterials.Commands.Create;

public class CreateFrameMaterialCommand : IRequest<CreatedFrameMaterialResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid MaterialId { get; set; }

    public string[] Roles => [Admin, Write, FrameMaterialsOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetFrameMaterials"];

    public class CreateFrameMaterialCommandHandler : IRequestHandler<CreateFrameMaterialCommand, CreatedFrameMaterialResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFrameMaterialRepository _frameMaterialRepository;
        private readonly FrameMaterialBusinessRules _frameMaterialBusinessRules;

        public CreateFrameMaterialCommandHandler(IMapper mapper, IFrameMaterialRepository frameMaterialRepository,
                                         FrameMaterialBusinessRules frameMaterialBusinessRules)
        {
            _mapper = mapper;
            _frameMaterialRepository = frameMaterialRepository;
            _frameMaterialBusinessRules = frameMaterialBusinessRules;
        }

        public async Task<CreatedFrameMaterialResponse> Handle(CreateFrameMaterialCommand request, CancellationToken cancellationToken)
        {
            FrameMaterial frameMaterial = _mapper.Map<FrameMaterial>(request);

            await _frameMaterialRepository.AddAsync(frameMaterial);

            CreatedFrameMaterialResponse response = _mapper.Map<CreatedFrameMaterialResponse>(frameMaterial);
            return response;
        }
    }
}