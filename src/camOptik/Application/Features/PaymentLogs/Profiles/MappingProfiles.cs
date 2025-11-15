using Application.Features.PaymentLogs.Commands.Create;
using Application.Features.PaymentLogs.Commands.Delete;
using Application.Features.PaymentLogs.Commands.Update;
using Application.Features.PaymentLogs.Queries.GetById;
using Application.Features.PaymentLogs.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.PaymentLogs.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreatePaymentLogCommand, PaymentLog>().ReverseMap();
        CreateMap<PaymentLog, CreatedPaymentLogResponse>().ReverseMap();

        CreateMap<UpdatePaymentLogCommand, PaymentLog>().ReverseMap();
        CreateMap<PaymentLog, UpdatedPaymentLogResponse>().ReverseMap();

        CreateMap<DeletePaymentLogCommand, PaymentLog>().ReverseMap();
        CreateMap<PaymentLog, DeletedPaymentLogResponse>().ReverseMap();

        CreateMap<PaymentLog, GetByIdPaymentLogResponse>()
            .ForMember(destinationMember: pl => pl.CustomerFirstName, memberOptions: opt => opt.MapFrom(pl => pl.Order.CustomerAddress.Customer.FirstName))
            .ForMember(destinationMember: pl => pl.CustomerLastName, memberOptions: opt => opt.MapFrom(pl => pl.Order.CustomerAddress.Customer.LastName))
            .ForMember(destinationMember: pl => pl.CurrencyName, memberOptions: opt => opt.MapFrom(pl => pl.Currency.Name))
            .ForMember(destinationMember: pl => pl.CardBinInfoBankName, memberOptions: opt => opt.MapFrom(pl => pl.CardBinInfo.BankName))
            .ForMember(destinationMember: pl => pl.CardBinInfoCardFamilyName, memberOptions: opt => opt.MapFrom(pl => pl.CardBinInfo.CardFamilyName))
            .ForMember(destinationMember: pl => pl.PaymentProviderName, memberOptions: opt => opt.MapFrom(pl => pl.PaymentProvider.Name))
            .ReverseMap();

        CreateMap<PaymentLog, GetListPaymentLogListItemDto>()
            .ForMember(destinationMember: pl => pl.CustomerFirstName, memberOptions: opt => opt.MapFrom(pl => pl.Order.CustomerAddress.Customer.FirstName))
            .ForMember(destinationMember: pl => pl.CustomerLastName, memberOptions: opt => opt.MapFrom(pl => pl.Order.CustomerAddress.Customer.LastName))
            .ForMember(destinationMember: pl => pl.CurrencyName, memberOptions: opt => opt.MapFrom(pl => pl.Currency.Name))
            .ForMember(destinationMember: pl => pl.CardBinInfoBankName, memberOptions: opt => opt.MapFrom(pl => pl.CardBinInfo.BankName))
            .ForMember(destinationMember: pl => pl.CardBinInfoCardFamilyName, memberOptions: opt => opt.MapFrom(pl => pl.CardBinInfo.CardFamilyName))
            .ForMember(destinationMember: pl => pl.PaymentProviderName, memberOptions: opt => opt.MapFrom(pl => pl.PaymentProvider.Name))
            .ReverseMap();

        CreateMap<IPaginate<PaymentLog>, GetListResponse<GetListPaymentLogListItemDto>>().ReverseMap();
    }
}