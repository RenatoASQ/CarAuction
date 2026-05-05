using CarAuction.Application.Common.Interfaces;
using CarAuction.Domain.Entities;
using CarAuction.Domain.Enums;

namespace CarAuction.Infrastructure.Repositories;

public class AuctionRepository : IAuctionRepository
{
    private readonly List<Auction> _auctions = [];

    public void Add(Auction auction)
    {
        _auctions.Add(auction);
    }

    public bool HasActiveAuction(Guid vehicleId)
    {
        return _auctions.Any(auction =>
            auction.VehicleId == vehicleId &&
            auction.Status == AuctionStatus.Active);
    }

    public IEnumerable<Auction> GetAll()
    {
        return _auctions.ToList();
    }

    public Auction? GetById(Guid auctionId)
    {
        return _auctions.FirstOrDefault(auction => auction.Id == auctionId);
    }

    public IEnumerable<Auction> GetActiveAuctions()
    {
        return _auctions
            .Where(auction => auction.Status == AuctionStatus.Active)
            .ToList();
    }
}