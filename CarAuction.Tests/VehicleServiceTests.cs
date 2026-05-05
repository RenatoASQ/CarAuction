using CarAuction.Application.Vehicles.Services;
using CarAuction.Application.Vehicles.Shared;
using CarAuction.Domain.Entities;
using CarAuction.Domain.Enums;
using CarAuction.Domain.Exceptions;
using CarAuction.Infrastructure.Repositories;

namespace CarAuction.Tests.Vehicles;

public class VehicleServiceTests
{
    [Fact]
    public void AddVehicles_WhenVehiclesAreValid_ShouldAddVehiclesAndReturnIds()
    {
        // Arrange
        var service = CreateService();

        var vehicles = new List<Vehicle>
        {
            CreateSedan("AA-00-AA"),
            CreateSuv("BB-00-BB")
        };

        // Act
        var result = service.AddVehicles(vehicles).ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(vehicles[0].Id, result);
        Assert.Contains(vehicles[1].Id, result);
    }

    [Fact]
    public void GetVehicleById_WhenVehicleExists_ShouldReturnVehicle()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new VehicleService(vehicleRepository, auctionRepository);

        var vehicle = CreateSedan("AA-00-AA");
        service.AddVehicles(new[] { vehicle }).ToList();

        // Act
        var result = service.GetVehicleById(vehicle.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(vehicle.Id, result.Id);
    }

    [Fact]
    public void GetVehicleById_WhenVehicleDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var service = CreateService();

        // Act
        var result = service.GetVehicleById(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void UpdateVehicle_WhenVehicleDoesNotHaveActiveAuction_ShouldUpdateVehicle()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new VehicleService(vehicleRepository, auctionRepository);

        var vehicle = CreateSedan("AA-00-AA");

        service.AddVehicles(new[] { vehicle }).ToList();

        var request = new UpdateVehicleRequest
        {
            Manufacturer = "Mercedes-Benz",
            Model = "C-Class",
            Year = 2022,
            StartingBid = 20000
        };

        // Act
        var updatedVehicleId = service.UpdateVehicle(vehicle.Id, request);

        // Assert
        var updatedVehicle = vehicleRepository.GetById(vehicle.Id);

        Assert.Equal(vehicle.Id, updatedVehicleId);
        Assert.NotNull(updatedVehicle);
        Assert.Equal("Mercedes-Benz", updatedVehicle.Manufacturer);
        Assert.Equal("C-Class", updatedVehicle.Model);
        Assert.Equal(2022, updatedVehicle.Year);
        Assert.Equal(20000, updatedVehicle.StartingBid);
    }

    [Fact]
    public void UpdateVehicle_WhenVehicleHasActiveAuction_ShouldThrowDomainException()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new VehicleService(vehicleRepository, auctionRepository);

        var vehicle = CreateSedan("AA-00-AA");

        service.AddVehicles(new[] { vehicle }).ToList();

        auctionRepository.Add(new Auction
        {
            VehicleId = vehicle.Id,
            StartingBid = vehicle.StartingBid
        });

        var request = new UpdateVehicleRequest
        {
            Manufacturer = "Mercedes-Benz"
        };

        // Act
        var exception = Assert.Throws<DomainException>(() => service.UpdateVehicle(vehicle.Id, request));

