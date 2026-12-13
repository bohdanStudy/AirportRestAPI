//using Api.Dtos;
//using Domain.Flights;
//using FluentAssertions;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Net;
//using System.Net.Http.Json;
//using System.Text;
//using Tests.Common;
//using Tests.Data.Flights;

//namespace Api.Tests.Integration.Flights
//{
//    public class FlightsControllerTests : BaseIntegrationTest, IAsyncLifetime
//    {
//        private readonly Flight _firstTestFlight;
//        private readonly Flight _secondTestFlight;
//        private readonly Flight _thirdTestFlight;
//        private readonly Flight _invalidTestFlight;
//        private readonly Flight _flightToDelete;
//        private readonly Flight _flightToSearch;

//        private readonly string _createFlightRoute;
//        private readonly string _updateFlightRoute;

//        public FlightsControllerTests(IntegrationTestWebFactory factory) : base(factory)
//        {
//            _firstTestFlight = FlightsTestData.FirstTestFlight();
//            _secondTestFlight = FlightsTestData.SecondTestFlight();
//            _thirdTestFlight = FlightsTestData.ThirdTestFlight();
//            _invalidTestFlight = FlightsTestData.InvalidFlight();
//            _flightToSearch = FlightsTestData.FlightToSearch();
//            _flightToDelete = FlightsTestData.FlightToDelate();
//            _createFlightRoute = "flights";
//            _updateFlightRoute = $"flights/{_secondTestFlight.Id}";
//        }

//        public async Task InitializeAsync()
//        {
//            await Context.Flights.AddAsync(_secondTestFlight);
//            await Context.Flights.AddAsync(_flightToDelete);
//            await Context.Flights.AddAsync(_flightToSearch);
//            await Context.SaveChangesAsync();
//            Context.ChangeTracker.Clear();
//        }

//        public async Task DisposeAsync()
//        {
//            Context.Flights.RemoveRange(Context.Flights);
//            await Context.SaveChangesAsync();
//            Context.ChangeTracker.Clear();
//        }


//        [Fact]
//        public async Task ShouldCreateFlight()
//        {
//            // Arrange

//            var request = new CreateFlightDto(
//                FlightNumber: _firstTestFlight.FlightNumber,
//                Destination: _firstTestFlight.Destination,
//                DepartureTime: _firstTestFlight.DepartureTime,
//                SeatsCount: _firstTestFlight.SeatsCount,
//                Status: _firstTestFlight.Status);


//            // Act
//            var response = await Client.PostAsJsonAsync(_createFlightRoute, request);


//            // Assert
//            response.IsSuccessStatusCode.Should().BeTrue();
//            var responseDto = await response.Content.ReadFromJsonAsync<FlightDto>();

//            responseDto.Should().NotBeNull();

//            var dbFlight = await Context.Flights.FirstOrDefaultAsync(x => x.Id ==
//            new FlightId(responseDto!.Id));

//            dbFlight.Should().NotBeNull();
//            dbFlight!.FlightNumber.Should().Be(_firstTestFlight.FlightNumber);
//            dbFlight!.Destination.Should().Be(_firstTestFlight.Destination);
//            dbFlight!.DepartureTime.Should().Be(_firstTestFlight.DepartureTime);
//            dbFlight!.SeatsCount.Should().Be(_firstTestFlight.SeatsCount);
//            dbFlight!.Status.Should().Be(_firstTestFlight.Status);
//        }

//        [Fact]
//        public async Task ShouldNotCreateFlightBecauseFlightNumberIsNotUnique()
//        {
//            // Arrange
//            var request = new CreateFlightDto(
//                FlightNumber: _secondTestFlight.FlightNumber,
//                Destination: _secondTestFlight.Destination,
//                DepartureTime: _secondTestFlight.DepartureTime,
//                SeatsCount: _secondTestFlight.SeatsCount,
//                Status: _secondTestFlight.Status);
//            // Act
//            var response = await Client.PostAsJsonAsync(_createFlightRoute, request);
//            // Assert
//            response.IsSuccessStatusCode.Should().BeFalse();
//            response.StatusCode.Should().Be(HttpStatusCode.Conflict);

//            var dbFlight = await Context.Flights.SingleAsync(x => x.FlightNumber == _secondTestFlight.FlightNumber);
//            dbFlight.Id.Should().Be(_secondTestFlight.Id);
//        }

