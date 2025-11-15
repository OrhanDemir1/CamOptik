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

namespace Application.Features.LensColors.Commands.Update;

public class UpdateLensColorCommand : IRequest<UpdatedLensColorResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid ColorId { get; set; }

    public string[] Roles => [Admin, Write, LensColorsOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetLensColors"];

    public class UpdateLensColorCommandHandler : IRequestHandler<UpdateLensColorCommand, UpdatedLensColorResponse>
    {
        private readonly IMapper _mapper;
        private readonly ILensColorRepository _lensColorRepository;
        private readonly LensColorBusinessRules _lensColorBusinessRules;

        public UpdateLensColorCommandHandler(IMapper mapper, ILensColorRepository lensColorRepository,
                                         LensColorBusinessRules lensColorBusinessRules)
        {
            _mapper = mapper;
            _lensColorRepository = lensColorRepository;
            _lensColorBusinessRules = lensColorBusinessRules;
        }

        public async Task<UpdatedLensColorResponse> Handle(UpdateLensColorCommand request, CancellationToken cancellationToken)
        {
            LensColor? lensColor = await _lensColorRepository.GetAsync(predicate: lc => lc.Id == request.Id, cancellationToken: cancellationToken);
            await _lensColorBusinessRules.LensColorShouldExistWhenSelected(lensColor);
            lensColor = _mapper.Map(request, lensColor);

            await _lensColorRepository.UpdateAsync(lensColor!);

            UpdatedLensColorResponse response = _mapper.Map<UpdatedLensColorResponse>(lensColor);
            return response;
        }
    }
}