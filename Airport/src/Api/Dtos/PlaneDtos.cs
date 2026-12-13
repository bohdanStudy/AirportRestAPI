using Domain.Planes;

namespace Api.Dtos
{
    public record PlaneDto(
        Guid Id,
        string Model,
        string RegistrationNumber,
        int YearOfManufacture,
        int Capacity,
        string Brand,
        DateTime CreatedAt,
        DateTime? UpdatedAt)
    {
        public static PlaneDto FromDomainModel(Plane plane)
            => new(
                plane.Id.Value,
                plane.Model,
                plane.RegistrationNumber,
                plane.YearOfManufacture,
                plane.Capacity,
                plane.Brand,
                plane.CreatedAt,
                plane.UpdatedAt);
    }

    public record CreatePlaneDto(
        string Model,
        string RegistrationNumber,
        int YearOfManufacture,
        int Capacity,
        string Brand);

    public record UpdatePlaneDto(
        string Model,
        int YearOfManufacture,
        int Capacity,
        string Brand);
}
