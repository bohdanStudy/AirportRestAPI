using Domain.Flights;

namespace Api.Dtos
{
    public record FlightAttributesDto(
        string? Gate,
        string? Terminal,
        string? BaggageBelt,
        int? DelayMinutes,
        DateTime? BoardingTime)
    {
        public static FlightAttributesDto FromDomainModel(FlightAttributes attributes)
            => new(
                attributes.Gate,
                attributes.Terminal,
                attributes.BaggageBelt,
                attributes.DelayMinutes,
                attributes.BoardingTime);

        public FlightAttributes ToDomainModel()
            => new(Gate, Terminal, BaggageBelt, DelayMinutes, BoardingTime);
    }

    public record FlightDto(
        Guid Id,
        string FlightNumber,
        string Origin,
        string Destination,
        string? Description,
        DateTime DepartureTime,
        DateTime ArrivalTime,
        string Status,
        Guid PlaneId,
        List<PilotDto> Pilots,
        FlightAttributesDto Attributes,
        DateTime CreatedAt,
        DateTime? UpdatedAt)
    {
        public static FlightDto FromDomainModel(Flight flight)
            => new(
                flight.Id.Value,
                flight.FlightNumber,
                flight.Origin,
                flight.Destination,
                flight.Description,
                flight.DepartureTime,
                flight.ArrivalTime,
                flight.Status.Value,
                flight.PlaneId.Value,
                flight.Pilots.Select(fp => PilotDto.FromDomainModel(fp.Pilot!)).ToList(),
                FlightAttributesDto.FromDomainModel(flight.Attributes),
                flight.CreatedAt,
                flight.UpdatedAt);
    }

    public record FilterFlightsDto(
        string? FlightNumber,
        string? Origin,
        string? Destination,
        DateTime? DepartureDateFrom,
        DateTime? DepartureDateTo,
        DateTime? ArrivalDateFrom,
        DateTime? ArrivalDateTo,
        string? Status);

    public record CreateFlightDto(
        string FlightNumber,
        string Origin,
        string Destination,
        string? Description,
        DateTime DepartureTime,
        DateTime ArrivalTime,
        string Status,
        Guid PlaneId,
        List<Guid> PilotIds,
        FlightAttributesDto? Attributes);

    public record UpdateFlightDto(
        string FlightNumber,
        string Origin,
        string Destination,
        string? Description,
        DateTime DepartureTime,
        DateTime ArrivalTime,
        string Status,
        Guid PlaneId,
        List<Guid> PilotIds,
        FlightAttributesDto? Attributes);

    public record FlightAttachmentDto(
        Guid Id,
        Guid FlightId,
        string OriginalName,
        string FilePath,
        DateTime CreatedAt)
    {
        public static FlightAttachmentDto FromDomainModel(FlightAttachment attachment)
            => new(
                attachment.Id.Value,
                attachment.FlightId.Value,
                attachment.OriginalName,
                attachment.FilePath,
                attachment.CreatedAt);
    }
}