using System;
using Web.Data;
using Web.Models;
using Web.Models.DTO;

namespace Web.Services;

public sealed record RegisterUserResult(bool Success, string? Error = null, UserAccount? User = null);

public class UserRegistrationService(IUserRegistrationRepository repository)
{
    public Task<RegisterUserResult> RegisterAsync(RegisterUserRequest request)
    {
        var user = new UserAccount
        {
            Username = request.Username.Trim(),
            PublicKey = request.PublicKey.Trim()
        };

        return Task.FromResult(new RegisterUserResult(true, null, user));
    }
}
