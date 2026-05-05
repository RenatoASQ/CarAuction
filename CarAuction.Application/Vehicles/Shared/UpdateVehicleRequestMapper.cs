using CarAuction.Domain.Entities;

namespace CarAuction.Application.Vehicles.Shared;

public static class UpdateVehicleRequestMapper
{
    public static void ToUpdatedVehicle(this UpdateVehicleRequest request, Vehicle vehicle)
    {
        vehicle.Manufacturer = request.Manufacturer?.Trim() ?? vehicle.Manufacturer;
        vehicle.Model = request.Model?.Trim() ?? vehicle.Model;
        vehicle.Year = request.Year ?? vehicle.Year;
        vehicle.StartingBid = request.StartingBid ?? vehicle.StartingBid;
    }
}