        // Assert
        Assert.Equal("Vehicle cannot be updated while it has an active auction.", exception.Message);
    }

    [Fact]
    public void UpdateVehicle_WhenVehicleHasOnlyClosedAuction_ShouldUpdateVehicle()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new VehicleService(vehicleRepository, auctionRepository);

        var vehicle = CreateSedan("AA-00-AA");

        service.AddVehicles(new[] { vehicle }).ToList();

        auctionRepository.Add(new Auction
        {
            VehicleId = vehicle.Id,
            StartingBid = vehicle.StartingBid,
            Status = AuctionStatus.Closed,
            ClosedAt = DateTime.UtcNow
        });

        var request = new UpdateVehicleRequest
        {
            StartingBid = 25000
        };

        // Act
        var updatedVehicleId = service.UpdateVehicle(vehicle.Id, request);

        // Assert
        var updatedVehicle = vehicleRepository.GetById(vehicle.Id);

        Assert.Equal(vehicle.Id, updatedVehicleId);
        Assert.NotNull(updatedVehicle);
        Assert.Equal(25000, updatedVehicle.StartingBid);
    }

    [Fact]
    public void UpdateVehicle_WhenOnlySomeFieldsAreProvided_ShouldPreserveUnchangedFields()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new VehicleService(vehicleRepository, auctionRepository);

        var vehicle = CreateSedan(
            "AA-00-AA",
            manufacturer: "BMW",
            model: "Serie 3",
            year: 2020,
            startingBid: 10000);

        service.AddVehicles(new[] { vehicle }).ToList();

        var request = new UpdateVehicleRequest
        {
            Manufacturer = " Mercedes-Benz "
        };

        // Act
        var updatedVehicleId = service.UpdateVehicle(vehicle.Id, request);

        // Assert
        var updatedVehicle = vehicleRepository.GetById(vehicle.Id);

        Assert.Equal(vehicle.Id, updatedVehicleId);
        Assert.NotNull(updatedVehicle);
        Assert.Equal("Mercedes-Benz", updatedVehicle.Manufacturer);
        Assert.Equal("Serie 3", updatedVehicle.Model);
        Assert.Equal(2020, updatedVehicle.Year);
        Assert.Equal(10000, updatedVehicle.StartingBid);
    }

    [Fact]
    public void RemoveVehicle_WhenVehicleExistsAndHasNoActiveAuction_ShouldRemoveVehicle()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new VehicleService(vehicleRepository, auctionRepository);

        var vehicle = CreateSedan("AA-00-AA");

        service.AddVehicles(new[] { vehicle }).ToList();

        // Act
        var removedVehicleId = service.RemoveVehicle(vehicle.Id);

        // Assert
        Assert.Equal(vehicle.Id, removedVehicleId);
        Assert.Null(vehicleRepository.GetById(vehicle.Id));
    }

    [Fact]
    public void RemoveVehicle_WhenVehicleDoesNotExist_ShouldThrowDomainException()
    {
        // Arrange
        var service = CreateService();

        var vehicleId = Guid.NewGuid();

        // Act
        var exception = Assert.Throws<DomainException>(() => service.RemoveVehicle(vehicleId));

        // Assert
        Assert.Equal("Vehicle does not exist.", exception.Message);
    }

    [Fact]
    public void RemoveVehicle_WhenVehicleHasActiveAuction_ShouldThrowDomainException()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new VehicleService(vehicleRepository, auctionRepository);

        var vehicle = CreateSedan("AA-00-AA");

        service.AddVehicles(new[] { vehicle }).ToList();

        auctionRepository.Add(new Auction
        {
            VehicleId = vehicle.Id,
            StartingBid = vehicle.StartingBid
        });

        // Act
        var exception = Assert.Throws<DomainException>(() => service.RemoveVehicle(vehicle.Id));

        // Assert
        Assert.Equal("Vehicle cannot be removed while it has an active auction.", exception.Message);
        Assert.NotNull(vehicleRepository.GetById(vehicle.Id));
    }

    [Fact]
    public void RemoveVehicle_WhenVehicleHasOnlyClosedAuction_ShouldRemoveVehicle()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new VehicleService(vehicleRepository, auctionRepository);

        var vehicle = CreateSedan("AA-00-AA");

        service.AddVehicles(new[] { vehicle }).ToList();

        auctionRepository.Add(new Auction
        {
            VehicleId = vehicle.Id,
            StartingBid = vehicle.StartingBid,
            Status = AuctionStatus.Closed,
            ClosedAt = DateTime.UtcNow
        });

        // Act
        var removedVehicleId = service.RemoveVehicle(vehicle.Id);

        // Assert
        Assert.Equal(vehicle.Id, removedVehicleId);
        Assert.Null(vehicleRepository.GetById(vehicle.Id));
    }



    [Fact]
    public void AddVehicles_WhenVehiclesCollectionIsEmpty_ShouldThrowDomainException()
    {
        // Arrange
        var service = CreateService();

        var vehicles = new List<Vehicle>();

        // Act
        var exception = Assert.Throws<DomainException>(() => service.AddVehicles(vehicles).ToList());

        // Assert
        Assert.Equal("At least one vehicle must be provided.", exception.Message);
    }

    [Fact]
    public void AddVehicles_WhenRequestContainsDuplicateLicensePlates_ShouldThrowDomainException()
    {
        // Arrange
        var service = CreateService();

        var vehicles = new List<Vehicle>
        {
            CreateSedan("AA-00-AA"),
            CreateSuv("aa-00-aa")
        };

        // Act
        var exception = Assert.Throws<DomainException>(() => service.AddVehicles(vehicles).ToList());

        // Assert
        Assert.Contains("Duplicated license plates", exception.Message);
    }

    [Fact]
    public void AddVehicles_WhenLicensePlateAlreadyExists_ShouldThrowDomainException()
    {
        // Arrange
        var service = CreateService();

        var firstVehicle = CreateSedan("AA-00-AA");
        var secondVehicle = CreateSuv("AA-00-AA");

        service.AddVehicles(new[] { firstVehicle }).ToList();

        // Act
        var exception = Assert.Throws<DomainException>(() => service.AddVehicles(new[] { secondVehicle }).ToList());

        // Assert
        Assert.Equal("A vehicle with license plate 'AA-00-AA' already exists.", exception.Message);
    }

    [Fact]
    public void GetAllVehicles_WhenVehiclesExist_ShouldReturnAllVehicles()
    {
        // Arrange
        var service = CreateService();

        var sedan = CreateSedan("AA-00-AA");
        var suv = CreateSuv("BB-00-BB");
        var truck = CreateTruck("CC-00-CC");

        service.AddVehicles(new Vehicle[] { sedan, suv, truck }).ToList();

        // Act
        var result = service.GetAllVehicles().ToList();

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Contains(result, vehicle => vehicle.Id == sedan.Id);
        Assert.Contains(result, vehicle => vehicle.Id == suv.Id);
        Assert.Contains(result, vehicle => vehicle.Id == truck.Id);
    }

    [Fact]
    public void SearchVehicles_WhenFilteringByType_ShouldReturnOnlyVehiclesWithThatType()
    {
        // Arrange
        var service = CreateService();

        var sedan = CreateSedan("AA-00-AA");
        var suv = CreateSuv("BB-00-BB");
        var truck = CreateTruck("CC-00-CC");

        service.AddVehicles(new Vehicle[] { sedan, suv, truck }).ToList();

        var request = new SearchVehiclesRequest
        {
            Type = VehicleType.Suv
        };

        // Act
        var result = service.SearchVehicles(request).ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal(suv.Id, result[0].Id);
        Assert.Equal(VehicleType.Suv, result[0].Type);
    }

    [Fact]
    public void SearchVehicles_WhenFilteringByManufacturer_ShouldReturnMatchingVehiclesIgnoringCase()
    {
        // Arrange
        var service = CreateService();

        var bmwSedan = CreateSedan("AA-00-AA", manufacturer: "BMW");
        var bmwSuv = CreateSuv("BB-00-BB", manufacturer: "BMW");
        var audiTruck = CreateTruck("CC-00-CC", manufacturer: "Audi");

        service.AddVehicles(new Vehicle[] { bmwSedan, bmwSuv, audiTruck }).ToList();

        var request = new SearchVehiclesRequest
        {
            Manufacturer = "bmw"
        };

        // Act
        var result = service.SearchVehicles(request).ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, vehicle => Assert.Equal("BMW", vehicle.Manufacturer));
    }

    [Fact]
    public void SearchVehicles_WhenFilteringByModel_ShouldReturnMatchingVehiclesIgnoringCase()
    {
        // Arrange
        var service = CreateService();

        var golf = CreateHatchback("AA-00-AA", model: "Golf");
        var polo = CreateHatchback("BB-00-BB", model: "Polo");
        var anotherGolf = CreateSedan("CC-00-CC", model: "Golf");

        service.AddVehicles(new Vehicle[] { golf, polo, anotherGolf }).ToList();

        var request = new SearchVehiclesRequest
        {
            Model = "golf"
        };

        // Act
        var result = service.SearchVehicles(request).ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, vehicle => Assert.Equal("Golf", vehicle.Model));
    }

    [Fact]
    public void SearchVehicles_WhenFilteringByYear_ShouldReturnMatchingVehicles()
    {
        // Arrange
        var service = CreateService();

        var vehicle2020 = CreateSedan("AA-00-AA", year: 2020);
        var vehicle2021 = CreateSuv("BB-00-BB", year: 2021);
        var anotherVehicle2020 = CreateTruck("CC-00-CC", year: 2020);

        service.AddVehicles(new Vehicle[] { vehicle2020, vehicle2021, anotherVehicle2020 }).ToList();

        var request = new SearchVehiclesRequest
        {
            Year = 2020
        };

        // Act
        var result = service.SearchVehicles(request).ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, vehicle => Assert.Equal(2020, vehicle.Year));
    }

    [Fact]
    public void SearchVehicles_WhenFilteringByMultipleFields_ShouldReturnOnlyMatchingVehicles()
    {
        // Arrange
        var service = CreateService();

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

        var wrongType = CreateSuv(
            licensePlate: "DD-00-DD",
            manufacturer: "BMW",
            model: "Serie 3",
            year: 2020);

        service.AddVehicles(new Vehicle[] { expectedVehicle, wrongManufacturer, wrongYear, wrongType }).ToList();

        var request = new SearchVehiclesRequest
        {
            Type = VehicleType.Sedan,
            Manufacturer = "BMW",
            Model = "Serie 3",
            Year = 2020
        };

        // Act
        var result = service.SearchVehicles(request).ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal(expectedVehicle.Id, result[0].Id);
    }

    [Fact]
    public void SearchVehicles_WhenHasActiveAuctionIsNull_ShouldNotFilterByAuctionStatus()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new VehicleService(vehicleRepository, auctionRepository);

        var vehicleWithAuction = CreateSedan("AA-00-AA");
        var vehicleWithoutAuction = CreateSuv("BB-00-BB");

        service.AddVehicles(new Vehicle[] { vehicleWithAuction, vehicleWithoutAuction }).ToList();

        auctionRepository.Add(new Auction
        {
            VehicleId = vehicleWithAuction.Id,
            StartingBid = vehicleWithAuction.StartingBid
        });

        var request = new SearchVehiclesRequest
        {
            HasActiveAuction = null
        };

        // Act
        var result = service.SearchVehicles(request).ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, vehicle => vehicle.Id == vehicleWithAuction.Id);
        Assert.Contains(result, vehicle => vehicle.Id == vehicleWithoutAuction.Id);
    }

    [Fact]
    public void SearchVehicles_WhenHasActiveAuctionIsTrue_ShouldReturnOnlyVehiclesWithActiveAuction()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new VehicleService(vehicleRepository, auctionRepository);

        var vehicleWithAuction = CreateSedan("AA-00-AA");
        var vehicleWithoutAuction = CreateSuv("BB-00-BB");

        service.AddVehicles(new Vehicle[] { vehicleWithAuction, vehicleWithoutAuction }).ToList();

        auctionRepository.Add(new Auction
        {
            VehicleId = vehicleWithAuction.Id,
            StartingBid = vehicleWithAuction.StartingBid
        });

        var request = new SearchVehiclesRequest
        {
            HasActiveAuction = true
        };

        // Act
        var result = service.SearchVehicles(request).ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal(vehicleWithAuction.Id, result[0].Id);
    }

    [Fact]
    public void SearchVehicles_WhenHasActiveAuctionIsFalse_ShouldReturnOnlyVehiclesWithoutActiveAuction()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new VehicleService(vehicleRepository, auctionRepository);

        var vehicleWithAuction = CreateSedan("AA-00-AA");
        var vehicleWithoutAuction = CreateSuv("BB-00-BB");

        service.AddVehicles(new Vehicle[] { vehicleWithAuction, vehicleWithoutAuction }).ToList();

        auctionRepository.Add(new Auction
        {
            VehicleId = vehicleWithAuction.Id,
            StartingBid = vehicleWithAuction.StartingBid
        });

        var request = new SearchVehiclesRequest
        {
            HasActiveAuction = false
        };

        // Act
        var result = service.SearchVehicles(request).ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal(vehicleWithoutAuction.Id, result[0].Id);
    }

    [Fact]
    public void SearchVehicles_WhenHasActiveAuctionAndManufacturerAreProvided_ShouldApplyBothFilters()
    {
        // Arrange
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();
        var service = new VehicleService(vehicleRepository, auctionRepository);

        var activeBmw = CreateSedan("AA-00-AA", manufacturer: "BMW");
        var inactiveBmw = CreateSuv("BB-00-BB", manufacturer: "BMW");
        var activeAudi = CreateTruck("CC-00-CC", manufacturer: "Audi");

        service.AddVehicles(new Vehicle[] { activeBmw, inactiveBmw, activeAudi }).ToList();

        auctionRepository.Add(new Auction
        {
            VehicleId = activeBmw.Id,
            StartingBid = activeBmw.StartingBid
        });

        auctionRepository.Add(new Auction
        {
            VehicleId = activeAudi.Id,
            StartingBid = activeAudi.StartingBid
        });

        var request = new SearchVehiclesRequest
        {
            Manufacturer = "BMW",
            HasActiveAuction = true
        };

        // Act
        var result = service.SearchVehicles(request).ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal(activeBmw.Id, result[0].Id);
    }

    private static VehicleService CreateService()
    {
        var vehicleRepository = new VehicleRepository();
        var auctionRepository = new AuctionRepository();

        return new VehicleService(vehicleRepository, auctionRepository);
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

    private static Hatchback CreateHatchback(
        string licensePlate,
        string manufacturer = "Volkswagen",
        string model = "Golf",
        int year = 2020,
        decimal startingBid = 8000,
        int numberOfDoors = 5)
    {
        return new Hatchback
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

    private static Truck CreateTruck(
        string licensePlate,
        string manufacturer = "Volvo",
        string model = "FH",
        int year = 2019,
        decimal startingBid = 25000,
        decimal loadCapacity = 12000)
    {
        return new Truck
        {
            LicensePlate = licensePlate,
            Manufacturer = manufacturer,
            Model = model,
            Year = year,
            StartingBid = startingBid,
            LoadCapacity = loadCapacity
        };
    }
}