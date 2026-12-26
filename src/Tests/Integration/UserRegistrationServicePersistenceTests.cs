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
        // Given
        var repository = new UserRegistrationRepository(_dbContext);
        var service = new UserRegistrationService(repository);
        var request = new RegisterUserRequest("Test", "test-public-key");

        // When
        var result = await service.RegisterAsync(request);

        // Then
        Assert.True(result.Success);
        Assert.Null(result.Error);
        Assert.NotNull(result.User);

        var saved = await _dbContext.Users.SingleOrDefaultAsync(u => u.Id == result.User!.Id);
        Assert.NotNull(saved);
        Assert.Equal("Test", saved!.Username);
        Assert.Equal("test-public-key", saved.PublicKey);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }
}