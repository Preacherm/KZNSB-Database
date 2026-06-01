using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.DTOs.Request;
using DisabilityServices.Core.Entities;
using DisabilityServices.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using DisabilityServices.Core.Enums;


namespace DisabilityServices.Tests.Integration
{
    public class PersonsIntegrationTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;
        private readonly DisabilityServicesDbContext _context;

        public PersonsIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Remove the app's DbContext registration
                    services.RemoveAll(typeof(DbContextOptions<DisabilityServicesDbContext>));

                    // Add DbContext using an in-memory database for testing
                    services.AddDbContext<DisabilityServicesDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid());
                    });
                });
            });

            _client = _factory.CreateClient();

            // Get the in-memory database context
            var scope = _factory.Services.CreateScope();
            _context = scope.ServiceProvider.GetRequiredService<DisabilityServicesDbContext>();
            _context.Database.EnsureCreated();
        }

        [Fact]
        public async Task CreatePerson_ValidData_ReturnsCreatedResult()
        {
            // Arrange
            await SeedTestData();
            var token = await GetValidJwtToken();
            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var request = new CreatePersonRequest
            {
                FirstName = "Integration",
                LastName = "Test",
                DateOfBirth = new DateTime(1985, 5, 15),
                Province = "Western Cape",
                ConsentDataSharing = true
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/persons", request);

            // Assert
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<PersonDto>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            Assert.NotNull(result);
            Assert.Equal(request.FirstName, result.FirstName);
            Assert.Equal(request.LastName, result.LastName);
        }

        [Fact]
        public async Task GetPersons_WithValidToken_ReturnsPersons()
        {
            // Arrange
            await SeedTestData();
            var token = await GetValidJwtToken();
            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.GetAsync("/api/persons");

            // Assert
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            Assert.Contains("John", content);
        }

        [Fact]
        public async Task GetPersons_WithoutToken_ReturnsUnauthorized()
        {
            // Act
            var response = await _client.GetAsync("/api/persons");

            // Assert
            Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
        }

        private async Task SeedTestData()
        {
            var org = new Organization
            {
                Name = "Test Organization",
                OrganizationType = OrganizationType.Government,
                Province = Province.WesternCape,
                IsActive = true
            };
            _context.Organizations.Add(org);

            var user = new ApplicationUser
            {
                UserName = "test@example.com",
                Email = "test@example.com",
                FirstName = "Test",
                LastName = "User",
                Role = UserRole.SocialWorker,
                OrganizationId = org.Id,
                EmailConfirmed = true,
                IsActive = true
            };
            _context.Users.Add(user);

            var person = new Person
            {
                FirstName = "John",
                LastName = "Doe",
                Province = Province.WesternCape,
                ConsentDataSharing = true,
                ConsentTimestamp = DateTime.UtcNow
            };
            _context.Persons.Add(person);

            await _context.SaveChangesAsync();
        }

        private async Task<string> GetValidJwtToken()
        {
            // In a real scenario, you'd authenticate and get a token
            // For testing, we'll create a mock token or use a test authentication scheme
            var loginRequest = new
            {
                Email = "test@example.com",
                Password = "TestPassword123!"
            };

            // This would need to be implemented based on your auth setup
            // For now, return a mock token
            return "mock-jwt-token-for-testing";
        }

        public void Dispose()
        {
            _context.Dispose();
            _client.Dispose();
        }
    }
}
