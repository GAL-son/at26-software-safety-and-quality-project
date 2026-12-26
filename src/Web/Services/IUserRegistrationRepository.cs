using System;
using Web.Models;

namespace Web.Services;

public interface IUserRegistrationRepository
{
    Task AddAsync(UserAccount user, CancellationToken cancellationToken = default);
}
