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

namespace Application.Features.LensMaterials.Commands.Update;

public class UpdateLensMaterialCommand : IRequest<UpdatedLensMaterialResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid MaterialId { get; set; }

    public string[] Roles => [Admin, Write, LensMaterialsOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetLensMaterials"];

    public class UpdateLensMaterialCommandHandler : IRequestHandler<UpdateLensMaterialCommand, UpdatedLensMaterialResponse>
    {
        private readonly IMapper _mapper;
        private readonly ILensMaterialRepository _lensMaterialRepository;
        private readonly LensMaterialBusinessRules _lensMaterialBusinessRules;

        public UpdateLensMaterialCommandHandler(IMapper mapper, ILensMaterialRepository lensMaterialRepository,
                                         LensMaterialBusinessRules lensMaterialBusinessRules)
        {
            _mapper = mapper;
            _lensMaterialRepository = lensMaterialRepository;
            _lensMaterialBusinessRules = lensMaterialBusinessRules;
        }

        public async Task<UpdatedLensMaterialResponse> Handle(UpdateLensMaterialCommand request, CancellationToken cancellationToken)
        {
            LensMaterial? lensMaterial = await _lensMaterialRepository.GetAsync(predicate: lm => lm.Id == request.Id, cancellationToken: cancellationToken);
            await _lensMaterialBusinessRules.LensMaterialShouldExistWhenSelected(lensMaterial);
            lensMaterial = _mapper.Map(request, lensMaterial);

            await _lensMaterialRepository.UpdateAsync(lensMaterial!);

            UpdatedLensMaterialResponse response = _mapper.Map<UpdatedLensMaterialResponse>(lensMaterial);
            return response;
        }
    }
}