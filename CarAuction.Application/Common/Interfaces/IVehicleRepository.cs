using CarAuction.Application.Vehicles.Shared;
using CarAuction.Domain.Entities;

namespace CarAuction.Application.Common.Interfaces;

public interface IVehicleRepository
{
    void Add(Vehicle vehicle);

    bool Exists(Guid vehicleId);

    bool ExistsByLicensePlate(string licensePlate);

    Vehicle? GetById(Guid vehicleId);

    void Update(Vehicle vehicle);

    void Remove(Guid vehicleId);

    IEnumerable<Vehicle> GetAll();

    IEnumerable<Vehicle> Search(SearchVehiclesRequest request);
}
