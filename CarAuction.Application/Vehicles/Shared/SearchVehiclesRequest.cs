using CarAuction.Domain.Enums;
using FluentValidation;

namespace CarAuction.Application.Vehicles.Shared;

public record SearchVehiclesRequest
{
    public VehicleType? Type { get; init; }
    public string? Manufacturer { get; init; }
    public string? Model { get; init; }
    public int? Year { get; init; }
    public bool? HasActiveAuction { get; init; }
}

public class SearchVehiclesRequestValidator : AbstractValidator<SearchVehiclesRequest>
{
    public SearchVehiclesRequestValidator()
    {
        RuleFor(request => request.Year)
            .GreaterThan(1886)
            .When(request => request.Year.HasValue)
            .WithMessage("Year must be greater than zero.");
    }
}