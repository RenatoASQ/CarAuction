using CarAuction.Application.Auctions.CloseAuction;
using CarAuction.Application.Auctions.PlaceBid;
using CarAuction.Application.Auctions.Services;
using CarAuction.Application.Auctions.StartAuction;
using CarAuction.Application.Common.Interfaces;
using CarAuction.Application.Vehicles.Hatchbacks;
using CarAuction.Application.Vehicles.Sedans;
using CarAuction.Application.Vehicles.Services;
using CarAuction.Application.Vehicles.Shared;
using CarAuction.Application.Vehicles.Suvs;
using CarAuction.Application.Vehicles.Trucks;
using CarAuction.Infrastructure.Repositories;
using FluentValidation;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IVehicleRepository, VehicleRepository>();
builder.Services.AddSingleton<IAuctionRepository, AuctionRepository>();

builder.Services.AddScoped<IVehicleService, VehicleService>();
builder.Services.AddScoped<IAuctionService, AuctionService>();


builder.Services.AddScoped<IValidator<AddSedanRequest>, AddSedanRequestValidator>();
builder.Services.AddScoped<IValidator<AddSuvRequest>, AddSuvRequestValidator>();
builder.Services.AddScoped<IValidator<AddTruckRequest>, AddTruckRequestValidator>();
builder.Services.AddScoped<IValidator<AddHatchbackRequest>, AddHatchbackRequestValidator>();
builder.Services.AddScoped<IValidator<UpdateVehicleRequest>, UpdateVehicleRequestValidator>();
builder.Services.AddScoped<IValidator<SearchVehiclesRequest>, SearchVehiclesRequestValidator>();

builder.Services.AddScoped<IValidator<StartAuctionRequest>, StartAuctionRequestValidator>();
builder.Services.AddScoped<IValidator<CloseAuctionRequest>, CloseAuctionRequestValidator>();
builder.Services.AddScoped<IValidator<PlaceBidRequest>, PlaceBidRequestValidator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();