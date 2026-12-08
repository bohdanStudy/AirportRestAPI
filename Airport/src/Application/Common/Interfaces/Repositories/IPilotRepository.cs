using Domain.Pilots;
using LanguageExt;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Interfaces.Repositories
{
    public interface IPilotRepository
    {
        Task<Option<Pilot>> GetById(PilotId id, CancellationToken cancellationToken);
        Task<IReadOnlyList<Pilot>> GetByIds(IReadOnlyList<PilotId> ids, CancellationToken cancellationToken);
        Task<Option<Pilot>> GetByLicenseNumber(string licenseNumber, CancellationToken cancellationToken);
        Task<Pilot> Add(Pilot pilot, CancellationToken cancellationToken);
        Task<Pilot> Update(Pilot pilot, CancellationToken cancellationToken);
    }
}
