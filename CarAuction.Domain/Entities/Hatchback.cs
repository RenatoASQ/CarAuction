using CarAuction.Domain.Enums;

namespace CarAuction.Domain.Entities;

public sealed record Hatchback : Vehicle
{
    public int NumberOfDoors { get; set; }

    public override VehicleType Type => VehicleType.Hatchback;
}
