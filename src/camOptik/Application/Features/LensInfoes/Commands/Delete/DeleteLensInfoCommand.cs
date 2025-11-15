using Application.Features.LensInfoes.Constants;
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
using static Application.Features.LensInfoes.Constants.LensInfoesOperationClaims;

namespace Application.Features.LensInfoes.Commands.Delete;

public class DeleteLensInfoCommand : IRequest<DeletedLensInfoResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, LensInfoesOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetLensInfoes"];

    public class DeleteLensInfoCommandHandler : IRequestHandler<DeleteLensInfoCommand, DeletedLensInfoResponse>
    {
        private readonly IMapper _mapper;
        private readonly ILensInfoRepository _lensInfoRepository;
        private readonly LensInfoBusinessRules _lensInfoBusinessRules;

        public DeleteLensInfoCommandHandler(IMapper mapper, ILensInfoRepository lensInfoRepository,
                                         LensInfoBusinessRules lensInfoBusinessRules)
        {
            _mapper = mapper;
            _lensInfoRepository = lensInfoRepository;
            _lensInfoBusinessRules = lensInfoBusinessRules;
        }

        public async Task<DeletedLensInfoResponse> Handle(DeleteLensInfoCommand request, CancellationToken cancellationToken)
        {
            LensInfo? lensInfo = await _lensInfoRepository.GetAsync(predicate: li => li.Id == request.Id, cancellationToken: cancellationToken);
            await _lensInfoBusinessRules.LensInfoShouldExistWhenSelected(lensInfo);

            await _lensInfoRepository.DeleteAsync(lensInfo!);

            DeletedLensInfoResponse response = _mapper.Map<DeletedLensInfoResponse>(lensInfo);
            return response;
        }
    }
}