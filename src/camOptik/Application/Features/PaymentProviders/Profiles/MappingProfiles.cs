using Application.Features.PaymentProviders.Commands.Create;
using Application.Features.PaymentProviders.Commands.Delete;
using Application.Features.PaymentProviders.Commands.Update;
using Application.Features.PaymentProviders.Queries.GetById;
using Application.Features.PaymentProviders.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.PaymentProviders.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreatePaymentProviderCommand, PaymentProvider>().ReverseMap();
        CreateMap<PaymentProvider, CreatedPaymentProviderResponse>().ReverseMap();

        CreateMap<UpdatePaymentProviderCommand, PaymentProvider>().ReverseMap();
        CreateMap<PaymentProvider, UpdatedPaymentProviderResponse>().ReverseMap();

        CreateMap<DeletePaymentProviderCommand, PaymentProvider>().ReverseMap();
        CreateMap<PaymentProvider, DeletedPaymentProviderResponse>().ReverseMap();

        CreateMap<PaymentProvider, GetByIdPaymentProviderResponse>().ReverseMap();

        CreateMap<PaymentProvider, GetListPaymentProviderListItemDto>().ReverseMap();
        CreateMap<IPaginate<PaymentProvider>, GetListResponse<GetListPaymentProviderListItemDto>>().ReverseMap();
    }
}