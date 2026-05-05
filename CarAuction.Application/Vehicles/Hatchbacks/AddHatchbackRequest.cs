using CarAuction.Application.Common.Interfaces;
using CarAuction.Application.Vehicles.Shared;
using FluentValidation;

namespace CarAuction.Application.Vehicles.Hatchbacks;

public record AddHatchbackRequest : AddVehicleRequestBase
{
    public int NumberOfDoors { get; init; }
}

public class AddHatchbackRequestValidator : AddVehicleRequestBaseValidator<AddHatchbackRequest>
{
    public AddHatchbackRequestValidator(IVehicleRepository vehicleRepository) : base(vehicleRepository)
    {
        RuleFor(x => x.NumberOfDoors)
            .GreaterThan(0)
            .WithMessage("Number of doors must be greater than zero.");
    }
}
