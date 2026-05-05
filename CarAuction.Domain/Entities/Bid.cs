namespace CarAuction.Domain.Entities;

public record Bid
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid AuctionId { get; init; }
    public string Username { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}