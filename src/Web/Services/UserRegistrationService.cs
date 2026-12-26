using System;
using Web.Models;
using Web.Models.DTO;

namespace Web.Services;

public sealed record RegisterUserResult(bool Success, string? Error = null, UserAccount? User = null);

public class UserRegistrationService
{
    public Task<RegisterUserResult> RegisterAsync(RegisterUserRequest request)
    {
        throw new NotImplementedException();
    }
}
