using Api.Dtos;
using Domain.Planes;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Json;
using Tests.Common;
using Tests.Data.Planes;

namespace Api.Tests.Integration.Planes
{
    public class PlanesControllerTests : BaseIntegrationTest, IAsyncLifetime
    {
        private readonly Plane _firstTestPlane;
        private readonly Plane _secondTestPlane;

        public PlanesControllerTests(IntegrationTestWebFactory factory) : base(factory)
        {
            _firstTestPlane = PlanesTestData.FirstTestPlane();
            _secondTestPlane = PlanesTestData.SecondTestPlane();
        }

        public async Task InitializeAsync()
        {
            await Context.Planes.AddAsync(_secondTestPlane);
            await Context.SaveChangesAsync();
            Context.ChangeTracker.Clear();
        }

        public async Task DisposeAsync()
        {
            Context.Planes.RemoveRange(Context.Planes);
            await Context.SaveChangesAsync();
            Context.ChangeTracker.Clear();
        }

        [Fact]
        public async Task ShouldCreatePlane()
        {
            // Arrange
            var request = new CreatePlaneDto(
                _firstTestPlane.Model,
                _firstTestPlane.RegistrationNumber,
                _firstTestPlane.YearOfManufacture,
                _firstTestPlane.Capacity,
                _firstTestPlane.Brand);

            // Act
            var response = await Client.PostAsJsonAsync("planes", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var responseDto = await response.Content.ReadFromJsonAsync<PlaneDto>();
            responseDto.Should().NotBeNull();

            var planeId = new PlaneId(responseDto!.Id);
            var dbPlane = await Context.Planes.FirstOrDefaultAsync(x => x.Id == planeId);

            dbPlane.Should().NotBeNull();
            dbPlane!.Model.Should().Be(_firstTestPlane.Model);
            dbPlane.RegistrationNumber.Should().Be(_firstTestPlane.RegistrationNumber);
            dbPlane.YearOfManufacture.Should().Be(_firstTestPlane.YearOfManufacture);
            dbPlane.Capacity.Should().Be(_firstTestPlane.Capacity);
            dbPlane.Brand.Should().Be(_firstTestPlane.Brand);
        }

        [Fact]
        public async Task ShouldNotCreatePlaneBecauseRegistrationNumberAlreadyTaken()
        {
            // Arrange
            var request = new CreatePlaneDto(
                _firstTestPlane.Model,
                _secondTestPlane.RegistrationNumber,
                _firstTestPlane.YearOfManufacture,
                _firstTestPlane.Capacity,
                _firstTestPlane.Brand);

            // Act
            var response = await Client.PostAsJsonAsync("planes", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Conflict);

            var dbPlane = await Context.Planes.SingleAsync(
                x => x.RegistrationNumber == _secondTestPlane.RegistrationNumber);
            dbPlane.Id.Should().Be(_secondTestPlane.Id);
            dbPlane.Model.Should().Be(_secondTestPlane.Model);
        }

        [Fact]
        public async Task ShouldNotGetPlaneBecausePlaneNotFound()
        {
            // Arrange
            var route = $"planes/{Guid.NewGuid()}";

            // Act
            var response = await Client.GetAsync(route);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }
    }
}