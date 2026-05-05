using CarAuction.Domain.Enums;

namespace CarAuction.Domain.Entities;

public sealed record Suv : Vehicle
{
    public int NumberOfSeats { get; set; }

    public override VehicleType Type => VehicleType.Suv;
}
