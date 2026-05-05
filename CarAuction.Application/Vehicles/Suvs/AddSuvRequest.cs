using CarAuction.Application.Common.Interfaces;
using CarAuction.Application.Vehicles.Shared;
using FluentValidation;

namespace CarAuction.Application.Vehicles.Suvs;

public record AddSuvRequest : AddVehicleRequestBase
{
    public int NumberOfSeats { get; init; }
}

public class AddSuvRequestValidator : AddVehicleRequestBaseValidator<AddSuvRequest>
{
    public AddSuvRequestValidator(IVehicleRepository vehicleRepository) : base(vehicleRepository)
    {
        RuleFor(x => x.NumberOfSeats)
            .GreaterThan(0)
            .WithMessage("Number of seats must be greater than zero.");
    }
}