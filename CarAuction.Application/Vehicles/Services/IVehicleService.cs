using CarAuction.Application.Vehicles.Shared;
using CarAuction.Domain.Entities;

namespace CarAuction.Application.Vehicles.Services;

public interface IVehicleService
{
    IEnumerable<Guid> AddVehicles(IEnumerable<Vehicle> vehicles);

    IEnumerable<Vehicle> GetAllVehicles();

    Vehicle? GetVehicleById(Guid vehicleId);

    Guid UpdateVehicle(Guid vehicleId, UpdateVehicleRequest request);

    Guid RemoveVehicle(Guid vehicleId);

    IEnumerable<Vehicle> SearchVehicles(SearchVehiclesRequest request);
}