//        [Fact]
//        public async Task ShouldUpdateFlight()
//        {
//            // Arrange
//            var request = new UpdateFlightDto(
//                FlightNumber: _thirdTestFlight.FlightNumber,
//                Destination: _thirdTestFlight.Destination,
//                DepartureTime: _thirdTestFlight.DepartureTime,
//                SeatsCount: _thirdTestFlight.SeatsCount,
//                Status: _thirdTestFlight.Status);
//            // Act
//            var response = await Client.PutAsJsonAsync(_updateFlightRoute, request);
//            // Assert
//            response.IsSuccessStatusCode.Should().BeTrue();
//            var responseDto = await response.Content.ReadFromJsonAsync<FlightDto>();
//            responseDto.Should().NotBeNull();
//            var dbFlight = await Context.Flights.FirstOrDefaultAsync(x => x.Id ==
//            new FlightId(responseDto!.Id));
//            dbFlight.Should().NotBeNull();
//            dbFlight!.FlightNumber.Should().Be(_thirdTestFlight.FlightNumber);
//            dbFlight!.Destination.Should().Be(_thirdTestFlight.Destination);
//            dbFlight!.DepartureTime.Should().Be(_thirdTestFlight.DepartureTime);
//            dbFlight!.SeatsCount.Should().Be(_thirdTestFlight.SeatsCount);
//            dbFlight!.Status.Should().Be(_thirdTestFlight.Status);
//        }

//        [Fact]
//        public async Task ShouldNotCreateFlightBecauseRequestIsInvalid()
//        {
//            // Arrange
//            var request = new CreateFlightDto(
//                FlightNumber: _invalidTestFlight.FlightNumber,
//                Destination: _invalidTestFlight.Destination,
//                DepartureTime: _invalidTestFlight.DepartureTime,
//                SeatsCount: _invalidTestFlight.SeatsCount,
//                Status: _invalidTestFlight.Status);
//            // Act
//            var response = await Client.PostAsJsonAsync(_createFlightRoute, request);
//            // Assert
//            response.IsSuccessStatusCode.Should().BeFalse();
//            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
//            var count = await Context.Flights.CountAsync();
//            count.Should().Be(3);
//        }

//        [Fact]
//        public async Task ShouldNotUpdateFlightBecauseRequestIsInvalid()
//        {
//            // Arrange
//            var request = new UpdateFlightDto(
//                FlightNumber: _invalidTestFlight.FlightNumber,
//                Destination: _invalidTestFlight.Destination,
//                DepartureTime: _invalidTestFlight.DepartureTime,
//                SeatsCount: _invalidTestFlight.SeatsCount,
//                Status: _invalidTestFlight.Status);
//            // Act
//            var response = await Client.PutAsJsonAsync(_updateFlightRoute, request);
//            // Assert
//            response.IsSuccessStatusCode.Should().BeFalse();
//            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
//        }

//        [Fact]
//        public async Task ShouldNotUpdateFlightBecauseFlightNotFound()
//        {
//            // Arrange
//            var request = new UpdateFlightDto(
//                FlightNumber: _thirdTestFlight.FlightNumber,
//                Destination: _thirdTestFlight.Destination,
//                DepartureTime: _thirdTestFlight.DepartureTime,
//                SeatsCount: _thirdTestFlight.SeatsCount,
//                Status: _thirdTestFlight.Status);
//            var updateRoute = $"flights/{Guid.NewGuid()}";
//            // Act
//            var response = await Client.PutAsJsonAsync(updateRoute, request);
//            // Assert
//            response.IsSuccessStatusCode.Should().BeFalse();
//            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
//        }

//        [Fact]
//        public async Task ShouldNotUpdateFlightBecauseFlightNumberAlreadyTaken()
//        {
//            // Arrange
//            var request = new UpdateFlightDto(
//                FlightNumber: _flightToDelete.FlightNumber,
//                Destination: _thirdTestFlight.Destination,
//                DepartureTime: _thirdTestFlight.DepartureTime,
//                SeatsCount: _thirdTestFlight.SeatsCount,
//                Status: _thirdTestFlight.Status);

//            // Act
//            var response = await Client.PutAsJsonAsync(_updateFlightRoute, request);

//            // Assert
//            response.StatusCode.Should().Be(HttpStatusCode.Conflict);

//            var second = await Context.Flights.SingleAsync(x => x.Id == _secondTestFlight.Id);
//            second.FlightNumber.Should().Be(_secondTestFlight.FlightNumber);

//            var other = await Context.Flights.SingleAsync(x => x.Id == _flightToDelete.Id);
//            other.FlightNumber.Should().Be(_flightToDelete.FlightNumber);
//        }

//        [Fact]
//        public async Task ShouldDeleteFlight()
//        {

//            var deleteRoute = $"flights/{_flightToDelete.Id}";

//            // Act
//            var response = await Client.DeleteAsync(deleteRoute);

//            // Assert
//            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

//            var deletedFlight = await Context.Flights.FirstOrDefaultAsync(x => x.Id == _flightToDelete.Id);
//            deletedFlight.Should().BeNull();
//        }

//        [Fact]
//        public async Task ShouldNotDeleteFlightBecauseFlightNotFound()
//        {
//            // Arrange
//            var nonExistentId = Guid.NewGuid();
//            var deleteRoute = $"flights/{nonExistentId}";

//            var flightsBefore = await Context.Flights.ToListAsync();

//            // Act
//            var response = await Client.DeleteAsync(deleteRoute);

//            // Assert
//            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

