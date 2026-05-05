using CarAuction.Application.Auctions.CloseAuction;
using CarAuction.Application.Auctions.PlaceBid;
using CarAuction.Application.Auctions.SearchAuctions;
using CarAuction.Application.Auctions.Services;
using CarAuction.Application.Auctions.StartAuction;
using CarAuction.Domain.Entities;
using CarAuction.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CarAuction.Api.Controllers;

[ApiController]
[Route("api/auctions")]
public class AuctionsController : ControllerBase
{
    [HttpPost("start")]
    public async Task<ActionResult<Guid>> StartAuction(
        StartAuctionRequest request,
        [FromServices] IAuctionService auctionService,
        [FromServices] IValidator<StartAuctionRequest> validator)
    {
        var validationResult = await validator.ValidateAsync(request);

        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        try
        {

            var auctionId = auctionService.StartAuction(request.VehicleId);

            return Ok(auctionId);
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("close")]
    public async Task<ActionResult<Guid>> CloseAuction(
        CloseAuctionRequest request,
        [FromServices] IAuctionService auctionService,
        [FromServices] IValidator<CloseAuctionRequest> validator)
    {
        var validationResult = await validator.ValidateAsync(request);

        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);
        try
        {
            var closedAuctionId = auctionService.CloseAuction(request.AuctionId);

            return Ok(closedAuctionId);
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public ActionResult<IEnumerable<Auction>> GetAllAuctions(
        [FromServices] IAuctionService auctionService)
    {
        var auctions = auctionService.GetAllAuctions();

        return Ok(auctions);
    }

    [HttpGet("active")]
    public ActionResult<IEnumerable<Auction>> GetActiveAuctions(
        [FromServices] IAuctionService auctionService)
    {
        var auctions = auctionService.GetActiveAuctions();

        return Ok(auctions);
    }

    [HttpPost("bids")]
    public async Task<ActionResult<Guid>> PlaceBid(
        PlaceBidRequest request,
        [FromServices] IAuctionService auctionService,
        [FromServices] IValidator<PlaceBidRequest> validator)
    {
        var validationResult = await validator.ValidateAsync(request);

        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        try
        {
            var bidId = auctionService.PlaceBid(request.AuctionId, request.Username, request.Amount);

            return Ok(bidId);
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("search")]
    public ActionResult<IEnumerable<Auction>> SearchAuctions(
        [FromQuery] SearchAuctionsRequest request,
        [FromServices] IAuctionService auctionService)
    {
        var auctions = auctionService.SearchAuctions(request);

        return Ok(auctions);
    }
}