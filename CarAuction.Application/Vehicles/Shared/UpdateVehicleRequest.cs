using FluentValidation;

namespace CarAuction.Application.Vehicles.Shared;

public record UpdateVehicleRequest
{
    public string? Manufacturer { get; init; }

    public string? Model { get; init; }

    public int? Year { get; init; }

    public decimal? StartingBid { get; init; }
}

public class UpdateVehicleRequestValidator : AbstractValidator<UpdateVehicleRequest>
{
    public UpdateVehicleRequestValidator()
    {
        RuleFor(request => request.Manufacturer)
            .Must(value => !string.IsNullOrWhiteSpace(value))
            .When(request => request.Manufacturer is not null)
            .WithMessage("Manufacturer cannot be empty or whitespace.");

        RuleFor(request => request.Model)
            .Must(value => !string.IsNullOrWhiteSpace(value))
            .When(request => request.Model is not null)
            .WithMessage("Model cannot be empty or whitespace.");

        RuleFor(request => request.Year)
            .GreaterThanOrEqualTo(1886)
            .When(request => request.Year.HasValue)
            .WithMessage("Year must be greater than or equal to 1886.");

        RuleFor(request => request.Year)
            .LessThanOrEqualTo(DateTime.UtcNow.Year + 1)
            .When(request => request.Year.HasValue)
            .WithMessage("Year cannot be greater than next year.");

        RuleFor(request => request.StartingBid)
            .GreaterThan(0)
            .When(request => request.StartingBid.HasValue)
            .WithMessage("Starting bid must be greater than zero.");
    }
}