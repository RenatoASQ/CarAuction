using CarAuction.Domain.Entities;

namespace CarAuction.Application.Common.Interfaces;

public interface IAuctionRepository
{
    void Add(Auction auction);

    bool HasActiveAuction(Guid vehicleId);

    IEnumerable<Auction> GetAll();

    Auction? GetById(Guid auctionId);

    IEnumerable<Auction> GetActiveAuctions();
}