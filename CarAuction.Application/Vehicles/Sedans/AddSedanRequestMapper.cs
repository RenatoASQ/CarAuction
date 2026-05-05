using CarAuction.Domain.Entities;

namespace CarAuction.Application.Vehicles.Sedans;

public static class AddSedanRequestMapper
{
    public static Sedan ToSedan(this AddSedanRequest request)
    {
        return new Sedan
        {
            LicensePlate = request.LicensePlate.Trim().ToUpper(),
            Manufacturer = request.Manufacturer.Trim(),
            Model = request.Model.Trim(),
            Year = request.Year,
            StartingBid = request.StartingBid,
            NumberOfDoors = request.NumberOfDoors
        };
    }
}