using Domain.Planes;
using LanguageExt;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Interfaces.Repositories
{
    public interface IPlaneRepository
    {
        Task<Option<Plane>> GetById(PlaneId id, CancellationToken cancellationToken);
        Task<Option<Plane>> GetByRegistrationNumber(string registrationNumber, CancellationToken cancellationToken);
        Task<Plane> Add(Plane plane, CancellationToken cancellationToken);
        Task<Plane> Update(Plane plane, CancellationToken cancellationToken);
    }
}
