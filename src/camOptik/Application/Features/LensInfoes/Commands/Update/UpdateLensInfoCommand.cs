using Application.Features.LensInfoes.Constants;
using Application.Features.LensInfoes.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using Domain.Enums;
using static Application.Features.LensInfoes.Constants.LensInfoesOperationClaims;

namespace Application.Features.LensInfoes.Commands.Update;

public class UpdateLensInfoCommand : IRequest<UpdatedLensInfoResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid LensColorId { get; set; }
    public required Guid LensMaterialId { get; set; }
    public required short Size { get; set; }
    public required Measurement Measurement { get; set; }

    public string[] Roles => [Admin, Write, LensInfoesOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetLensInfoes"];

    public class UpdateLensInfoCommandHandler : IRequestHandler<UpdateLensInfoCommand, UpdatedLensInfoResponse>
    {
        private readonly IMapper _mapper;
        private readonly ILensInfoRepository _lensInfoRepository;
        private readonly LensInfoBusinessRules _lensInfoBusinessRules;

        public UpdateLensInfoCommandHandler(IMapper mapper, ILensInfoRepository lensInfoRepository,
                                         LensInfoBusinessRules lensInfoBusinessRules)
        {
            _mapper = mapper;
            _lensInfoRepository = lensInfoRepository;
            _lensInfoBusinessRules = lensInfoBusinessRules;
        }

        public async Task<UpdatedLensInfoResponse> Handle(UpdateLensInfoCommand request, CancellationToken cancellationToken)
        {
            LensInfo? lensInfo = await _lensInfoRepository.GetAsync(predicate: li => li.Id == request.Id, cancellationToken: cancellationToken);
            await _lensInfoBusinessRules.LensInfoShouldExistWhenSelected(lensInfo);
            lensInfo = _mapper.Map(request, lensInfo);

            await _lensInfoRepository.UpdateAsync(lensInfo!);

            UpdatedLensInfoResponse response = _mapper.Map<UpdatedLensInfoResponse>(lensInfo);
            return response;
        }
    }
}