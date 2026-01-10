using Microsoft.EntityFrameworkCore;
using Theta.Application.Common.Interfaces;
using Theta.Application.DTOs.Trips;
using Theta.Domain.Entities;
using Theta.Domain.Enums;
using Theta.Infrastructure.Persistence;

namespace Theta.Infrastructure.Services;

public class TripService : ITripService
{
    private readonly ApplicationDbContext _context;

    public TripService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TripDto>> GetTripsAsync(string? userId = null)
    {
        var query = _context.TravelRequests.AsQueryable();

        if (!string.IsNullOrEmpty(userId))
        {
            query = query.Where(t => t.UserId == userId);
        }
        else
        {
            query = query.Where(t => t.Status == TravelStatus.Open);
        }

        var trips = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        return trips.Select(MapToDto).ToList();
    }

    public async Task<PaginatedResult<PublicTripDto>> GetPublicTripsAsync(string? from, string? to, DateTime? start, DateTime? end, int page, int pageSize, string? sort)
    {
        var query = _context.TravelRequests
            .AsNoTracking()
            .Include(t => t.User)
            .Where(t => t.Status == TravelStatus.Open);

        if (!string.IsNullOrWhiteSpace(from))
        {
            query = query.Where(t => t.OriginAirport == from);
        }

        if (!string.IsNullOrWhiteSpace(to))
        {
            query = query.Where(t => t.DestinationAirport == to);
        }

        if (start.HasValue)
        {
            var normalized = NormalizeDate(start.Value);
            query = query.Where(t => t.TravelDate >= normalized);
        }

        if (end.HasValue)
        {
            var normalized = NormalizeDate(end.Value);
            query = query.Where(t => t.TravelDate <= normalized);
        }

        var total = await query.CountAsync();

        var normalizedSort = string.IsNullOrWhiteSpace(sort) ? "recent" : sort.ToLowerInvariant();

        if (normalizedSort == "match" && (!string.IsNullOrWhiteSpace(from) || !string.IsNullOrWhiteSpace(to)))
        {
            query = query
                .OrderByDescending(t => (string.IsNullOrWhiteSpace(from) || t.OriginAirport == from) &&
                                        (string.IsNullOrWhiteSpace(to) || t.DestinationAirport == to))
                .ThenByDescending(t => t.CreatedAt);
        }
        else
        {
            query = query.OrderByDescending(t => t.CreatedAt);
        }

        var trips = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var items = trips.Select(t => new PublicTripDto
        {
            TripId = t.Id,
            FromAirport = t.OriginAirport,
            ToAirport = t.DestinationAirport,
            WindowStart = t.TravelDate,
            WindowEnd = t.TravelDate,
            NeedsTags = BuildNeedsTags(t),
            PostedAt = t.CreatedAt,
            TravelerPublicBadge = t.User.IsVerified ? "Verified traveler" : "Standard traveler",
            TrustScoreRange = BuildTrustRange(t.User.TrustScore),
            MatchCount = 0
        }).ToList();

        return new PaginatedResult<PublicTripDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            Total = total
        };
    }

    public async Task<TripDto> GetTripAsync(int id)
    {
        var trip = await _context.TravelRequests.FindAsync(id);
        if (trip == null) throw new Exception("Trip not found");
        return MapToDto(trip);
    }

    public async Task<TripDto> CreateTripAsync(string userId, CreateTripDto request)
    {
        var trip = new TravelRequest
        {
            UserId = userId,
            OriginAirport = request.FromAirport, // Map From -> Origin
            DestinationAirport = request.ToAirport, // Map To -> Destination
            TravelDate = NormalizeDate(request.WindowStart), // Simplified mapping
            OfferAmount = request.OfferAmount,
            Notes = request.Notes,
            Status = TravelStatus.Open,
            CreatedAt = DateTime.UtcNow,
            AssistanceNeeded = AssistanceType.None // Default
        };

        _context.TravelRequests.Add(trip);
        await _context.SaveChangesAsync();
        return MapToDto(trip);
    }

    public async Task UpdateTripStatusAsync(int id, string userId, string status)
    {
        var trip = await _context.TravelRequests.FindAsync(id);
        if (trip == null || trip.UserId != userId) throw new Exception("Trip not found or access denied");

        if (Enum.TryParse<TravelStatus>(status, true, out var statusEnum))
        {
            trip.Status = statusEnum;
            await _context.SaveChangesAsync();
        }
        else
        {
            throw new Exception("Invalid status");
        }
    }

    private static TripDto MapToDto(TravelRequest t) => new TripDto
    {
        Id = t.Id,
        UserId = t.UserId,
        FromAirport = t.OriginAirport,
        ToAirport = t.DestinationAirport,
        WindowStart = t.TravelDate,
        WindowEnd = t.TravelDate, // Simplified
        OfferAmount = t.OfferAmount,
        Status = t.Status.ToString(),
        Notes = t.Notes ?? string.Empty
    };

    public async Task<ExploreStatsDto> GetExploreStatsAsync()
    {
        var today = DateTime.UtcNow.Date;
        var weekStart = today.AddDays(-7);

        var totalTrips = await _context.TravelRequests.CountAsync(t => t.Status == TravelStatus.Open);
        var newTripsToday = await _context.TravelRequests.CountAsync(t => t.Status == TravelStatus.Open && t.CreatedAt >= today);
        var companionsOnline = await _context.UserProfiles.CountAsync(p => p.IsAvailableAsCompanion);
        var matchesThisWeek = await _context.Matches.CountAsync(m => m.CreatedAt >= weekStart);

        var popularRoutes = await _context.TravelRequests
            .AsNoTracking()
            .Where(t => t.Status == TravelStatus.Open)
            .GroupBy(t => new { t.OriginAirport, t.DestinationAirport })
            .OrderByDescending(g => g.Count())
            .Take(6)
            .Select(g => new PopularRouteDto
            {
                FromAirport = g.Key.OriginAirport,
                ToAirport = g.Key.DestinationAirport,
                Count = g.Count()
            })
            .ToListAsync();

        return new ExploreStatsDto
        {
            TotalTrips = totalTrips,
            NewTripsToday = newTripsToday,
            CompanionsOnline = companionsOnline,
            MatchesThisWeek = matchesThisWeek,
            PopularRoutes = popularRoutes
        };
    }

    private static List<string> BuildNeedsTags(TravelRequest trip)
    {
        var tags = new List<string>();
        if (trip.AssistanceNeeded != AssistanceType.None)
        {
            tags.Add(trip.AssistanceNeeded switch
            {
                AssistanceType.GeneralSupport => "General support",
                AssistanceType.Luggage => "Luggage help",
                AssistanceType.Navigation => "Navigation",
                AssistanceType.Language => "Language help",
                AssistanceType.Medical => "Medical travel",
                AssistanceType.Wheelchair => "Wheelchair assistance",
                AssistanceType.CheckIn => "Check-in support",
                AssistanceType.Emergency => "Emergency",
                _ => "Assistance"
            });
        }

        var notes = trip.Notes?.ToLowerInvariant() ?? string.Empty;
        if (notes.Contains("first time") || notes.Contains("first-time"))
        {
            tags.Add("First-time flyer");
        }
        if (notes.Contains("telugu"))
        {
            tags.Add("Language: Telugu");
        }
        if (notes.Contains("medical"))
        {
            tags.Add("Medical travel");
        }

        if (tags.Count == 0)
        {
            tags.Add("General support");
        }

        return tags.Distinct().ToList();
    }

    private static string BuildTrustRange(decimal trustScore)
    {
        if (trustScore >= 85) return "85-100";
        if (trustScore >= 70) return "70-84";
        if (trustScore >= 55) return "55-69";
        return "40-54";
    }

    private static DateTime NormalizeDate(DateTime value)
    {
        if (value.Kind == DateTimeKind.Unspecified)
        {
            return DateTime.SpecifyKind(value, DateTimeKind.Utc);
        }

        return value.ToUniversalTime();
    }
}
