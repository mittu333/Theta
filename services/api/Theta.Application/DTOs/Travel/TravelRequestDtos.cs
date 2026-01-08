using Theta.Domain.Enums;

namespace Theta.Application.DTOs.Travel;

public record CreateTravelRequestDto(
    string OriginAirport, 
    string DestinationAirport, 
    DateTime TravelDate, 
    AssistanceType AssistanceNeeded, 
    string Notes, 
    decimal OfferAmount);

public record TravelRequestDto(
    Guid Id,
    string UserId,
    string OriginAirport, 
    string DestinationAirport, 
    DateTime TravelDate, 
    AssistanceType AssistanceNeeded, 
    string Notes, 
    decimal OfferAmount,
    TravelStatus Status,
    DateTime CreatedAt);
