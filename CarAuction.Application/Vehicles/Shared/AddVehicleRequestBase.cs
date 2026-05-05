using CarAuction.Application.Common.Interfaces;
using FluentValidation;

namespace CarAuction.Application.Vehicles.Shared;

public abstract record AddVehicleRequestBase
{
    public string LicensePlate { get; init; } = string.Empty;
    public string Manufacturer { get; init; } = string.Empty;
    public string Model { get; init; } = string.Empty;
    public int Year { get; init; }
    public decimal StartingBid { get; init; }
}

public abstract class AddVehicleRequestBaseValidator<T> : AbstractValidator<T>
    where T : AddVehicleRequestBase
{
    protected AddVehicleRequestBaseValidator(IVehicleRepository vehicleRepository)
    {
        RuleFor(request => request.LicensePlate)
            .NotEmpty()
            .WithMessage("License plate is required.")
            .Must(value => !string.IsNullOrWhiteSpace(value))
            .WithMessage("License plate cannot be empty or whitespace.")
            .Must(licensePlate => !vehicleRepository.ExistsByLicensePlate(licensePlate.Trim().ToUpper()))
            .WithMessage(request => $"A vehicle with license plate '{request.LicensePlate.Trim().ToUpper()}' already exists.");

        RuleFor(x => x.Manufacturer)
            .NotEmpty()
            .WithMessage("Manufacturer is required.")
            .Must(value => !string.IsNullOrWhiteSpace(value))
            .WithMessage("Manufacturer cannot be empty or whitespace.");

        RuleFor(x => x.Model)
            .NotEmpty()
            .WithMessage("Model is required.")
            .Must(value => !string.IsNullOrWhiteSpace(value))
            .WithMessage("Model cannot be empty or whitespace.");

        RuleFor(request => request.Year)
            .GreaterThanOrEqualTo(1886)
            .WithMessage("Year must be greater than or equal to 1886.")
            .LessThanOrEqualTo(DateTime.UtcNow.Year + 1)
            .WithMessage("Year cannot be greater than next year.");

        RuleFor(x => x.StartingBid)
            .GreaterThan(0)
            .WithMessage("Starting bid must be greater than zero.");
    }
}