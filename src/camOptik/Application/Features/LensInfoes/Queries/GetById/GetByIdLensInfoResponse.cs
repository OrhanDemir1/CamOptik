using NArchitecture.Core.Application.Responses;
using Domain.Enums;

namespace Application.Features.LensInfoes.Queries.GetById;

public class GetByIdLensInfoResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid LensColorId { get; set; }
    public Guid LensMaterialId { get; set; }
    public string LensColorName { get; set; }
    public string LensMaterialName { get; set; }
    public short Size { get; set; }
    public Measurement Measurement { get; set; }
}