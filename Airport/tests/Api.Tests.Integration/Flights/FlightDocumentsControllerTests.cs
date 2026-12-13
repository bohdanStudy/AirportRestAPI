using Api.Dtos;
using Domain.Flights;
using Domain.Planes;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Json;
using Tests.Common;
using Tests.Data.Flights;
using Tests.Data.Planes;

namespace Api.Tests.Integration.Flights
{
    public class FlightDocumentsControllerTests : BaseIntegrationTest, IAsyncLifetime
    {
        private readonly Plane _firstTestPlane;
        private readonly Flight _firstTestFlight;

        public FlightDocumentsControllerTests(IntegrationTestWebFactory factory) : base(factory)
        {
            _firstTestPlane = PlanesTestData.FirstTestPlane();
            _firstTestFlight = FlightsTestData.FirstTestFlight(_firstTestPlane.Id);
        }

        public async Task InitializeAsync()
        {
            await Context.Planes.AddAsync(_firstTestPlane);
            await Context.Flights.AddAsync(_firstTestFlight);
            await Context.SaveChangesAsync();
            Context.ChangeTracker.Clear();
        }

        public async Task DisposeAsync()
        {
            Context.Flights.RemoveRange(Context.Flights);
            await Context.SaveChangesAsync();

            Context.Planes.RemoveRange(Context.Planes);
            await Context.SaveChangesAsync();
            Context.ChangeTracker.Clear();
        }

        [Fact]
        public async Task ShouldUploadDocument()
        {
            // Arrange
            var fileContent = new ByteArrayContent(new byte[] { 1, 2, 3 });
            var form = new MultipartFormDataContent();
            form.Add(fileContent, "file", "boarding-pass.png");

            // Act
            var response = await Client.PostAsync($"flights/{_firstTestFlight.Id}/documents", form);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseDto = await response.Content.ReadFromJsonAsync<FlightAttachmentDto>();
            responseDto.Should().NotBeNull();
            responseDto!.FilePath.Should().Be($"{_firstTestFlight.Id}/{responseDto.Id}.png");

            var attachmentId = new FlightAttachmentId(responseDto.Id);
            var dbAttachment = await Context.FlightAttachments.FirstOrDefaultAsync(x => x.Id == attachmentId);

            dbAttachment.Should().NotBeNull();
            dbAttachment!.FlightId.Should().Be(_firstTestFlight.Id);
            dbAttachment.OriginalName.Should().Be("boarding-pass.png");
        }

        [Fact]
        public async Task ShouldNotUploadDocumentBecauseFlightNotFound()
        {
            // Arrange
            var unknownFlightId = Guid.NewGuid();
            var fileContent = new ByteArrayContent(new byte[] { 1, 2, 3 });
            var form = new MultipartFormDataContent();
            form.Add(fileContent, "file", "boarding-pass.png");

            // Act
            var response = await Client.PostAsync($"flights/{unknownFlightId}/documents", form);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var message = await response.Content.ReadAsStringAsync();
            message.Should().Contain(unknownFlightId.ToString());

            var attachmentsCount = await Context.FlightAttachments.CountAsync();
            attachmentsCount.Should().Be(0);
        }
    }
}