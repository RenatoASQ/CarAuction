using CarAuction.Application.Auctions.SearchAuctions;
using CarAuction.Application.Auctions.Services;
using CarAuction.Domain.Entities;
using CarAuction.Domain.Enums;
using CarAuction.Domain.Exceptions;
using CarAuction.Infrastructure.Repositories;

namespace CarAuction.Tests.Auctions;

public class AuctionServiceTests
{
    [Fact]
    public void StartAuction_WhenVehicleExists_ShouldCreateAuctionAndReturnAuctionId()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var vehicle = CreateSedan("AA-00-AA");
        vehicleRepository.Add(vehicle);

        // Act
        var auctionId = service.StartAuction(vehicle.Id);

        // Assert
        var auction = auctionRepository.GetById(auctionId);

        Assert.NotNull(auction);
        Assert.Equal(vehicle.Id, auction.VehicleId);
        Assert.Equal(vehicle.StartingBid, auction.StartingBid);
        Assert.Equal(AuctionStatus.Active, auction.Status);
    }

    [Fact]
    public void StartAuction_WhenVehicleDoesNotExist_ShouldThrowDomainException()
    {
        // Arrange
        var service = CreateService();

        var invalidVehicleId = Guid.NewGuid();

        // Act
        var exception = Assert.Throws<DomainException>(() => service.StartAuction(invalidVehicleId));

        // Assert
        Assert.Equal("Vehicle does not exist.", exception.Message);
    }

    [Fact]
    public void StartAuction_WhenVehicleAlreadyHasActiveAuction_ShouldThrowDomainException()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var vehicle = CreateSedan("AA-00-AA");
        vehicleRepository.Add(vehicle);

        service.StartAuction(vehicle.Id);

        // Act
        var exception = Assert.Throws<DomainException>(() => service.StartAuction(vehicle.Id));

        // Assert
        Assert.Equal("Vehicle already has an active auction.", exception.Message);
    }

    [Fact]
    public void StartAuction_WhenVehicleHasClosedAuction_ShouldAllowStartingNewAuction()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var vehicle = CreateSedan("AA-00-AA");
        vehicleRepository.Add(vehicle);

        var firstAuctionId = service.StartAuction(vehicle.Id);
        service.CloseAuction(firstAuctionId);

        // Act
        var secondAuctionId = service.StartAuction(vehicle.Id);

        // Assert
        var secondAuction = auctionRepository.GetById(secondAuctionId);

        Assert.NotNull(secondAuction);
        Assert.Equal(vehicle.Id, secondAuction.VehicleId);
        Assert.Equal(AuctionStatus.Active, secondAuction.Status);
        Assert.NotEqual(firstAuctionId, secondAuctionId);
    }

    [Fact]
    public void CloseAuction_WhenAuctionExistsAndIsActive_ShouldCloseAuctionAndReturnAuctionId()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var vehicle = CreateSedan("AA-00-AA");
        vehicleRepository.Add(vehicle);

        var auctionId = service.StartAuction(vehicle.Id);

        // Act
        var result = service.CloseAuction(auctionId);

        // Assert
        var auction = auctionRepository.GetById(auctionId);

        Assert.Equal(auctionId, result);
        Assert.NotNull(auction);
        Assert.Equal(AuctionStatus.Closed, auction.Status);
        Assert.NotNull(auction.ClosedAt);
    }

    [Fact]
    public void CloseAuction_WhenAuctionDoesNotExist_ShouldThrowDomainException()
    {
        // Arrange
        var service = CreateService();

        var invalidAuctionId = Guid.NewGuid();

        // Act
        var exception = Assert.Throws<DomainException>(() => service.CloseAuction(invalidAuctionId));

        // Assert
        Assert.Equal("Auction does not exist.", exception.Message);
    }

    [Fact]
    public void PlaceBid_WhenBidIsValid_ShouldStoreUsername()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var vehicle = CreateSedan("AA-00-AA", startingBid: 10000);
        vehicleRepository.Add(vehicle);

        var auctionId = service.StartAuction(vehicle.Id);

        // Act
        var bidId = service.PlaceBid(auctionId, "Renato Quelhas", 11000);

        // Assert
        var auction = auctionRepository.GetById(auctionId);

        Assert.NotNull(auction);
        Assert.Single(auction.Bids);
        Assert.Equal(bidId, auction.Bids[0].Id);
        Assert.Equal("Renato Quelhas", auction.Bids[0].Username);
        Assert.Equal(11000, auction.Bids[0].Amount);
    }

    [Fact]
    public void PlaceBid_WhenUsernameIsEmpty_ShouldThrowDomainException()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var vehicle = CreateSedan("AA-00-AA", startingBid: 10000);
        vehicleRepository.Add(vehicle);

        var auctionId = service.StartAuction(vehicle.Id);

        // Act
        var exception = Assert.Throws<DomainException>(() => service.PlaceBid(auctionId, "   ", 11000));

        // Assert
        Assert.Equal("Username is required.", exception.Message);
    }


    [Fact]
    public void CloseAuction_WhenAuctionIsAlreadyClosed_ShouldThrowDomainException()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var vehicle = CreateSedan("AA-00-AA");
        vehicleRepository.Add(vehicle);

        var auctionId = service.StartAuction(vehicle.Id);
        service.CloseAuction(auctionId);

        // Act
        var exception = Assert.Throws<DomainException>(() => service.CloseAuction(auctionId));

        // Assert
        Assert.Equal("Auction is not active.", exception.Message);
    }

    [Fact]
    public void PlaceBid_WhenAuctionExistsAndBidIsValid_ShouldCreateBidAndReturnBidId()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var vehicle = CreateSedan("AA-00-AA", startingBid: 10000);
        vehicleRepository.Add(vehicle);

        var auctionId = service.StartAuction(vehicle.Id);

        // Act
        var bidId = service.PlaceBid(auctionId, "Renato Quelhas", 11000);

        // Assert
        var auction = auctionRepository.GetById(auctionId);

        Assert.NotNull(auction);
        Assert.Single(auction.Bids);
        Assert.Equal(bidId, auction.Bids[0].Id);
        Assert.Equal(auctionId, auction.Bids[0].AuctionId);
        Assert.Equal(11000, auction.Bids[0].Amount);
    }

    [Fact]
    public void PlaceBid_WhenAuctionDoesNotExist_ShouldThrowDomainException()
    {
        // Arrange
        var service = CreateService();

        var invalidAuctionId = Guid.NewGuid();

        // Act
        var exception = Assert.Throws<DomainException>(() => service.PlaceBid(invalidAuctionId, "Renato Quelhas", 11000));

        // Assert
        Assert.Equal("Auction does not exist.", exception.Message);
    }

    [Fact]
    public void PlaceBid_WhenAuctionIsClosed_ShouldThrowDomainException()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var vehicle = CreateSedan("AA-00-AA", startingBid: 10000);
        vehicleRepository.Add(vehicle);

        var auctionId = service.StartAuction(vehicle.Id);
        service.CloseAuction(auctionId);

        // Act
        var exception = Assert.Throws<DomainException>(() => service.PlaceBid(auctionId, "Renato Quelhas", 11000));

        // Assert
        Assert.Equal("Auction is not active.", exception.Message);
    }

    [Fact]
    public void PlaceBid_WhenAmountIsEqualToStartingBid_ShouldThrowDomainException()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var vehicle = CreateSedan("AA-00-AA", startingBid: 10000);
        vehicleRepository.Add(vehicle);

        var auctionId = service.StartAuction(vehicle.Id);

        // Act
        var exception = Assert.Throws<DomainException>(() => service.PlaceBid(auctionId, "Renato Quelhas", 10000));

        // Assert
        Assert.Equal("Bid amount must be greater than current highest bid.", exception.Message);
    }

    [Fact]
    public void PlaceBid_WhenAmountIsLowerThanStartingBid_ShouldThrowDomainException()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var vehicle = CreateSedan("AA-00-AA", startingBid: 10000);
        vehicleRepository.Add(vehicle);

        var auctionId = service.StartAuction(vehicle.Id);

        // Act
        var exception = Assert.Throws<DomainException>(() => service.PlaceBid(auctionId, "Renato Quelhas", 9000));

        // Assert
        Assert.Equal("Bid amount must be greater than current highest bid.", exception.Message);
    }

    [Fact]
    public void PlaceBid_WhenAmountIsEqualToCurrentHighestBid_ShouldThrowDomainException()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var vehicle = CreateSedan("AA-00-AA", startingBid: 10000);
        vehicleRepository.Add(vehicle);

        var auctionId = service.StartAuction(vehicle.Id);
        service.PlaceBid(auctionId, "Renato Quelhas", 11000);

        // Act
        var exception = Assert.Throws<DomainException>(() => service.PlaceBid(auctionId, "Renato Quelhas", 11000));

        // Assert
        Assert.Equal("Bid amount must be greater than current highest bid.", exception.Message);
    }

    [Fact]
    public void PlaceBid_WhenAmountIsLowerThanCurrentHighestBid_ShouldThrowDomainException()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var vehicle = CreateSedan("AA-00-AA", startingBid: 10000);
        vehicleRepository.Add(vehicle);

        var auctionId = service.StartAuction(vehicle.Id);
        service.PlaceBid(auctionId, "Renato Quelhas", 12000);

        // Act
        var exception = Assert.Throws<DomainException>(() => service.PlaceBid(auctionId, "Renato Quelhas", 11000));

        // Assert
        Assert.Equal("Bid amount must be greater than current highest bid.", exception.Message);
    }

    [Fact]
    public void PlaceBid_WhenMultipleValidBidsArePlaced_ShouldKeepHighestBidUpdated()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var vehicle = CreateSedan("AA-00-AA", startingBid: 10000);
        vehicleRepository.Add(vehicle);

        var auctionId = service.StartAuction(vehicle.Id);

        // Act
        service.PlaceBid(auctionId, "Renato Quelhas", 11000);
        service.PlaceBid(auctionId, "Renato Quelhas", 12000);
        service.PlaceBid(auctionId, "Renato Quelhas", 13000);

        // Assert
        var auction = auctionRepository.GetById(auctionId);

        Assert.NotNull(auction);
        Assert.Equal(3, auction.Bids.Count);
        Assert.Equal(13000, auction.HighestBid);
    }

    [Fact]
    public void GetAllAuctions_WhenAuctionsExist_ShouldReturnAllAuctions()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var sedan = CreateSedan("AA-00-AA");
        var suv = CreateSuv("BB-00-BB");

        vehicleRepository.Add(sedan);
        vehicleRepository.Add(suv);

        var firstAuctionId = service.StartAuction(sedan.Id);
        var secondAuctionId = service.StartAuction(suv.Id);

        // Act
        var result = service.GetAllAuctions().ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, auction => auction.Id == firstAuctionId);
        Assert.Contains(result, auction => auction.Id == secondAuctionId);
    }

    [Fact]
    public void GetActiveAuctions_WhenThereAreActiveAndClosedAuctions_ShouldReturnOnlyActiveAuctions()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var sedan = CreateSedan("AA-00-AA");
        var suv = CreateSuv("BB-00-BB");

        vehicleRepository.Add(sedan);
        vehicleRepository.Add(suv);

        var closedAuctionId = service.StartAuction(sedan.Id);
        var activeAuctionId = service.StartAuction(suv.Id);

        service.CloseAuction(closedAuctionId);

        // Act
        var result = service.GetActiveAuctions().ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal(activeAuctionId, result[0].Id);
        Assert.Equal(AuctionStatus.Active, result[0].Status);
    }

    [Fact]
    public void SearchAuctions_WhenFilteringByVehicleType_ShouldReturnOnlyMatchingActiveAuctions()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var sedan = CreateSedan("AA-00-AA");
        var suv = CreateSuv("BB-00-BB");

        vehicleRepository.Add(sedan);
        vehicleRepository.Add(suv);

        var sedanAuctionId = service.StartAuction(sedan.Id);
        service.StartAuction(suv.Id);

        var request = new SearchAuctionsRequest
        {
            Type = VehicleType.Sedan
        };

        // Act
        var result = service.SearchAuctions(request).ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal(sedanAuctionId, result[0].Id);
        Assert.Equal(sedan.Id, result[0].VehicleId);
    }

    [Fact]
    public void SearchAuctions_WhenFilteringByManufacturer_ShouldReturnOnlyMatchingActiveAuctions()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var bmw = CreateSedan("AA-00-AA", manufacturer: "BMW");
        var audi = CreateSuv("BB-00-BB", manufacturer: "Audi");

        vehicleRepository.Add(bmw);
        vehicleRepository.Add(audi);

        var bmwAuctionId = service.StartAuction(bmw.Id);
        service.StartAuction(audi.Id);

        var request = new SearchAuctionsRequest
        {
            Manufacturer = "bmw"
        };

        // Act
        var result = service.SearchAuctions(request).ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal(bmwAuctionId, result[0].Id);
        Assert.Equal(bmw.Id, result[0].VehicleId);
    }

    [Fact]
    public void SearchAuctions_WhenStatusIsActive_ShouldNotReturnClosedAuction()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var bmw = CreateSedan("AA-00-AA", manufacturer: "BMW");
        var audi = CreateSuv("BB-00-BB", manufacturer: "Audi");

        vehicleRepository.Add(bmw);
        vehicleRepository.Add(audi);

        var closedAuctionId = service.StartAuction(bmw.Id);
        var activeAuctionId = service.StartAuction(audi.Id);

        service.CloseAuction(closedAuctionId);

        var request = new SearchAuctionsRequest
        {
            Manufacturer = "BMW",
            Status = AuctionStatus.Active
        };

        // Act
        var result = service.SearchAuctions(request).ToList();

        // Assert
        Assert.Empty(result);
        Assert.DoesNotContain(result, auction => auction.Id == closedAuctionId);
        Assert.DoesNotContain(result, auction => auction.Id == activeAuctionId);
    }

    [Fact]
    public void SearchAuctions_WhenStatusIsNotProvided_ShouldReturnMatchingClosedAuction()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var bmw = CreateSedan("AA-00-AA", manufacturer: "BMW");
        var audi = CreateSuv("BB-00-BB", manufacturer: "Audi");

        vehicleRepository.Add(bmw);
        vehicleRepository.Add(audi);

        var closedAuctionId = service.StartAuction(bmw.Id);
        var activeAuctionId = service.StartAuction(audi.Id);

        service.CloseAuction(closedAuctionId);

        var request = new SearchAuctionsRequest
        {
            Manufacturer = "BMW"
        };

        // Act
        var result = service.SearchAuctions(request).ToList();

        // Assert
        Assert.Single(result);
        Assert.Contains(result, auction => auction.Id == closedAuctionId);
        Assert.DoesNotContain(result, auction => auction.Id == activeAuctionId);
        Assert.All(result, auction => Assert.Equal(AuctionStatus.Closed, auction.Status));
    }

    [Fact]
    public void SearchAuctions_WhenFilteringByMultipleVehicleFields_ShouldReturnOnlyMatchingActiveAuctions()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new AuctionService(auctionRepository, vehicleRepository);

        var expectedVehicle = CreateSedan(
            licensePlate: "AA-00-AA",
            manufacturer: "BMW",
            model: "Serie 3",
            year: 2020);

        var wrongManufacturer = CreateSedan(
            licensePlate: "BB-00-BB",
            manufacturer: "Audi",
            model: "Serie 3",
            year: 2020);

        var wrongYear = CreateSedan(
            licensePlate: "CC-00-CC",
            manufacturer: "BMW",
            model: "Serie 3",
            year: 2021);

        vehicleRepository.Add(expectedVehicle);
        vehicleRepository.Add(wrongManufacturer);
        vehicleRepository.Add(wrongYear);

        var expectedAuctionId = service.StartAuction(expectedVehicle.Id);
        service.StartAuction(wrongManufacturer.Id);
        service.StartAuction(wrongYear.Id);

        var request = new SearchAuctionsRequest
        {
            Type = VehicleType.Sedan,
            Manufacturer = "BMW",
            Model = "Serie 3",
            Year = 2020
        };

        // Act
        var result = service.SearchAuctions(request).ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal(expectedAuctionId, result[0].Id);
        Assert.Equal(expectedVehicle.Id, result[0].VehicleId);
    }

    private static AuctionService CreateService()
    {
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();

        return new AuctionService(auctionRepository, vehicleRepository);
    }

    private static Sedan CreateSedan(
        string licensePlate,
        string manufacturer = "BMW",
        string model = "Serie 3",
        int year = 2020,
        decimal startingBid = 10000,
        int numberOfDoors = 4)
    {
        return new Sedan
        {
            LicensePlate = licensePlate,
            Manufacturer = manufacturer,
            Model = model,
            Year = year,
            StartingBid = startingBid,
            NumberOfDoors = numberOfDoors
        };
    }

    private static Suv CreateSuv(
        string licensePlate,
        string manufacturer = "Audi",
        string model = "Q5",
        int year = 2021,
        decimal startingBid = 15000,
        int numberOfSeats = 5)
    {
        return new Suv
        {
            LicensePlate = licensePlate,
            Manufacturer = manufacturer,
            Model = model,
            Year = year,
            StartingBid = startingBid,
            NumberOfSeats = numberOfSeats
        };
    }
}