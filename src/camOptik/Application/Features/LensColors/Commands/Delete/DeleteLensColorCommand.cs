using Application.Features.LensColors.Constants;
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

namespace Application.Features.LensColors.Commands.Delete;

public class DeleteLensColorCommand : IRequest<DeletedLensColorResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, LensColorsOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetLensColors"];

    public class DeleteLensColorCommandHandler : IRequestHandler<DeleteLensColorCommand, DeletedLensColorResponse>
    {
        private readonly IMapper _mapper;
        private readonly ILensColorRepository _lensColorRepository;
        private readonly LensColorBusinessRules _lensColorBusinessRules;

        public DeleteLensColorCommandHandler(IMapper mapper, ILensColorRepository lensColorRepository,
                                         LensColorBusinessRules lensColorBusinessRules)
        {
            _mapper = mapper;
            _lensColorRepository = lensColorRepository;
            _lensColorBusinessRules = lensColorBusinessRules;
        }

        public async Task<DeletedLensColorResponse> Handle(DeleteLensColorCommand request, CancellationToken cancellationToken)
        {
            LensColor? lensColor = await _lensColorRepository.GetAsync(predicate: lc => lc.Id == request.Id, cancellationToken: cancellationToken);
            await _lensColorBusinessRules.LensColorShouldExistWhenSelected(lensColor);

            await _lensColorRepository.DeleteAsync(lensColor!);

            DeletedLensColorResponse response = _mapper.Map<DeletedLensColorResponse>(lensColor);
            return response;
        }
    }
}