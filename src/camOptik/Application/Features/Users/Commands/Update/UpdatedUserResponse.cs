using NArchitecture.Core.Application.Responses;

namespace Application.Features.Users.Commands.Update;

public class UpdatedUserResponse : IResponse
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    public bool Status { get; set; }

    public UpdatedUserResponse()
    {
        Email = string.Empty;
    }

    public UpdatedUserResponse(Guid id, string email, bool status)
    {
        Id = id;
        Email = email;
        Status = status;
    }
}
