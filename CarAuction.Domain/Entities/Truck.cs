using CarAuction.Domain.Enums;

namespace CarAuction.Domain.Entities;

public sealed record Truck : Vehicle
{
    public decimal LoadCapacity { get; set; }

    public override VehicleType Type => VehicleType.Truck;
}
