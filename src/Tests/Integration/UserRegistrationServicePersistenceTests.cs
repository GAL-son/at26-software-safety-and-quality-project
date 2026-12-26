using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Web.Data;
using Web.Models.DTO;
using Web.Services;
using Xunit;

namespace Tests.Services;

public class UserRegistrationServicePersistenceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _dbContext;

    public UserRegistrationServicePersistenceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new AppDbContext(options);
        _dbContext.Database.EnsureCreated();
    }

    [Fact]
    public async Task RegisterAsync_ValidRequest_PersistsUserAccountToSqlite()
    {
        var service = new UserRegistrationService(_dbContext);
        var request = new RegisterUserRequest("alice", "sample-public-key");

        var result = await service.RegisterAsync(request);

        Assert.True(result.Success);
        Assert.NotNull(result.User);

        var saved = await _dbContext.Users.SingleOrDefaultAsync(u => u.Id == result.User!.Id);
        Assert.NotNull(saved);
        Assert.Equal("alice", saved!.Username);
        Assert.Equal("sample-public-key", saved.PublicKey);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }
}