using CarAuction.Domain.Entities;

namespace CarAuction.Application.Vehicles.Trucks;

public static class AddTruckRequestMapper
{
    public static Truck ToTruck(this AddTruckRequest request)
    {
        return new Truck
        {
            LicensePlate = request.LicensePlate.Trim().ToUpperInvariant(),
            Manufacturer = request.Manufacturer.Trim(),
            Model = request.Model.Trim(),
            Year = request.Year,
            StartingBid = request.StartingBid,
            LoadCapacity = request.LoadCapacity
        };
    }
}