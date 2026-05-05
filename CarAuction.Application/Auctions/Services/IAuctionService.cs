using CarAuction.Application.Auctions.SearchAuctions;
using CarAuction.Domain.Entities;

namespace CarAuction.Application.Auctions.Services;

public interface IAuctionService
{
    Guid StartAuction(Guid vehicleId);

    Guid CloseAuction(Guid auctionId);

    Guid PlaceBid(Guid auctionId, string username, decimal amount);

    IEnumerable<Auction> SearchAuctions(SearchAuctionsRequest request);

    IEnumerable<Auction> GetAllAuctions();

    IEnumerable<Auction> GetActiveAuctions();
}