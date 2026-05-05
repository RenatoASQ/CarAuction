using CarAuction.Domain.Enums;

namespace CarAuction.Application.Auctions.SearchAuctions;

public record SearchAuctionsRequest
{
    public VehicleType? Type { get; init; }
    public string? Manufacturer { get; init; }
    public string? Model { get; init; }
    public int? Year { get; init; }
    public AuctionStatus? Status { get; set; }
}