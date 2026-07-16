using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Application.DTOs.Auth;
using Infrastructure.Data;

namespace API.Tests
{
    public class IntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public IntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                    if (descriptor != null)
                    {
                        services.Remove(descriptor);
                    }

                    var connection = new SqliteConnection("DataSource=:memory:");
                    connection.Open();

                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseSqlite(connection);
                    });

                    var sp = services.BuildServiceProvider();
                    using var scope = sp.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    db.Database.EnsureCreated();
                });
            });
        }

        [Fact]
        public async Task Login_WithValidCredentials_ReturnsToken()
        {
            var client = _factory.CreateClient();

            var registerRequest = new RegisterRequest
            {
                Username = "testadmin",
                Password = "AdminPassword123!",
                Role = "Admin"
            };
            await client.PostAsJsonAsync("/api/v1/auth/register", registerRequest);

            var loginRequest = new LoginRequest
            {
                Username = "testadmin",
                Password = "AdminPassword123!"
            };

            var response = await client.PostAsJsonAsync("/api/v1/auth/login", loginRequest);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var authResult = await response.Content.ReadFromJsonAsync<LoginResponse>();
            Assert.NotNull(authResult);
            Assert.NotNull(authResult.Token);
            Assert.Equal("testadmin", authResult.Username);
        }

        [Fact]
        public async Task GetProducts_WithoutAuthorization_ReturnsUnauthorized()
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/api/v1/products");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
