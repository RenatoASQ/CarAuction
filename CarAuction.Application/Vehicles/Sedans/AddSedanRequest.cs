using CarAuction.Application.Common.Interfaces;
using CarAuction.Application.Vehicles.Shared;
using FluentValidation;

namespace CarAuction.Application.Vehicles.Sedans;

public record AddSedanRequest : AddVehicleRequestBase
{
    public int NumberOfDoors { get; init; }
}

public class AddSedanRequestValidator : AddVehicleRequestBaseValidator<AddSedanRequest>
{
    public AddSedanRequestValidator(IVehicleRepository vehicleRepository) : base(vehicleRepository)
    {
        RuleFor(x => x.NumberOfDoors)
            .GreaterThan(0)
            .WithMessage("Number of doors must be greater than zero.");
    }
}