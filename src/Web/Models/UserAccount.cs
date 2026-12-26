using System;

namespace Web.Models;

public class UserAccount
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Username {get; set;}
    public required string PublicKey {get; set;}
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
