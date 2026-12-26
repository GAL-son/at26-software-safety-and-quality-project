using System;

namespace Web.Models.DTO;

public sealed record RegisterUserRequest(string Username, string PublicKey);
