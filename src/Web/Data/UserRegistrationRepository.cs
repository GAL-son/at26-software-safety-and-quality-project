using System;
using Web.Models;
using Web.Services;

namespace Web.Data;

public class UserRegistrationRepository(AppDbContext dbContext) : IUserRegistrationRepository
{
    public async Task AddAsync(UserAccount user, CancellationToken cancellationToken = default)
    {
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
