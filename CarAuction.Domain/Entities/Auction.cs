using CarAuction.Domain.Enums;

namespace CarAuction.Domain.Entities;

public record Auction
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid VehicleId { get; init; }
    public AuctionStatus Status { get; set; } = AuctionStatus.Active;
    public DateTime StartedAt { get; init; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; set; }
    public decimal StartingBid { get; init; }
    public decimal HighestBid => Bids.Count == 0 ? StartingBid : Bids.Max(b => b.Amount);
    public List<Bid> Bids { get; init; } = [];
}