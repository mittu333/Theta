using System.Net.Http.Json;
using FluentAssertions;
using Theta.Application.DTOs.Auth;
using Theta.Application.DTOs.Trips;
using Xunit;

namespace Theta.Tests.Integration;

public class FlowTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public FlowTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task FullUserJourney_ShouldWork()
    {
        // 1. Register Traveler
        var travelerReg = new RegisterDto("traveler@test.com", "Password123!", "Traveler");
        var regRes = await _client.PostAsJsonAsync("/api/v1/auth/register", travelerReg);
        regRes.EnsureSuccessStatusCode();
        var travelerAuth = await regRes.Content.ReadFromJsonAsync<AuthResponse>();
        travelerAuth.Should().NotBeNull();
        string travelerToken = travelerAuth!.Token;

        // 2. Register Companion
        var companionReg = new RegisterDto("companion@test.com", "Password123!", "Companion");
        var regRes2 = await _client.PostAsJsonAsync("/api/v1/auth/register", companionReg);
        regRes2.EnsureSuccessStatusCode();
        var companionAuth = await regRes2.Content.ReadFromJsonAsync<AuthResponse>();
        string companionToken = companionAuth!.Token;

        // 3. Traveler Creates Trip
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", travelerToken);
        var tripDto = new CreateTripDto 
        { 
            FromAirport = "SFO", 
            ToAirport = "JFK", 
            WindowStart = DateTime.UtcNow.AddDays(10), 
            WindowEnd = DateTime.UtcNow.AddDays(11), 
            OfferAmount = 100, 
            Notes = "Need help" 
        };
        var tripRes = await _client.PostAsJsonAsync("/api/v1/trips", tripDto);
        tripRes.EnsureSuccessStatusCode();
        var trip = await tripRes.Content.ReadFromJsonAsync<TripDto>();
        trip.Should().NotBeNull();

        // 4. Companion Proposes Match
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", companionToken);
        var matchRes = await _client.PostAsJsonAsync("/api/v1/matches/propose", new ProposeMatchDto { TripId = trip!.Id });
        matchRes.EnsureSuccessStatusCode();
        var match = await matchRes.Content.ReadFromJsonAsync<MatchDto>();
        match.Should().NotBeNull();
        match!.Status.Should().Be("Proposed");

        // 5. Traveler Accepts Match
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", travelerToken);
        var acceptRes = await _client.PostAsync($"/api/v1/matches/{match.Id}/accept", null);
        acceptRes.EnsureSuccessStatusCode();

        // 6. Verify Match Status
        var matchesRes = await _client.GetFromJsonAsync<List<MatchDto>>("/api/v1/matches");
        var myMatch = matchesRes!.FirstOrDefault(m => m.Id == match.Id);
        myMatch!.Status.Should().Be("Accepted");
    }

    [Fact]
    public async Task PaymentsEndpoints_ShouldReturnDisabled_WhenFlagsOff()
    {
        var reg = new RegisterDto("payments@test.com", "Password123!", "Payments");
        var regRes = await _client.PostAsJsonAsync("/api/v1/auth/register", reg);
        regRes.EnsureSuccessStatusCode();
        var auth = await regRes.Content.ReadFromJsonAsync<AuthResponse>();
        auth.Should().NotBeNull();

        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", auth!.Token);
        var res = await _client.PostAsJsonAsync("/api/v1/payments/checkout", new { bundleSize = 3 });
        res.StatusCode.Should().Be(System.Net.HttpStatusCode.NotImplemented);
    }

    [Fact]
    public async Task PublicTrips_ShouldReturnSafeFields()
    {
        var travelerReg = new RegisterDto("public@test.com", "Password123!", "Public Traveler");
        var regRes = await _client.PostAsJsonAsync("/api/v1/auth/register", travelerReg);
        regRes.EnsureSuccessStatusCode();
        var travelerAuth = await regRes.Content.ReadFromJsonAsync<AuthResponse>();

        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", travelerAuth!.Token);
        var tripRes = await _client.PostAsJsonAsync("/api/v1/trips", new CreateTripDto
        {
            FromAirport = "SFO",
            ToAirport = "JFK",
            WindowStart = DateTime.UtcNow.AddDays(5),
            WindowEnd = DateTime.UtcNow.AddDays(6),
            OfferAmount = 50,
            Notes = "My phone is 555-123-4567"
        });
        tripRes.EnsureSuccessStatusCode();

        _client.DefaultRequestHeaders.Authorization = null;
        var publicTrips = await _client.GetFromJsonAsync<PaginatedResult<PublicTripDto>>("/api/v1/trips/public");
        publicTrips.Should().NotBeNull();
        publicTrips!.Items.Should().NotBeEmpty();
    }

    [Fact]
    public async Task BlockedMessages_ShouldNotPersist()
    {
        var travelerReg = new RegisterDto("traveler2@test.com", "Password123!", "Traveler Two");
        var regRes = await _client.PostAsJsonAsync("/api/v1/auth/register", travelerReg);
        regRes.EnsureSuccessStatusCode();
        var travelerAuth = await regRes.Content.ReadFromJsonAsync<AuthResponse>();
        travelerAuth.Should().NotBeNull();
        string travelerToken = travelerAuth!.Token;

        var companionReg = new RegisterDto("companion2@test.com", "Password123!", "Companion Two");
        var regRes2 = await _client.PostAsJsonAsync("/api/v1/auth/register", companionReg);
        regRes2.EnsureSuccessStatusCode();
        var companionAuth = await regRes2.Content.ReadFromJsonAsync<AuthResponse>();
        string companionToken = companionAuth!.Token;

        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", travelerToken);
        var profileRes = await _client.PostAsJsonAsync("/api/v1/profiles", new
        {
            displayName = "Traveler Two",
            bio = "Bio",
            languages = new[] { "English" },
            ageRange = "26-35",
            contactPhone = "",
            profileImageUrl = "",
            isAvailableAsCompanion = false
        });
        profileRes.EnsureSuccessStatusCode();

        var tripRes = await _client.PostAsJsonAsync("/api/v1/trips", new CreateTripDto
        {
            FromAirport = "SFO",
            ToAirport = "JFK",
            WindowStart = DateTime.UtcNow.AddDays(10),
            WindowEnd = DateTime.UtcNow.AddDays(11),
            OfferAmount = 100,
            Notes = "Need help"
        });
        tripRes.EnsureSuccessStatusCode();
        var trip = await tripRes.Content.ReadFromJsonAsync<TripDto>();

        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", companionToken);
        var matchRes = await _client.PostAsJsonAsync("/api/v1/matches/propose", new ProposeMatchDto { TripId = trip!.Id });
        matchRes.EnsureSuccessStatusCode();
        var match = await matchRes.Content.ReadFromJsonAsync<MatchDto>();

        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", travelerToken);
        var acceptRes = await _client.PostAsync($"/api/v1/matches/{match!.Id}/accept", null);
        acceptRes.EnsureSuccessStatusCode();

        var chats = await _client.GetFromJsonAsync<List<ChatDto>>("/api/v1/chats");
        var chatId = chats!.First().Id;

        var badRes = await _client.PostAsJsonAsync($"/api/v1/chats/{chatId}/messages", new { body = "http://example.com" });
        badRes.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);

        var messages = await _client.GetFromJsonAsync<List<MessageDto>>($"/api/v1/chats/{chatId}/messages");
        messages.Should().BeEmpty();
    }

    [Fact]
    public async Task AdminBan_ShouldBlockAccess()
    {
        var userReg = new RegisterDto("banme@test.com", "Password123!", "Ban Me");
        var regRes = await _client.PostAsJsonAsync("/api/v1/auth/register", userReg);
        regRes.EnsureSuccessStatusCode();
        var userAuth = await regRes.Content.ReadFromJsonAsync<AuthResponse>();

        var adminLogin = new LoginDto("admin@demo.com", "Demo123!");
        var adminRes = await _client.PostAsJsonAsync("/api/v1/auth/login", adminLogin);
        adminRes.EnsureSuccessStatusCode();
        var adminAuth = await adminRes.Content.ReadFromJsonAsync<AuthResponse>();

        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminAuth!.Token);
        var banRes = await _client.PostAsync($"/api/v1/admin/users/{userAuth!.Id}/ban", null);
        banRes.EnsureSuccessStatusCode();

        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", userAuth.Token);
        var tripsRes = await _client.GetAsync("/api/v1/trips");
        tripsRes.StatusCode.Should().Be(System.Net.HttpStatusCode.Forbidden);
    }
}
