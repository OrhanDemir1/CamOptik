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

namespace Application.Features.LensInfoes.Commands.Create;

public class CreateLensInfoCommand : IRequest<CreatedLensInfoResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid LensColorId { get; set; }
    public required Guid LensMaterialId { get; set; }
    public required short Size { get; set; }
    public required Measurement Measurement { get; set; }

    public string[] Roles => [Admin, Write, LensInfoesOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetLensInfoes"];

    public class CreateLensInfoCommandHandler : IRequestHandler<CreateLensInfoCommand, CreatedLensInfoResponse>
    {
        private readonly IMapper _mapper;
        private readonly ILensInfoRepository _lensInfoRepository;
        private readonly LensInfoBusinessRules _lensInfoBusinessRules;

        public CreateLensInfoCommandHandler(IMapper mapper, ILensInfoRepository lensInfoRepository,
                                         LensInfoBusinessRules lensInfoBusinessRules)
        {
            _mapper = mapper;
            _lensInfoRepository = lensInfoRepository;
            _lensInfoBusinessRules = lensInfoBusinessRules;
        }

        public async Task<CreatedLensInfoResponse> Handle(CreateLensInfoCommand request, CancellationToken cancellationToken)
        {
            LensInfo lensInfo = _mapper.Map<LensInfo>(request);

            await _lensInfoRepository.AddAsync(lensInfo);

            CreatedLensInfoResponse response = _mapper.Map<CreatedLensInfoResponse>(lensInfo);
            return response;
        }
    }
}