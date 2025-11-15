using Application.Features.LensColors.Constants;
using Application.Features.LensColors.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.LensColors.Constants.LensColorsOperationClaims;

namespace Application.Features.LensColors.Commands.Create;

public class CreateLensColorCommand : IRequest<CreatedLensColorResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid ColorId { get; set; }

    public string[] Roles => [Admin, Write, LensColorsOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetLensColors"];

    public class CreateLensColorCommandHandler : IRequestHandler<CreateLensColorCommand, CreatedLensColorResponse>
    {
        private readonly IMapper _mapper;
        private readonly ILensColorRepository _lensColorRepository;
        private readonly LensColorBusinessRules _lensColorBusinessRules;

        public CreateLensColorCommandHandler(IMapper mapper, ILensColorRepository lensColorRepository,
                                         LensColorBusinessRules lensColorBusinessRules)
        {
            _mapper = mapper;
            _lensColorRepository = lensColorRepository;
            _lensColorBusinessRules = lensColorBusinessRules;
        }

        public async Task<CreatedLensColorResponse> Handle(CreateLensColorCommand request, CancellationToken cancellationToken)
        {
            LensColor lensColor = _mapper.Map<LensColor>(request);

            await _lensColorRepository.AddAsync(lensColor);

            CreatedLensColorResponse response = _mapper.Map<CreatedLensColorResponse>(lensColor);
            return response;
        }
    }
}