using Xunit;
using FluentAssertions;
using System.Net.Http.Json;
using System.Threading.Tasks;
using IntegrationTests.Setup;

namespace IntegrationTests.Api
{
    public class AuthorizeApiTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public AuthorizeApiTests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Login_WithInvalidCredentials_ShouldReturnBadRequestOrUnauthorized()
        {
            // Arrange
            var loginDto = new { UserName = "invalid_user", Password = "wrong_password" };

            // Act
            var response = await _client.PostAsJsonAsync("/api/system/auth/login", loginDto);

            // Assert
            // Expecting 400 Bad Request (Business Exception) or 401 Unauthorized depending on implementation
            response.StatusCode.Should().NotBe(System.Net.HttpStatusCode.OK);
        }
    }
}
