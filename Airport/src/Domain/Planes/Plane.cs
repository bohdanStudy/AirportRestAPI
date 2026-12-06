using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Planes
{
    public class Plane
    {
        public PlaneId Id { get; }
        public string Model { get; private set; }
        public string RegistrationNumber { get; private set; }
        public int YearOfManufacture { get; private set; }
        public int Capacity { get; private set; }
        public string Brand { get; private set; }
        public DateTime? UpdatedAt { get; private set; }
        public DateTime CreatedAt { get; }

        private Plane(
            PlaneId id, string model, string registrationNumber, int yearOfManufacture,
            int capacity, string brand, DateTime? updatedAt, DateTime createdAt)
        {
            Id = id;
            Model = model;
            RegistrationNumber = registrationNumber;
            YearOfManufacture = yearOfManufacture;
            Capacity = capacity;
            Brand = brand;
            UpdatedAt = updatedAt;
            CreatedAt = createdAt;
        }

        public static Plane New(PlaneId id, string model, string registrationNumber,
            int yearOfManufacture, int capacity, string brand)
            => new(id, model, registrationNumber,
                yearOfManufacture, capacity, brand, null, DateTime.UtcNow);

        public void UpdateDetails(string model, int yearOfManufacture, int capacity, string brand)
        {
            Model = model;
            YearOfManufacture = yearOfManufacture;
            Capacity = capacity;
            Brand = brand;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
