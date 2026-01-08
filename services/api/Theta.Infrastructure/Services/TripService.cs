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
            TravelDate = request.WindowStart, // Simplified mapping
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
}
