using CarAuction.Application.Common.Interfaces;
using CarAuction.Application.Vehicles.Shared;
using CarAuction.Domain.Entities;
using CarAuction.Domain.Exceptions;

namespace CarAuction.Application.Vehicles.Services;

public sealed class VehicleService : IVehicleService
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IAuctionRepository _auctionRepository;

    public VehicleService(IVehicleRepository vehicleRepository, IAuctionRepository auctionRepository)
    {
        _vehicleRepository = vehicleRepository;
        _auctionRepository = auctionRepository;
    }

    public IEnumerable<Guid> AddVehicles(IEnumerable<Vehicle> vehicles)
    {
        var vehicleList = vehicles.ToList();

        if (vehicleList.Count == 0)
            throw new DomainException("At least one vehicle must be provided.");

        var duplicatedLicensePlates = vehicleList
            .GroupBy(vehicle => vehicle.LicensePlate.Trim(), StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToList();

        if (duplicatedLicensePlates.Count != 0)
            throw new DomainException($"Duplicated license plates: {string.Join(", ", duplicatedLicensePlates)}");

        foreach (var vehicle in vehicleList)
        {
            if (_vehicleRepository.ExistsByLicensePlate(vehicle.LicensePlate))
                throw new DomainException($"A vehicle with license plate '{vehicle.LicensePlate}' already exists.");
        }

        vehicleList.ForEach(_vehicleRepository.Add);

        return vehicleList.Select(vehicle => vehicle.Id);
    }

    public IEnumerable<Vehicle> GetAllVehicles()
    {
        return _vehicleRepository.GetAll();
    }

    public Vehicle? GetVehicleById(Guid vehicleId)
    {
        return _vehicleRepository.GetById(vehicleId);
    }

    public Guid UpdateVehicle(Guid vehicleId, UpdateVehicleRequest request)
    {
        var vehicle = _vehicleRepository.GetById(vehicleId);

        if (vehicle is null)
            throw new DomainException("Vehicle does not exist.");

        if (_auctionRepository.HasActiveAuction(vehicle.Id))
            throw new DomainException("Vehicle cannot be updated while it has an active auction.");

        request.ToUpdatedVehicle(vehicle);

        _vehicleRepository.Update(vehicle);

        return vehicle.Id;
    }

    public Guid RemoveVehicle(Guid vehicleId)
    {
        var vehicle = _vehicleRepository.GetById(vehicleId);

        if (vehicle is null)
            throw new DomainException("Vehicle does not exist.");

        if (_auctionRepository.HasActiveAuction(vehicleId))
            throw new DomainException("Vehicle cannot be removed while it has an active auction.");

        _vehicleRepository.Remove(vehicleId);

        return vehicleId;
    }

    public IEnumerable<Vehicle> SearchVehicles(SearchVehiclesRequest request)
    {
        var vehicles = _vehicleRepository.Search(request);

        if (request.HasActiveAuction is null)
            return vehicles;

        var hasActiveAuction = request.HasActiveAuction.Value;

        var activeAuctionVehicleIds = _auctionRepository
            .GetActiveAuctions()
            .Select(auction => auction.VehicleId)
            .ToList();

        return vehicles
            .Where(vehicle => activeAuctionVehicleIds.Contains(vehicle.Id) == hasActiveAuction)
            .ToList();
    }


}