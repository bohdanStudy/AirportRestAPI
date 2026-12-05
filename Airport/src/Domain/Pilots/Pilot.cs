using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Pilots
{
    public class Pilot
    {
        public PilotId Id { get; }
        public string Name { get; private set; }
        public string LicenseNumber { get; private set; }
        public DateTime? UpdatedAt { get; private set; }
        public DateTime CreatedAt { get; }

        private Pilot(PilotId id, string name, string licenseNumber, DateTime? updatedAt, DateTime createdAt)
        {
            Id = id;
            Name = name;
            LicenseNumber = licenseNumber;
            UpdatedAt = updatedAt;
            CreatedAt = createdAt;
        }

        public static Pilot New(PilotId id, string name, string licenseNumber)
            => new(id, name, licenseNumber, null, DateTime.UtcNow);

        public void UpdateDetails(string name, string licenseNumber)
        {
            Name = name;
            LicenseNumber = licenseNumber;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
