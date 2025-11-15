using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class Address : Entity<Guid>
{
    public Guid StreetId { get; set; }
    public string? PostalCode { get; set; }
    public string? BuildingNumber { get; set; }
    public string? Floor { get; set; }
    public string? ApartmentNumber { get; set; }
    public string? ApartmentName { get; set; }
    public string? AdditionalInfo { get; set; }

    public virtual Street? Street { get; set; }

    public virtual ICollection<CustomerAddress> CustomerAddresses { get; set; }

    public Address()
    {
        CustomerAddresses = new HashSet<CustomerAddress>();
    }

    public Address(Guid streetId, string? postalCode, 
                  string? buildingNumber, string? floor, string? apartmentNumber, string? apartmentName, string? additionalInfo) : this()
    {
        StreetId = streetId;
        PostalCode = postalCode;
        BuildingNumber = buildingNumber;
        Floor = floor;
        ApartmentNumber = apartmentNumber;
        ApartmentName = apartmentName;
        AdditionalInfo = additionalInfo;
    }
}