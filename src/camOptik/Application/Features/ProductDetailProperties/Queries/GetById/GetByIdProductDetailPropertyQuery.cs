using Application.Features.ProductDetailProperties.Constants;
using Application.Features.ProductDetailProperties.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.ProductDetailProperties.Constants.ProductDetailPropertiesOperationClaims;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.ProductDetailProperties.Queries.GetById;

public class GetByIdProductDetailPropertyQuery : IRequest<GetByIdProductDetailPropertyResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdProductDetailPropertyQueryHandler : IRequestHandler<GetByIdProductDetailPropertyQuery, GetByIdProductDetailPropertyResponse>
    {
        private readonly IMapper _mapper;
        private readonly IProductDetailPropertyRepository _productDetailPropertyRepository;
        private readonly ProductDetailPropertyBusinessRules _productDetailPropertyBusinessRules;

        public GetByIdProductDetailPropertyQueryHandler(IMapper mapper, IProductDetailPropertyRepository productDetailPropertyRepository, ProductDetailPropertyBusinessRules productDetailPropertyBusinessRules)
        {
            _mapper = mapper;
            _productDetailPropertyRepository = productDetailPropertyRepository;
            _productDetailPropertyBusinessRules = productDetailPropertyBusinessRules;
        }

        public async Task<GetByIdProductDetailPropertyResponse> Handle(GetByIdProductDetailPropertyQuery request, CancellationToken cancellationToken)
        {
            ProductDetailProperty? productDetailProperty = await _productDetailPropertyRepository.GetAsync(
                predicate: pdp => pdp.Id == request.Id,
                include: pdp => pdp.Include(pdp => pdp.ProductDetail).ThenInclude(pd => pd.Product),
                cancellationToken: cancellationToken
            );

            await _productDetailPropertyBusinessRules.ProductDetailPropertyShouldExistWhenSelected(productDetailProperty);

            GetByIdProductDetailPropertyResponse response = _mapper.Map<GetByIdProductDetailPropertyResponse>(productDetailProperty);
            return response;
        }
    }
}