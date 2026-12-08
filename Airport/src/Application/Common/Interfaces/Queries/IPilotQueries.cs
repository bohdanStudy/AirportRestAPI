using Domain.Pilots;
using LanguageExt;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Interfaces.Queries
{
    public interface IPilotQueries
    {
        Task<IReadOnlyList<Pilot>> GetAll(CancellationToken cancellationToken);
        Task<Option<Pilot>> GetById(PilotId id, CancellationToken cancellationToken);
    }
}
