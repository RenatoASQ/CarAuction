using CarAuction.Domain.Entities;

namespace CarAuction.Application.Vehicles.Hatchbacks;

public static class AddHatchbackRequestMapper
{
    public static Hatchback ToHatchback(this AddHatchbackRequest request)
    {
        return new Hatchback
        {
            LicensePlate = request.LicensePlate.Trim().ToUpperInvariant(),
            Manufacturer = request.Manufacturer.Trim(),
            Model = request.Model.Trim(),
            Year = request.Year,
            StartingBid = request.StartingBid,
            NumberOfDoors = request.NumberOfDoors
        };
    }
}
