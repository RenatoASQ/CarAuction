using CarAuction.Domain.Enums;

namespace CarAuction.Domain.Entities;

public sealed record Sedan : Vehicle
{
    public int NumberOfDoors { get; set; }

    public override VehicleType Type => VehicleType.Sedan;
}