using CarAuction.Application.Common.Interfaces;
using CarAuction.Application.Vehicles.Shared;
using CarAuction.Domain.Entities;

namespace CarAuction.Infrastructure.Repositories;

public class VehicleRepository : IVehicleRepository
{
    private readonly List<Vehicle> _vehicles = [];

    public void Add(Vehicle vehicle)
    {
        _vehicles.Add(vehicle);
    }

    public bool Exists(Guid vehicleId)
    {
        return _vehicles.Any(vehicle => vehicle.Id == vehicleId);
    }

    public bool ExistsByLicensePlate(string licensePlate)
    {
        var cleanLicensePlate = licensePlate.Trim();

        return _vehicles.Any(vehicle =>
            vehicle.LicensePlate.Equals(cleanLicensePlate, StringComparison.OrdinalIgnoreCase));
    }

    public Vehicle? GetById(Guid vehicleId)
    {
        return _vehicles.FirstOrDefault(vehicle => vehicle.Id == vehicleId);
    }

    public void Update(Vehicle vehicle)
    {
        var index = _vehicles.FindIndex(existingVehicle => existingVehicle.Id == vehicle.Id);

        _vehicles[index] = vehicle;
    }

    public void Remove(Guid vehicleId)
    {
        var vehicleToRemove = _vehicles.FirstOrDefault(vehicle => vehicle.Id == vehicleId);

        if (vehicleToRemove is null)
            return;

        _vehicles.Remove(vehicleToRemove);
    }

    public IEnumerable<Vehicle> GetAll()
    {
        return _vehicles.ToList();
    }

    public IEnumerable<Vehicle> Search(SearchVehiclesRequest request)
    {
        var query = _vehicles.AsEnumerable();

        if (request.Type.HasValue)
            query = query.Where(vehicle => vehicle.Type == request.Type.Value);

        if (!string.IsNullOrWhiteSpace(request.Manufacturer))
            query = query.Where(vehicle => vehicle.Manufacturer.Contains(request.Manufacturer.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(request.Model))
            query = query.Where(vehicle => vehicle.Model.Contains(request.Model.Trim(), StringComparison.OrdinalIgnoreCase));

        if (request.Year.HasValue)
            query = query.Where(vehicle => vehicle.Year == request.Year.Value);

        return query.ToList();
    }
}