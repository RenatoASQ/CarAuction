using CarAuction.Domain.Entities;

namespace CarAuction.Application.Vehicles.Suvs;

public static class AddSuvRequestMapper
{
    public static Suv ToSuv(this AddSuvRequest request)
    {
        return new Suv
        {
            LicensePlate = request.LicensePlate.Trim().ToUpperInvariant(),
            Manufacturer = request.Manufacturer.Trim(),
            Model = request.Model.Trim(),
            Year = request.Year,
            StartingBid = request.StartingBid,
            NumberOfSeats = request.NumberOfSeats
        };
    }
}
