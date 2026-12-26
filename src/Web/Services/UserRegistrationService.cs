using System;
using Web.Data;
using Web.Models;
using Web.Models.DTO;

namespace Web.Services;

public sealed record RegisterUserResult(bool Success, string? Error = null, UserAccount? User = null);

public class UserRegistrationService(IUserRegistrationRepository repository)
{
    public async Task<RegisterUserResult> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken = default)
    {
        var user = new UserAccount
        {
            Username = request.Username.Trim(),
            PublicKey = request.PublicKey.Trim()
        };

        await repository.AddAsync(user, cancellationToken);

        return new RegisterUserResult(true, null, user);
    }
}
