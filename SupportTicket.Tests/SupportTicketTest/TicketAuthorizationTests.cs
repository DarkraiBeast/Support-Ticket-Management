using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using SupportTicket.API.Data;
using SupportTicket.API.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace SupportTicket.Tests
{
    [TestFixture]
    public class TicketAuthorizationTests
    {
        private CustomWebApplicationFactory _factory = null!;
        private HttpClient _client = null!;

        private ApplicationUser _userA = null!;
        private ApplicationUser _userB = null!;
        private ApplicationUser _admin = null!;

        private Ticket _userATicket = null!;
        private Ticket _userBTicket = null!;
        private Ticket _closedTicket = null!;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            _factory = new CustomWebApplicationFactory();
            _client = _factory.CreateClient();
        }

        [SetUp]
        public async Task Setup()
        {
            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();
            // Ensure roles exist.


            foreach (var role in new[] { "User", "Admin" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create two users and one admin for this test.
            var uniqueId = Guid.NewGuid().ToString("N");

            _userA = await CreateUser(
                userManager, $"userA_{uniqueId}@test.com", "User");

            _userB = await CreateUser(
                userManager, $"userB_{uniqueId}@test.com", "User");

            _admin = await CreateUser(
                userManager, $"admin_{uniqueId}@test.com", "Admin");

            // Create tickets directly in the test database.
            _userATicket = CreateTicket(_userA, "User A Open Ticket", "Open");
            _userBTicket = CreateTicket(_userB, "User B Open Ticket", "Open");
            _closedTicket = CreateTicket(_userA, "User A Closed Ticket", "Closed");

            context.Tickets.AddRange(
                _userATicket,
                _userBTicket,
                _closedTicket);

            await context.SaveChangesAsync();


            _client.DefaultRequestHeaders.Authorization = null;
        }

        private static async Task<ApplicationUser> CreateUser(
            UserManager<ApplicationUser> userManager,
            string email,
            string role)
        {
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = email,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, "Test@123");

            if (!result.Succeeded)
            {
                throw new Exception(string.Join(
                    ", ", result.Errors.Select(e => e.Description)));
            }

            var roleResult = await userManager.AddToRoleAsync(user, role);

            if (!roleResult.Succeeded)
            {
                throw new Exception(string.Join(
                    ", ", roleResult.Errors.Select(e => e.Description)));
            }

            return user;
        }

        private static Ticket CreateTicket(
            ApplicationUser user,
            string title,
            string status)
        {
            return new Ticket
            {
                Title = title,
                Description = "Test ticket description",
                Status = status,
                CreatedBy = user.Id,
                Creator = user,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        private void AuthorizeAs(ApplicationUser user, string role)
        {
            var configuration = _factory.Services
                .GetRequiredService<IConfiguration>();

            var key = configuration["Jwt:Key"]
                ?? throw new Exception("JWT key is missing.");

            var issuer = configuration["Jwt:Issuer"];
            var audience = configuration["Jwt:Audience"];

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(ClaimTypes.Email, user.Email!),

                new Claim("role", role)
            };

            var signingKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key));

            var credentials = new SigningCredentials(
                signingKey,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials);

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", tokenString);
        }

        // TEST 1: Accessing ticket endpoints without authentication should return Unauthorized.
        [Test]
        public async Task GetTickets_WithoutAuthentication_ReturnsUnauthorized()
        {
            _client.DefaultRequestHeaders.Authorization = null;

            var response = await _client.GetAsync("/api/tickets");

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        // TEST 2:  User A cannot read User B's ticket.
        [Test]
        public async Task UserCannotReadAnotherUsersTicket_ReturnsNotFound()
        {
            AuthorizeAs(_userA, "User");

            var response = await _client.GetAsync(
                $"/api/tickets/{_userBTicket.Id}");

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.NotFound));
        }

        // TEST 3: User A cannot edit User B's ticket.
        [Test]
        public async Task UserCannotEditAnotherUsersTicket_ReturnsNotFound()
        {
            AuthorizeAs(_userA, "User");

            var request = new
            {
                Title = "Trying to edit another user's ticket",
                Description = "This update should not be allowed."
            };

            var response = await _client.PutAsJsonAsync(
                $"/api/tickets/{_userBTicket.Id}",
                request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.NotFound));
        }

        // TEST 4: A normal User cannot change ticket status.
        [Test]
        public async Task UserCannotChangeTicketStatus_ReturnsForbidden()
        {
            AuthorizeAs(_userA, "User");

            var request = new
            {
                Status = "Closed"
            };

            var response = await _client.PutAsJsonAsync(
                $"/api/tickets/{_userATicket.Id}/status",
                request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.Forbidden));
        }

        // TEST 5: Admin can change ticket status.
        [Test]
        public async Task AdminCanChangeTicketStatus_ReturnsOk()
        {
            AuthorizeAs(_admin, "Admin");

            var request = new
            {
                Status = "InProgress"
            };

            var response = await _client.PutAsJsonAsync(
                $"/api/tickets/{_userATicket.Id}/status",
                request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));
        }

        // TEST 6: User cannot edit their own Closed ticket.
        [Test]
        public async Task UserCannotEditOwnClosedTicket_ReturnsBadRequest()
        {
            AuthorizeAs(_userA, "User");

            var request = new
            {
                Title = "Trying to edit a closed ticket",
                Description = "This update should not be allowed."
            };

            var response = await _client.PutAsJsonAsync(
                $"/api/tickets/{_closedTicket.Id}",
                request);

            Assert.That(    
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest));
        }

       

        // Test 7: User can create a new ticket.
        [Test]
        public async Task UserCanCreateTicket_ReturnsCreated()
        {
            AuthorizeAs(_userA, "User");

            var request = new
            {
                Title = "New test ticket",
                Description = "Testing ticket creation."
            };

            var response = await _client.PostAsJsonAsync(
                "/api/tickets", request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.Created));
        }

        // Test 8: Created ticket has "Open" status and correct owner.
        [Test]
        public async Task CreatedTicket_HasOpenStatusAndCorrectOwner()
        {
            AuthorizeAs(_userA, "User");

            var request = new
            {
                Title = "Ownership test",
                Description = "Checking ticket ownership."
            };

            var response = await _client.PostAsJsonAsync(
                "/api/tickets", request);

            var responseBody = await response.Content.ReadAsStringAsync();

            using var json = JsonDocument.Parse(responseBody);

            var ticket = json.RootElement;

            Assert.That(
                ticket.GetProperty("status").GetString(),
                Is.EqualTo("Open"));

            Assert.That(
                ticket.GetProperty("createdBy").GetString(),
                Is.EqualTo(_userA.Id));
        }
        // Test 9: User can read their own ticket.
        [Test]
        public async Task UserCanReadOwnTicket_ReturnsOk()
        {
            AuthorizeAs(_userA, "User");

            var response = await _client.GetAsync(
                $"/api/tickets/{_userATicket.Id}");

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));
        }
        // Test 10: User can edit their own Open ticket.
        [Test]
        public async Task UserCanEditOwnOpenTicket_ReturnsOk()
        {
            AuthorizeAs(_userA, "User");

            var request = new
            {
                Title = "Updated ticket title",
                Description = "Updated ticket description."
            };

            var response = await _client.PutAsJsonAsync(
                $"/api/tickets/{_userATicket.Id}", request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var updatedTicket = await context.Tickets.FindAsync(
                _userATicket.Id);

            Assert.That(
                updatedTicket!.Title,
                Is.EqualTo("Updated ticket title"));
        }

        // Test 11: Admin can read another user's ticket.
        [Test]
        public async Task AdminCanReadAnotherUsersTicket_ReturnsOk()
        {
            AuthorizeAs(_admin, "Admin");

            var response = await _client.GetAsync(
                $"/api/tickets/{_userBTicket.Id}");

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));
        }

        // Test 12: Admin can edit another user's ticket.
        [Test]
        public async Task UserCanSeeOnlyOwnTickets_WhenMineIsTrue()
        {
            AuthorizeAs(_userA, "User");

            var response = await _client.GetAsync(
                "/api/tickets?mine=true&page=1&pageSize=10");

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            var data = await response.Content
                .ReadFromJsonAsync<JsonElement>();

            var items = data.GetProperty("items");

            Assert.That(items.GetArrayLength(), Is.EqualTo(2));

            foreach (var ticket in items.EnumerateArray())
            {
                Assert.That(
                    ticket.GetProperty("isOwner").GetBoolean(),
                    Is.True);
            }
        }

        // Test 13: Admin can retrieve all tickets.
        [Test]
        public async Task AdminCanRetrieveAllTickets_ReturnsAllTickets()
        {
            AuthorizeAs(_admin, "Admin");

            var response = await _client.GetAsync(
                "/api/tickets?page=1&pageSize=10");

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            var data = await response.Content
                .ReadFromJsonAsync<JsonElement>();

            var items = data.GetProperty("items");

            Assert.That(items.GetArrayLength(), Is.EqualTo(3));

            Assert.That(
                data.GetProperty("totalCount").GetInt32(),
                Is.EqualTo(3));
        }

        // Test 14: User can retrieve only their own tickets.
        [Test]
        public async Task GetTickets_WithOpenStatus_ReturnsOnlyOpenTickets()
        {
            AuthorizeAs(_admin, "Admin");

            var response = await _client.GetAsync(
                "/api/tickets?status=Open&page=1&pageSize=10");

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            var data = await response.Content
                .ReadFromJsonAsync<JsonElement>();

            var items = data.GetProperty("items");

            Assert.That(items.GetArrayLength(), Is.EqualTo(2));

            foreach (var ticket in items.EnumerateArray())
            {
                Assert.That(
                    ticket.GetProperty("status").GetString(),
                    Is.EqualTo("Open"));
            }
        }

        // Test 15: Invalid status filter returns BadRequest.
        [Test]
        public async Task GetTickets_WithInvalidStatus_ReturnsBadRequest()
        {
            AuthorizeAs(_admin, "Admin");

            var response = await _client.GetAsync(
                "/api/tickets?status=Invalid&page=1&pageSize=10");

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest));
        }

        // Test 16: Invalid pagination values return BadRequest.
        [Test]
        public async Task GetTickets_WithInvalidPagination_ReturnsBadRequest()
        {
            AuthorizeAs(_admin, "Admin");

            var response = await _client.GetAsync(
                "/api/tickets?page=0&pageSize=10");

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest));
        }


        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            _client.Dispose();
            _factory.Dispose();
        }
    }
}