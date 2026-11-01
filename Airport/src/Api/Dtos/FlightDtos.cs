using Domain.Flights;
using System.ComponentModel.DataAnnotations;

namespace Api.Dtos
{
    public record FlightDto(
        Guid Id,
        string FlightNumber,
        string Destination,
        DateTime DepartureTime,
        int SeatsCount,
        FlightStatus Status,
        DateTime CreatedAt)
    {
        public static FlightDto FromDomainModel(Flight flight)
            => new(
                flight.Id,
                flight.FlightNumber,
                flight.Destination,
                flight.DepartureTime,
                flight.SeatsCount,
                flight.Status,
                flight.CreatedAt);
    }

    public record CreateFlightDto(
        [Required, MaxLength(10)] string FlightNumber,
        [Required, MaxLength(255)] string Destination,
        [Required] DateTime DepartureTime,
        [Range(1, 1000)] int SeatsCount,
        [EnumDataType(typeof(FlightStatus))] FlightStatus Status);

    public record UpdateFlightDto(
        [Required, MaxLength(10)] string FlightNumber,
        [Required, MaxLength(255)] string Destination,
        [Required] DateTime DepartureTime,
        [Range(1, 1000)] int SeatsCount,
        [EnumDataType(typeof(FlightStatus))] FlightStatus Status);
}
