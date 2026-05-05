using CarAuction.Application.Common.Interfaces;
using FluentValidation;

namespace CarAuction.Application.Auctions.StartAuction;

public record StartAuctionRequest
{
    public Guid VehicleId { get; init; }
}

public class StartAuctionRequestValidator : AbstractValidator<StartAuctionRequest>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IAuctionRepository _auctionRepository;

    public StartAuctionRequestValidator(
        IVehicleRepository vehicleRepository,
        IAuctionRepository auctionRepository)
    {
        _vehicleRepository = vehicleRepository;
        _auctionRepository = auctionRepository;

        RuleFor(request => request.VehicleId)
            .NotEmpty()
            .WithMessage("Vehicle id is required.");

        RuleFor(request => request.VehicleId)
            .Must(VehicleExists)
            .WithMessage("Vehicle does not exist.");

        RuleFor(request => request.VehicleId)
            .Must(VehicleDoesNotHaveActiveAuction)
            .WithMessage("Vehicle already has an active auction.");
    }

    private bool VehicleExists(Guid vehicleId)
    {
        return _vehicleRepository.Exists(vehicleId);
    }

    private bool VehicleDoesNotHaveActiveAuction(Guid vehicleId)
    {
        return !_auctionRepository.HasActiveAuction(vehicleId);
    }
}