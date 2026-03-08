using Microsoft.AspNetCore.Identity.Data;

namespace MigraziiRabotaitePj.MigraziiRabotaitePj.IntegrationTests
{
    public class AuthInterationTests
    {
        private readonly HttpClient _client;

        public AuthInterationTests(HttpClient client)
        {
            _client = client;
        }

        [Fact]
        public async Task Register_Returns_Token()
        {
            var req = new RegisterRequest
            {
                Email = "Chimin@testmail.com",
                Password = "password",
            };

            var resp = await _client.PostAsJsonAsync("/api/auth/register", req);

            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
            var body = await resp.Content.ReadFromJsonAsync<AuthResponse>();
            Assert.NotNull(body);
            Assert.False(string.IsNullOrEmpty(body.Accesstoken));
            Assert.False(string.IsNullOrEmpty(body.RefreshToken));

        }
    }
}
