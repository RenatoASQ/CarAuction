using CarAuction.Application.Common.Interfaces;
using CarAuction.Application.Vehicles.Shared;
using FluentValidation;

namespace CarAuction.Application.Vehicles.Trucks;

public record AddTruckRequest : AddVehicleRequestBase
{
    public decimal LoadCapacity { get; init; }
}

public class AddTruckRequestValidator : AddVehicleRequestBaseValidator<AddTruckRequest>
{
    public AddTruckRequestValidator(IVehicleRepository vehicleRepository) : base(vehicleRepository)
    {
        RuleFor(x => x.LoadCapacity)
            .GreaterThan(0)
            .WithMessage("Load capacity must be greater than zero.");
    }
}