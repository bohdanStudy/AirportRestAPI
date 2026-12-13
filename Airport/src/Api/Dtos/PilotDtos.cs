using Domain.Pilots;

namespace Api.Dtos
{
    public record PilotDto(
        Guid Id,
        string Name,
        string LicenseNumber,
        DateTime CreatedAt,
        DateTime? UpdatedAt)
    {
        public static PilotDto FromDomainModel(Pilot pilot)
            => new(
                pilot.Id.Value,
                pilot.Name,
                pilot.LicenseNumber,
                pilot.CreatedAt,
                pilot.UpdatedAt);
    }

    public record CreatePilotDto(
        string Name,
        string LicenseNumber);

    public record UpdatePilotDto(
        string Name,
        string LicenseNumber);
}
