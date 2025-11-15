using NArchitecture.Core.Application.Responses;

namespace Application.Features.Addresses.Queries.GetById;

public class GetByIdAddressResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid StreetId { get; set; }
    public string StreetName { get; set; }
    public string NeighbourhoodName { get; set; }
    public string CountyName { get; set; }
    public string CityName { get; set; }
    public string? PostalCode { get; set; }
    public string? BuildingNumber { get; set; }
    public string? Floor { get; set; }
    public string? ApartmentNumber { get; set; }
    public string? ApartmentName { get; set; }
    public string? AdditionalInfo { get; set; }
}