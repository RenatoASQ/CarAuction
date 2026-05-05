using CarAuction.Domain.Enums;

namespace CarAuction.Domain.Entities;

public abstract record Vehicle
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string LicensePlate { get; init; } = string.Empty;
    public abstract VehicleType Type { get; }
    public string Manufacturer { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public decimal StartingBid { get; set; }
}