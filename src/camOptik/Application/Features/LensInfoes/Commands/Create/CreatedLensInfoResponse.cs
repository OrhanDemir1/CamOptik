using NArchitecture.Core.Application.Responses;
using Domain.Enums;

namespace Application.Features.LensInfoes.Commands.Create;

public class CreatedLensInfoResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid LensColorId { get; set; }
    public Guid LensMaterialId { get; set; }
    public short Size { get; set; }
    public Measurement Measurement { get; set; }
}