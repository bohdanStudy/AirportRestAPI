using Api.Dtos;
using Domain.Pilots;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Json;
using Tests.Common;
using Tests.Data.Pilots;

namespace Api.Tests.Integration.Pilots
{
    public class PilotsControllerTests : BaseIntegrationTest, IAsyncLifetime
    {
        private readonly Pilot _firstTestPilot;
        private readonly Pilot _secondTestPilot;

        public PilotsControllerTests(IntegrationTestWebFactory factory) : base(factory)
        {
            _firstTestPilot = PilotsTestData.FirstTestPilot();
            _secondTestPilot = PilotsTestData.SecondTestPilot();
        }

        public async Task InitializeAsync()
        {
            await Context.Pilots.AddAsync(_secondTestPilot);
            await Context.SaveChangesAsync();
            Context.ChangeTracker.Clear();
        }

        public async Task DisposeAsync()
        {
            Context.Pilots.RemoveRange(Context.Pilots);
            await Context.SaveChangesAsync();
            Context.ChangeTracker.Clear();
        }

        [Fact]
        public async Task ShouldCreatePilot()
        {
            // Arrange
            var request = new CreatePilotDto(_firstTestPilot.Name, _firstTestPilot.LicenseNumber);

            // Act
            var response = await Client.PostAsJsonAsync("pilots", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var responseDto = await response.Content.ReadFromJsonAsync<PilotDto>();
            responseDto.Should().NotBeNull();

            var pilotId = new PilotId(responseDto!.Id);
            var dbPilot = await Context.Pilots.FirstOrDefaultAsync(x => x.Id == pilotId);

            dbPilot.Should().NotBeNull();
            dbPilot!.Name.Should().Be(_firstTestPilot.Name);
            dbPilot.LicenseNumber.Should().Be(_firstTestPilot.LicenseNumber);
            dbPilot.UpdatedAt.Should().BeNull();
        }

        [Fact]
        public async Task ShouldNotCreatePilotBecauseLicenseNumberAlreadyTaken()
        {
            // Arrange
            // ім'я інше, збігається тільки номер ліцензії
            var request = new CreatePilotDto(_firstTestPilot.Name, _secondTestPilot.LicenseNumber);

            // Act
            var response = await Client.PostAsJsonAsync("pilots", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Conflict);

            var dbPilot = await Context.Pilots.SingleAsync(x => x.LicenseNumber == _secondTestPilot.LicenseNumber);
            dbPilot.Id.Should().Be(_secondTestPilot.Id);
            dbPilot.Name.Should().Be(_secondTestPilot.Name);
        }

        [Fact]
        public async Task ShouldNotCreatePilotBecauseNameIsEmpty()
        {
            // Arrange
            var request = new CreatePilotDto("", _firstTestPilot.LicenseNumber);

            // Act
            var response = await Client.PostAsJsonAsync("pilots", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
            problem.Should().NotBeNull();
            problem!.Errors.Should().ContainKey("Name");

            var pilotsCount = await Context.Pilots.CountAsync();
            pilotsCount.Should().Be(1);
        }

        [Fact]
        public async Task ShouldGetPilotById()
        {
            // Arrange
            var route = $"pilots/{_secondTestPilot.Id}";

            // Act
            var response = await Client.GetAsync(route);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseDto = await response.Content.ReadFromJsonAsync<PilotDto>();
            responseDto.Should().NotBeNull();
            responseDto!.Id.Should().Be(_secondTestPilot.Id.Value);
            responseDto.Name.Should().Be(_secondTestPilot.Name);
            responseDto.LicenseNumber.Should().Be(_secondTestPilot.LicenseNumber);
        }

        [Fact]
        public async Task ShouldNotGetPilotBecausePilotNotFound()
        {
            // Arrange
            var route = $"pilots/{Guid.NewGuid()}";

            // Act
            var response = await Client.GetAsync(route);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }
    }
}