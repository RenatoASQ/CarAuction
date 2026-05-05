using CarAuction.Application.Common.Interfaces;
using CarAuction.Domain.Enums;
using FluentValidation;

namespace CarAuction.Application.Auctions.CloseAuction;

public record CloseAuctionRequest
{
    public Guid AuctionId { get; init; }
}

public class CloseAuctionRequestValidator : AbstractValidator<CloseAuctionRequest>
{
    private readonly IAuctionRepository _auctionRepository;

    public CloseAuctionRequestValidator(IAuctionRepository auctionRepository)
    {
        _auctionRepository = auctionRepository;

        RuleFor(request => request.AuctionId)
            .NotEmpty()
            .WithMessage("Auction id is required.");

        RuleFor(request => request.AuctionId)
            .Must(AuctionExistsAndIsActive)
            .WithMessage("Auction does not exist or is not active.");
    }

    private bool AuctionExistsAndIsActive(Guid auctionId)
    {
        var auction = _auctionRepository.GetById(auctionId);

        return auction is not null && auction.Status == AuctionStatus.Active;
    }
}