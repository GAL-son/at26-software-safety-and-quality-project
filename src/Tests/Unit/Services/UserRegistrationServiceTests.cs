using Web.Models;
using Web.Models.DTO;
using Web.Services;
using Xunit;

namespace Tests.Services;

public class UserRegistrationServiceTests
{
    [Fact]
    public async Task RegisterAsync_ValidRequest_ReturnsSuccessWithUserAccount()
    {
        // Given
        string userName = "Test";
        string publicKey = "test-public-key";
 

        var service = new UserRegistrationService();
        var request = new RegisterUserRequest(userName, publicKey);

        // When
        var result = await service.RegisterAsync(request);

        // Then
        Assert.True(result.Success);
        Assert.Null(result.Error);
        Assert.NotNull(result.User);
        Assert.NotEqual(Guid.Empty, result.User.Id);
        Assert.Equal(userName, result.User.Username);
        Assert.Equal(publicKey, result.User.PublicKey);
    }
}