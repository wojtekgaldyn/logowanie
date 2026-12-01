using System.Net;
using Xunit.Sdk;
using Logowanie;

namespace Logowanie.Tests
{
    public class ApiClientTests
    {
        [Fact]
        public async Task LoginProfile_WhenServerReturns401_ThrowsApiException()
        {
            // Arrange
            var handler = new FakeHttpMessageHandler( HttpStatusCode.Unauthorized,"Unauthorized");

            var apiClient = new ApiClient(handler);

            // Act
            var exception = await Assert.ThrowsAsync<ApiException>(() => apiClient.LoginProfile("test@example.com","wrongPassword"));

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized,exception.StatusCode);
        }
    }
}
