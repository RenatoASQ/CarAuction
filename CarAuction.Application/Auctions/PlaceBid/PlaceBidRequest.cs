using FluentValidation;

namespace CarAuction.Application.Auctions.PlaceBid;

public record PlaceBidRequest
{
    public Guid AuctionId { get; init; }
    public string Username { get; init; } = string.Empty;

    public decimal Amount { get; init; }
}

public class PlaceBidRequestValidator : AbstractValidator<PlaceBidRequest>
{
    public PlaceBidRequestValidator()
    {
        RuleFor(request => request.AuctionId)
            .NotEmpty()
            .WithMessage("Auction id is required.");

        RuleFor(request => request.Username)
            .NotEmpty()
            .WithMessage("Username is required.");

        RuleFor(request => request.Amount)
            .GreaterThan(0)
            .WithMessage("Bid amount must be greater than zero.");
    }
}