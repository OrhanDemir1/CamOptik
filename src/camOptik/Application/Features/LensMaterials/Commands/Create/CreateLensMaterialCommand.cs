using Application.Features.LensMaterials.Constants;
using Application.Features.LensMaterials.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.LensMaterials.Constants.LensMaterialsOperationClaims;

namespace Application.Features.LensMaterials.Commands.Create;

public class CreateLensMaterialCommand : IRequest<CreatedLensMaterialResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid MaterialId { get; set; }

    public string[] Roles => [Admin, Write, LensMaterialsOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetLensMaterials"];

    public class CreateLensMaterialCommandHandler : IRequestHandler<CreateLensMaterialCommand, CreatedLensMaterialResponse>
    {
        private readonly IMapper _mapper;
        private readonly ILensMaterialRepository _lensMaterialRepository;
        private readonly LensMaterialBusinessRules _lensMaterialBusinessRules;

        public CreateLensMaterialCommandHandler(IMapper mapper, ILensMaterialRepository lensMaterialRepository,
                                         LensMaterialBusinessRules lensMaterialBusinessRules)
        {
            _mapper = mapper;
            _lensMaterialRepository = lensMaterialRepository;
            _lensMaterialBusinessRules = lensMaterialBusinessRules;
        }

        public async Task<CreatedLensMaterialResponse> Handle(CreateLensMaterialCommand request, CancellationToken cancellationToken)
        {
            LensMaterial lensMaterial = _mapper.Map<LensMaterial>(request);

            await _lensMaterialRepository.AddAsync(lensMaterial);

            CreatedLensMaterialResponse response = _mapper.Map<CreatedLensMaterialResponse>(lensMaterial);
            return response;
        }
    }
}