//            var flightsAfter = await Context.Flights.ToListAsync();
//            flightsAfter.Should().HaveCount(flightsBefore.Count);

//            var secondFlightAfter = await Context.Flights.FirstOrDefaultAsync(x => x.Id == _secondTestFlight.Id);
//            secondFlightAfter.Should().NotBeNull();
//            secondFlightAfter!.Id.Should().Be(_secondTestFlight.Id);
//            secondFlightAfter!.FlightNumber.Should().Be(_secondTestFlight.FlightNumber);
//            secondFlightAfter!.Destination.Should().Be(_secondTestFlight.Destination);
//            secondFlightAfter!.DepartureTime.Should().Be(_secondTestFlight.DepartureTime);
//            secondFlightAfter!.SeatsCount.Should().Be(_secondTestFlight.SeatsCount);
//            secondFlightAfter!.Status.Should().Be(_secondTestFlight.Status);
//        }
//        // тести для фільтрації ----------------------------------------------------------------------------------------

//        [Fact]
//        public async Task ShouldFilterFlightsByFlightNumber()
//        {
//            // Arrange
//            var request = new FilterFlightsDto(
//                FlightNumber: _flightToSearch.FlightNumber,
//                Destination: null,
//                DepartureDateFrom: null,
//                DepartureDateTo: null,
//                SeatsCount: null,
//                Status: null);

//            // Act
//            var response = await Client.PostAsJsonAsync("/filter", request);

//            // Assert
//            response.IsSuccessStatusCode.Should().BeTrue();
//            var flights = await response.Content.ReadFromJsonAsync<List<FlightDto>>();
//            flights.Should().NotBeNull();
//            flights!.Should().ContainSingle();
//            flights![0].Id.Should().Be(_flightToSearch.Id.Value);
//        }

//        [Fact]
//        public async Task ShouldFilterFlightsByDestination()
//        {
//            // Arrange
//            var request = new FilterFlightsDto(
//                FlightNumber: null,
//                Destination: _flightToSearch.Destination,
//                DepartureDateFrom: null,
//                DepartureDateTo: null,
//                SeatsCount: null,
//                Status: null);
//            // Act
//            var response = await Client.PostAsJsonAsync("/filter", request);
//            // Assert
//            response.IsSuccessStatusCode.Should().BeTrue();
//            var flights = await response.Content.ReadFromJsonAsync<List<FlightDto>>();
//            flights.Should().NotBeNull();
//            flights!.Should().ContainSingle();
//            flights![0].Id.Should().Be(_flightToSearch.Id.Value);
//        }

//        [Fact]
//        public async Task ShouldFilterFlightsByDepartureDate()
//        {
//            // Arrange
//            var request = new FilterFlightsDto(
//                FlightNumber: null,
//                Destination: null,
//                DepartureDateFrom: _flightToSearch.DepartureTime.Date,
//                DepartureDateTo: null,
//                SeatsCount: null,
//                Status: null);
//            // Act
//            var response = await Client.PostAsJsonAsync("/filter", request);
//            // Assert
//            response.IsSuccessStatusCode.Should().BeTrue();
//            var flights = await response.Content.ReadFromJsonAsync<List<FlightDto>>();
//            flights.Should().NotBeNull();
//            flights!.Should().ContainSingle();
//            flights![0].Id.Should().Be(_flightToSearch.Id.Value);
//        }

//        [Fact]
//        public async Task ShouldFilterFlightsBySeatsCount()
//        {
//            // Arrange
//            var request = new FilterFlightsDto(
//                FlightNumber: null,
//                Destination: null,
//                DepartureDateFrom: null,
//                DepartureDateTo: null,
//                SeatsCount: _flightToSearch.SeatsCount,
//                Status: null);
//            // Act
//            var response = await Client.PostAsJsonAsync("/filter", request);
//            // Assert
//            response.IsSuccessStatusCode.Should().BeTrue();
//            var flights = await response.Content.ReadFromJsonAsync<List<FlightDto>>();
//            flights.Should().NotBeNull();
//            flights!.Should().ContainSingle();
//            flights![0].Id.Should().Be(_flightToSearch.Id.Value);
//        }

//        [Fact]
//        public async Task ShouldFilterFlightsByStatus()
//        {
//            // Arrange
//            var request = new FilterFlightsDto(
//                FlightNumber: null,
//                Destination: null,
//                DepartureDateFrom: null,
//                DepartureDateTo: null,
//                SeatsCount: null,
//                Status: _flightToSearch.Status);
//            // Act
//            var response = await Client.PostAsJsonAsync("/filter", request);
//            // Assert
//            response.IsSuccessStatusCode.Should().BeTrue();
//            var flights = await response.Content.ReadFromJsonAsync<List<FlightDto>>();
//            flights.Should().NotBeNull();
//            flights!.Should().ContainSingle();
//            flights![0].Id.Should().Be(_flightToSearch.Id.Value);
//        }
//    }
//}
