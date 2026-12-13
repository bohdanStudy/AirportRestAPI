using Api.Dtos;
using Domain.Flights;
using Domain.Pilots;
using Domain.Planes;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Json;
using Tests.Common;
using Tests.Data.Flights;
using Tests.Data.Pilots;
using Tests.Data.Planes;

namespace Api.Tests.Integration.Flights
{
    public class FlightsControllerTests : BaseIntegrationTest, IAsyncLifetime
    {
        private readonly Plane _firstTestPlane;
        private readonly Plane _secondTestPlane;
        private readonly Pilot _firstTestPilot;
        private readonly Pilot _secondTestPilot;
        private readonly Pilot _thirdTestPilot;
        private readonly Flight _firstTestFlight;
        private readonly Flight _secondTestFlight;
        private readonly Flight _thirdTestFlight;

        public FlightsControllerTests(IntegrationTestWebFactory factory) : base(factory)
        {
            _firstTestPlane = PlanesTestData.FirstTestPlane();
            _secondTestPlane = PlanesTestData.SecondTestPlane();
            _firstTestPilot = PilotsTestData.FirstTestPilot();
            _secondTestPilot = PilotsTestData.SecondTestPilot();
            _thirdTestPilot = PilotsTestData.ThirdTestPilot();
            _firstTestFlight = FlightsTestData.FirstTestFlight(_secondTestPlane.Id);
            _secondTestFlight = FlightsTestData.SecondTestFlight(_secondTestPlane.Id);
            _thirdTestFlight = FlightsTestData.ThirdTestFlight(_firstTestPlane.Id);
        }

        public async Task InitializeAsync()
        {
            await Context.Planes.AddAsync(_firstTestPlane);
            await Context.Planes.AddAsync(_secondTestPlane);
            await Context.Pilots.AddAsync(_firstTestPilot);
            await Context.Pilots.AddAsync(_secondTestPilot);
            await Context.Pilots.AddAsync(_thirdTestPilot);

            _secondTestFlight.SetPilots(new List<PilotId> { _firstTestPilot.Id, _secondTestPilot.Id });
            await Context.Flights.AddAsync(_secondTestFlight);

            await Context.SaveChangesAsync();
            Context.ChangeTracker.Clear();
            EmailSendingService.SentEmails.Clear();
        }

        public async Task DisposeAsync()
        {
            // спочатку рейси: пілотів і літаки, на які є посилання, база не видалить
            Context.Flights.RemoveRange(Context.Flights);
            await Context.SaveChangesAsync();

            Context.Pilots.RemoveRange(Context.Pilots);
            Context.Planes.RemoveRange(Context.Planes);
            await Context.SaveChangesAsync();
            Context.ChangeTracker.Clear();
        }

        [Fact]
        public async Task ShouldGetFlightsWithAssignedPilots()
        {
            // Act
            var response = await Client.GetAsync("flights");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var flights = await response.Content.ReadFromJsonAsync<List<FlightDto>>();
            flights.Should().ContainSingle();
            flights![0].Id.Should().Be(_secondTestFlight.Id.Value);
            flights[0].Pilots.Select(x => x.Id).Should().BeEquivalentTo(
                new List<Guid> { _firstTestPilot.Id.Value, _secondTestPilot.Id.Value });
        }

