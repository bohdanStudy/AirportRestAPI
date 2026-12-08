using Domain.Planes;
using LanguageExt;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Interfaces.Queries
{
    public interface IPlaneQueries
    {
        Task<Option<Plane>> GetById(PlaneId id, CancellationToken cancellationToken);
        Task<IReadOnlyList<Plane>> GetAll(CancellationToken cancellationToken);
    }
}
