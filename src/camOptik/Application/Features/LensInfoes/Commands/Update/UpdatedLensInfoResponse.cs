using NArchitecture.Core.Application.Responses;
using Domain.Enums;

namespace Application.Features.LensInfoes.Commands.Update;

public class UpdatedLensInfoResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid LensColorId { get; set; }
    public Guid LensMaterialId { get; set; }
    public short Size { get; set; }
    public Measurement Measurement { get; set; }
}