using CarAuction.Application.Auctions.SearchAuctions;
using CarAuction.Application.Common.Interfaces;
using CarAuction.Application.Vehicles.Shared;
using CarAuction.Domain.Entities;
using CarAuction.Domain.Enums;
using CarAuction.Domain.Exceptions;

namespace CarAuction.Application.Auctions.Services;

public class AuctionService : IAuctionService
{
    private readonly IAuctionRepository _auctionRepository;
    private readonly IVehicleRepository _vehicleRepository;

    public AuctionService(IAuctionRepository auctionRepository, IVehicleRepository vehicleRepository)
    {
        _auctionRepository = auctionRepository;
        _vehicleRepository = vehicleRepository;
    }

    public Guid StartAuction(Guid vehicleId)
    {
        var vehicle = _vehicleRepository.GetById(vehicleId);

        if (vehicle is null)
            throw new DomainException("Vehicle does not exist.");

        if (_auctionRepository.HasActiveAuction(vehicleId))
            throw new DomainException("Vehicle already has an active auction.");

        var auction = new Auction
        {
            VehicleId = vehicle.Id,
            StartingBid = vehicle.StartingBid
        };

        _auctionRepository.Add(auction);

        return auction.Id;
    }

    public Guid CloseAuction(Guid auctionId)
    {
        var auction = _auctionRepository.GetById(auctionId);

        if (auction is null)
            throw new DomainException("Auction does not exist.");

        if (auction.Status != AuctionStatus.Active)
            throw new DomainException("Auction is not active.");

        auction.Status = AuctionStatus.Closed;
        auction.ClosedAt = DateTime.UtcNow;

        return auction.Id;
    }

    public Guid PlaceBid(Guid auctionId, string username, decimal amount)
    {
        var auction = _auctionRepository.GetById(auctionId);

        if (auction is null)
            throw new DomainException("Auction does not exist.");

        if (auction.Status != AuctionStatus.Active)
            throw new DomainException("Auction is not active.");

        if (string.IsNullOrWhiteSpace(username))
            throw new DomainException("Username is required.");

        if (amount <= auction.HighestBid)
            throw new DomainException("Bid amount must be greater than current highest bid.");

        var bid = new Bid
        {
            AuctionId = auctionId,
            Username = username,
            Amount = amount
        };

        auction.Bids.Add(bid);

        return bid.Id;
    }

    public IEnumerable<Auction> SearchAuctions(SearchAuctionsRequest request)
    {
        var auctions = _auctionRepository.GetAll();

        if (request.Status.HasValue)
        {
            auctions = auctions
                .Where(auction => auction.Status == request.Status.Value);
        }

        var vehicles = _vehicleRepository.Search(new SearchVehiclesRequest
        {
            Type = request.Type,
            Manufacturer = request.Manufacturer,
            Model = request.Model,
            Year = request.Year
        });

        var vehicleIds = vehicles
            .Select(vehicle => vehicle.Id)
            .ToList();

        return auctions
            .Where(auction => vehicleIds.Contains(auction.VehicleId))
            .ToList();
    }

    public IEnumerable<Auction> GetAllAuctions()
    {
        return _auctionRepository.GetAll();
    }

    public IEnumerable<Auction> GetActiveAuctions()
    {
        return _auctionRepository.GetActiveAuctions();
    }
}