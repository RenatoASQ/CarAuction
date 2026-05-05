using CarAuction.Application.Vehicles.Hatchbacks;
using CarAuction.Application.Vehicles.Sedans;
using CarAuction.Application.Vehicles.Services;
using CarAuction.Application.Vehicles.Shared;
using CarAuction.Application.Vehicles.Suvs;
using CarAuction.Application.Vehicles.Trucks;
using CarAuction.Domain.Entities;
using CarAuction.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CarAuction.Api.Controllers;

[ApiController]
[Route("api/vehicles")]
public class VehiclesController : ControllerBase
{
    [HttpPost("sedans")]
    public async Task<ActionResult<IEnumerable<Guid>>> AddSedans(
        IEnumerable<AddSedanRequest> requests,
        [FromServices] IVehicleService vehicleService,
        [FromServices] IValidator<AddSedanRequest> validator)
    {
        var requestList = requests.ToList();

        var validationErrors = await ValidateRequests(requestList, validator);

        if (validationErrors.Count != 0)
            return BadRequest(validationErrors);

        var sedans = requestList
            .Select(request => request.ToSedan())
            .ToList();

        var vehicleIds = vehicleService.AddVehicles(sedans);

        return Ok(vehicleIds);
    }

    [HttpPost("update/{vehicleId}")]
    public async Task<ActionResult<Guid>> UpdateVehicle(
        Guid vehicleId,
        UpdateVehicleRequest request,
        [FromServices] IVehicleService vehicleService,
        [FromServices] IValidator<UpdateVehicleRequest> validator)
    {
        var validationResult = await validator.ValidateAsync(request);

        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        try
        {
            var updatedVehicleId = vehicleService.UpdateVehicle(vehicleId, request);
            return Ok(updatedVehicleId);
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("remove/{vehicleId}")]
    public ActionResult<Guid> RemoveVehicle(
    Guid vehicleId,
    [FromServices] IVehicleService vehicleService)
    {
        try
        {
            var removedVehicleId = vehicleService.RemoveVehicle(vehicleId);

            return Ok(removedVehicleId);
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("hatchbacks")]
    public async Task<ActionResult<IEnumerable<Guid>>> AddHatchbacks(
        IEnumerable<AddHatchbackRequest> requests,
        [FromServices] IVehicleService vehicleService,
        [FromServices] IValidator<AddHatchbackRequest> validator)
    {
        var requestList = requests.ToList();

        var validationErrors = await ValidateRequests(requestList, validator);

        if (validationErrors.Count != 0)
            return BadRequest(validationErrors);

        var addHatchbacks = requestList
            .Select(request => request.ToHatchback())
            .ToList();

        var vehicleIds = vehicleService.AddVehicles(addHatchbacks);

        return Ok(vehicleIds);
    }

    [HttpPost("trucks")]
    public async Task<ActionResult<IEnumerable<Guid>>> AddTrucks(
        IEnumerable<AddTruckRequest> requests,
        [FromServices] IVehicleService vehicleService,
        [FromServices] IValidator<AddTruckRequest> validator)
    {
        var requestList = requests.ToList();

        var validationErrors = await ValidateRequests(requestList, validator);

        if (validationErrors.Count != 0)
            return BadRequest(validationErrors);

        var trucks = requestList
            .Select(request => request.ToTruck())
            .ToList();

        var vehicleIds = vehicleService.AddVehicles(trucks);

        return Ok(vehicleIds);
    }

    [HttpPost("suvs")]
    public async Task<ActionResult<IEnumerable<Guid>>> AddSuvs(
        IEnumerable<AddSuvRequest> requests,
        [FromServices] IVehicleService vehicleService,
        [FromServices] IValidator<AddSuvRequest> validator)
    {
        var requestList = requests.ToList();

        var validationErrors = await ValidateRequests(requestList, validator);

        if (validationErrors.Count != 0)
            return BadRequest(validationErrors);

        var suvs = requestList
            .Select(request => request.ToSuv())
            .ToList();

        var vehicleIds = vehicleService.AddVehicles(suvs);
        

        return Ok(vehicleIds);
    }

    [HttpGet]
    public ActionResult<IEnumerable<Vehicle>> GetAllVehicles(
        [FromServices] IVehicleService vehicleService)
    {
        var vehicles = vehicleService.GetAllVehicles();

        return Ok(vehicles);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<Vehicle>>> SearchVehicles(
        [FromQuery] SearchVehiclesRequest request,
        [FromServices] IVehicleService vehicleService,
        [FromServices] IValidator<SearchVehiclesRequest> validator)
    {
        var validationResult = await validator.ValidateAsync(request);

        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var vehicles = vehicleService.SearchVehicles(request);

        return Ok(vehicles);
    }

    private static async Task<List<string>> ValidateRequests<TRequest>(
        List<TRequest> requests,
        IValidator<TRequest> validator)
        where TRequest : AddVehicleRequestBase
    {
        var errors = new List<string>();

        if (requests.Count == 0)
        {
            errors.Add("At least one vehicle must be provided.");
            return errors;
        }

        var duplicatedLicensePlates = requests
            .GroupBy(request => request.LicensePlate.Trim(), StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToList();

        if (duplicatedLicensePlates.Count != 0)
        {
            errors.Add($"Duplicated license plates in request: {string.Join(", ", duplicatedLicensePlates)}");
        }

        foreach (var request in requests)
        {
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                errors.AddRange(validationResult.Errors.Select(error => error.ErrorMessage));
            }
        }

        return errors;
    }

}