using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Pilots;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Repositories
{
    public class PilotRepository : IPilotRepository, IPilotQueries
    {
        private readonly ApplicationDbContext _dbContext;

        public PilotRepository(ApplicationDbContext context)
        {
            _dbContext = context;
        }
        public async Task<Pilot> Add(Pilot pilot, CancellationToken cancellationToken)
        {
            await _dbContext.Pilots.AddAsync(pilot, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return pilot;
        }

        public async Task<IReadOnlyList<Pilot>> GetAll(CancellationToken cancellationToken)
        {
            return await _dbContext.Pilots.ToListAsync(cancellationToken);
        }

        public async Task<Option<Pilot>> GetById(PilotId id, CancellationToken cancellationToken)
        {
            var pilot = await _dbContext.Pilots.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            return pilot ?? Option<Pilot>.None;
        }

        public async Task<IReadOnlyList<Pilot>> GetByIds(IReadOnlyList<PilotId> ids, CancellationToken cancellationToken)
        {
            return await _dbContext.Pilots.Where(p => ids.Contains(p.Id)).ToListAsync(cancellationToken);
        }

        public async Task<Option<Pilot>> GetByLicenseNumber(string licenseNumber, CancellationToken cancellationToken)
        {
            var pilot = await _dbContext.Pilots.FirstOrDefaultAsync(p => p.LicenseNumber == licenseNumber, cancellationToken);

            return pilot ?? Option<Pilot>.None;
        }

        public async Task<Pilot> Update(Pilot pilot, CancellationToken cancellationToken)
        {
            _dbContext.Pilots.Update(pilot);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return pilot;
        }
    }
}