        [Fact]
        public async Task ShouldCreateFlight()
        {
            // Arrange
            var request = new CreateFlightDto(
                FlightNumber: _firstTestFlight.FlightNumber,
                Origin: _firstTestFlight.Origin,
                Destination: _firstTestFlight.Destination,
                Description: _firstTestFlight.Description,
                DepartureTime: _firstTestFlight.DepartureTime,
                ArrivalTime: _firstTestFlight.ArrivalTime,
                Status: _firstTestFlight.Status.Value,
                PlaneId: _secondTestPlane.Id.Value,
                PilotIds: new List<Guid> { _firstTestPilot.Id.Value, _thirdTestPilot.Id.Value },
                Attributes: FlightAttributesDto.FromDomainModel(_firstTestFlight.Attributes));

            // Act
            var response = await Client.PostAsJsonAsync("flights", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var responseDto = await response.Content.ReadFromJsonAsync<FlightDto>();
            responseDto.Should().NotBeNull();

            var flightId = new FlightId(responseDto!.Id);
            var dbFlight = await Context.Flights
                .Include(x => x.Pilots)
                .FirstOrDefaultAsync(x => x.Id == flightId);

            dbFlight.Should().NotBeNull();
            dbFlight!.FlightNumber.Should().Be(_firstTestFlight.FlightNumber);
            dbFlight.Origin.Should().Be(_firstTestFlight.Origin);
            dbFlight.Destination.Should().Be(_firstTestFlight.Destination);
            dbFlight.Description.Should().Be(_firstTestFlight.Description);
            dbFlight.DepartureTime.Should().Be(_firstTestFlight.DepartureTime);
            dbFlight.ArrivalTime.Should().Be(_firstTestFlight.ArrivalTime);
            dbFlight.Status.Value.Should().Be(_firstTestFlight.Status.Value);
            dbFlight.PlaneId.Should().Be(_secondTestPlane.Id);
            dbFlight.Attributes.Should().Be(_firstTestFlight.Attributes);
            dbFlight.UpdatedAt.Should().BeNull();
            dbFlight.Pilots.Select(x => x.PilotId).Should().BeEquivalentTo(
                new List<PilotId> { _firstTestPilot.Id, _thirdTestPilot.Id });
        }

        [Fact]
        public async Task ShouldSendNotificationWhenFlightCreated()
        {
            // Arrange
            var request = new CreateFlightDto(
                FlightNumber: _firstTestFlight.FlightNumber,
                Origin: _firstTestFlight.Origin,
                Destination: _firstTestFlight.Destination,
                Description: _firstTestFlight.Description,
                DepartureTime: _firstTestFlight.DepartureTime,
                ArrivalTime: _firstTestFlight.ArrivalTime,
                Status: _firstTestFlight.Status.Value,
                PlaneId: _secondTestPlane.Id.Value,
                PilotIds: new List<Guid> { _firstTestPilot.Id.Value },
                Attributes: null);

            // Act
            var response = await Client.PostAsJsonAsync("flights", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            EmailSendingService.SentEmails.Should().ContainSingle()
                .Which.Subject.Should().Contain(_firstTestFlight.FlightNumber);
        }

        [Fact]
        public async Task ShouldNotCreateFlightBecausePilotNotFound()
        {
            // Arrange
            var unknownPilotId = Guid.NewGuid();
            var request = new CreateFlightDto(
                FlightNumber: _firstTestFlight.FlightNumber,
                Origin: _firstTestFlight.Origin,
                Destination: _firstTestFlight.Destination,
                Description: _firstTestFlight.Description,
                DepartureTime: _firstTestFlight.DepartureTime,
                ArrivalTime: _firstTestFlight.ArrivalTime,
                Status: _firstTestFlight.Status.Value,
                PlaneId: _secondTestPlane.Id.Value,
                PilotIds: new List<Guid> { _firstTestPilot.Id.Value, unknownPilotId },
                Attributes: null);

            // Act
            var response = await Client.PostAsJsonAsync("flights", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var message = await response.Content.ReadAsStringAsync();
            message.Should().Contain(unknownPilotId.ToString());

            var flightsCount = await Context.Flights.CountAsync();
            flightsCount.Should().Be(1);
            EmailSendingService.SentEmails.Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldNotCreateFlightBecausePlaneNotFound()
        {
            // Arrange
            var unknownPlaneId = Guid.NewGuid();
            var request = new CreateFlightDto(
                FlightNumber: _firstTestFlight.FlightNumber,
                Origin: _firstTestFlight.Origin,
                Destination: _firstTestFlight.Destination,
                Description: _firstTestFlight.Description,
                DepartureTime: _firstTestFlight.DepartureTime,
                ArrivalTime: _firstTestFlight.ArrivalTime,
                Status: _firstTestFlight.Status.Value,
                PlaneId: unknownPlaneId,
                PilotIds: new List<Guid> { _firstTestPilot.Id.Value },
                Attributes: null);

            // Act
            var response = await Client.PostAsJsonAsync("flights", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var message = await response.Content.ReadAsStringAsync();
            message.Should().Contain(unknownPlaneId.ToString());

            var flightsCount = await Context.Flights.CountAsync();
            flightsCount.Should().Be(1);
        }

        [Fact]
        public async Task ShouldNotCreateFlightBecauseFlightNumberAlreadyTaken()
        {
            // Arrange
            // той самий номер, але малими літерами
            var request = new CreateFlightDto(
                FlightNumber: _secondTestFlight.FlightNumber.ToLower(),
                Origin: _firstTestFlight.Origin,
                Destination: _firstTestFlight.Destination,
                Description: _firstTestFlight.Description,
                DepartureTime: _firstTestFlight.DepartureTime,
                ArrivalTime: _firstTestFlight.ArrivalTime,
                Status: _firstTestFlight.Status.Value,
                PlaneId: _secondTestPlane.Id.Value,
                PilotIds: new List<Guid> { _firstTestPilot.Id.Value },
                Attributes: null);

            // Act
            var response = await Client.PostAsJsonAsync("flights", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Conflict);

            var dbFlight = await Context.Flights.SingleAsync();
            dbFlight.Id.Should().Be(_secondTestFlight.Id);
            dbFlight.Origin.Should().Be(_secondTestFlight.Origin);
        }

        [Fact]
        public async Task ShouldNotCreateFlightBecauseFlightNumberIsTooShort()
        {
            // Arrange
            var request = new CreateFlightDto(
                FlightNumber: "AB",
                Origin: _firstTestFlight.Origin,
                Destination: _firstTestFlight.Destination,
                Description: _firstTestFlight.Description,
                DepartureTime: _firstTestFlight.DepartureTime,
                ArrivalTime: _firstTestFlight.ArrivalTime,
                Status: _firstTestFlight.Status.Value,
                PlaneId: _secondTestPlane.Id.Value,
                PilotIds: new List<Guid> { _firstTestPilot.Id.Value },
                Attributes: null);

            // Act
            var response = await Client.PostAsJsonAsync("flights", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
            problem.Should().NotBeNull();
            problem!.Errors.Should().ContainKey("FlightNumber");

            var flightsCount = await Context.Flights.CountAsync();
            flightsCount.Should().Be(1);
        }

        [Fact]
        public async Task ShouldUpdateFlight()
        {
            // Arrange
            // було: пілоти 1 і 2; стане: 2 і 3
            var request = new UpdateFlightDto(
                FlightNumber: _thirdTestFlight.FlightNumber,
                Origin: _thirdTestFlight.Origin,
                Destination: _thirdTestFlight.Destination,
                Description: _thirdTestFlight.Description,
                DepartureTime: _thirdTestFlight.DepartureTime,
                ArrivalTime: _thirdTestFlight.ArrivalTime,
                Status: _thirdTestFlight.Status.Value,
                PlaneId: _firstTestPlane.Id.Value,
                PilotIds: new List<Guid> { _secondTestPilot.Id.Value, _thirdTestPilot.Id.Value },
                Attributes: FlightAttributesDto.FromDomainModel(_thirdTestFlight.Attributes));

            // Act
            var response = await Client.PutAsJsonAsync($"flights/{_secondTestFlight.Id}", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseDto = await response.Content.ReadFromJsonAsync<FlightDto>();
            responseDto.Should().NotBeNull();
            responseDto!.Pilots.Select(x => x.Id).Should().BeEquivalentTo(
                new List<Guid> { _secondTestPilot.Id.Value, _thirdTestPilot.Id.Value });

            var dbFlight = await Context.Flights
                .Include(x => x.Pilots)
                .FirstOrDefaultAsync(x => x.Id == _secondTestFlight.Id);

            dbFlight.Should().NotBeNull();
            dbFlight!.FlightNumber.Should().Be(_thirdTestFlight.FlightNumber);
            dbFlight.Origin.Should().Be(_thirdTestFlight.Origin);
            dbFlight.Destination.Should().Be(_thirdTestFlight.Destination);
            dbFlight.Description.Should().Be(_thirdTestFlight.Description);
            dbFlight.DepartureTime.Should().Be(_thirdTestFlight.DepartureTime);
            dbFlight.ArrivalTime.Should().Be(_thirdTestFlight.ArrivalTime);
            dbFlight.Status.Value.Should().Be(_thirdTestFlight.Status.Value);
            dbFlight.PlaneId.Should().Be(_firstTestPlane.Id);
            dbFlight.Attributes.Should().Be(_thirdTestFlight.Attributes);
            dbFlight.UpdatedAt.Should().NotBeNull();
            dbFlight.Pilots.Select(x => x.PilotId).Should().BeEquivalentTo(
                new List<PilotId> { _secondTestPilot.Id, _thirdTestPilot.Id });

            // прибирається тільки зв'язок, сам пілот лишається
            var pilotsCount = await Context.Pilots.CountAsync();
            pilotsCount.Should().Be(3);
        }

        [Fact]
        public async Task ShouldNotUpdateFlightBecausePilotNotFound()
        {
            // Arrange
            var unknownPilotId = Guid.NewGuid();
            var request = new UpdateFlightDto(
                FlightNumber: _thirdTestFlight.FlightNumber,
                Origin: _thirdTestFlight.Origin,
                Destination: _thirdTestFlight.Destination,
                Description: _thirdTestFlight.Description,
                DepartureTime: _thirdTestFlight.DepartureTime,
                ArrivalTime: _thirdTestFlight.ArrivalTime,
                Status: _thirdTestFlight.Status.Value,
                PlaneId: _firstTestPlane.Id.Value,
                PilotIds: new List<Guid> { _thirdTestPilot.Id.Value, unknownPilotId },
                Attributes: null);

            // Act
            var response = await Client.PutAsJsonAsync($"flights/{_secondTestFlight.Id}", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var message = await response.Content.ReadAsStringAsync();
            message.Should().Contain(unknownPilotId.ToString());

            var dbFlight = await Context.Flights
                .Include(x => x.Pilots)
                .SingleAsync(x => x.Id == _secondTestFlight.Id);

            dbFlight.FlightNumber.Should().Be(_secondTestFlight.FlightNumber);
            dbFlight.Pilots.Select(x => x.PilotId).Should().BeEquivalentTo(
                new List<PilotId> { _firstTestPilot.Id, _secondTestPilot.Id });
        }

        [Fact]
        public async Task ShouldNotUpdateFlightBecauseFlightNotFound()
        {
            // Arrange
            var unknownFlightId = Guid.NewGuid();
            var request = new UpdateFlightDto(
                FlightNumber: _thirdTestFlight.FlightNumber,
                Origin: _thirdTestFlight.Origin,
                Destination: _thirdTestFlight.Destination,
                Description: _thirdTestFlight.Description,
                DepartureTime: _thirdTestFlight.DepartureTime,
                ArrivalTime: _thirdTestFlight.ArrivalTime,
                Status: _thirdTestFlight.Status.Value,
                PlaneId: _firstTestPlane.Id.Value,
                PilotIds: new List<Guid> { _thirdTestPilot.Id.Value },
                Attributes: null);

            // Act
            var response = await Client.PutAsJsonAsync($"flights/{unknownFlightId}", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var message = await response.Content.ReadAsStringAsync();
            message.Should().Contain(unknownFlightId.ToString());
        }

        [Fact]
        public async Task ShouldNotUpdateFlightBecauseFlightNumberAlreadyTaken()
        {
            // Arrange
            _thirdTestFlight.SetPilots(new List<PilotId> { _thirdTestPilot.Id });
            await Context.Flights.AddAsync(_thirdTestFlight);
            await Context.SaveChangesAsync();
            Context.ChangeTracker.Clear();

            var request = new UpdateFlightDto(
                FlightNumber: _thirdTestFlight.FlightNumber,
                Origin: _secondTestFlight.Origin,
                Destination: _secondTestFlight.Destination,
                Description: _secondTestFlight.Description,
                DepartureTime: _secondTestFlight.DepartureTime,
                ArrivalTime: _secondTestFlight.ArrivalTime,
                Status: _secondTestFlight.Status.Value,
                PlaneId: _secondTestPlane.Id.Value,
                PilotIds: new List<Guid> { _firstTestPilot.Id.Value },
                Attributes: null);

            // Act
            var response = await Client.PutAsJsonAsync($"flights/{_secondTestFlight.Id}", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Conflict);

            var dbFlight = await Context.Flights.SingleAsync(x => x.Id == _secondTestFlight.Id);
            dbFlight.FlightNumber.Should().Be(_secondTestFlight.FlightNumber);
        }

        [Fact]
        public async Task ShouldDeleteFlight()
        {
            // Arrange
            var attachment = FlightAttachmentsTestData.FirstTestAttachment(_secondTestFlight.Id);
            await Context.FlightAttachments.AddAsync(attachment);
            await Context.SaveChangesAsync();
            Context.ChangeTracker.Clear();

            // Act
            var response = await Client.DeleteAsync($"flights/{_secondTestFlight.Id}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var flightsCount = await Context.Flights.CountAsync();
            flightsCount.Should().Be(0);

            var linksCount = await Context.FlightPilots.CountAsync();
            linksCount.Should().Be(0);

            var attachmentsCount = await Context.FlightAttachments.CountAsync();
            attachmentsCount.Should().Be(0);

            var pilotsCount = await Context.Pilots.CountAsync();
            pilotsCount.Should().Be(3);
        }

        [Fact]
        public async Task ShouldNotDeleteFlightBecauseFlightNotFound()
        {
            // Arrange
            var unknownFlightId = Guid.NewGuid();

            // Act
            var response = await Client.DeleteAsync($"flights/{unknownFlightId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var message = await response.Content.ReadAsStringAsync();
            message.Should().Contain(unknownFlightId.ToString());

            var flightsCount = await Context.Flights.CountAsync();
            flightsCount.Should().Be(1);
        }
    }
}