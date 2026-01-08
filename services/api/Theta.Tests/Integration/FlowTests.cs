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
}
