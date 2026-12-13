using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Planes;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Repositories
{
    public class PlaneRepository : IPlaneRepository, IPlaneQueries
    {
        private readonly ApplicationDbContext _dbContext;

        public PlaneRepository(ApplicationDbContext context)
        {
            _dbContext = context;
        }

        public async Task<Plane> Add(Plane plane, CancellationToken cancellationToken)
        {
            await _dbContext.Planes.AddAsync(plane, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return plane;
        }

        public async Task<IReadOnlyList<Plane>> GetAll(CancellationToken cancellationToken)
        {
            return await _dbContext.Planes.ToListAsync(cancellationToken);
        }

        public async Task<Option<Plane>> GetById(PlaneId id, CancellationToken cancellationToken)
        {
            var plane = await _dbContext.Planes
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            return plane ?? Option<Plane>.None;
        }

        public async Task<Option<Plane>> GetByRegistrationNumber(string registrationNumber, CancellationToken cancellationToken)
        {
            var plane = await _dbContext.Planes
                .FirstOrDefaultAsync(x => x.RegistrationNumber == registrationNumber, cancellationToken);

            return plane ?? Option<Plane>.None;
        }

        public async Task<Plane> Update(Plane plane, CancellationToken cancellationToken)
        {
            _dbContext.Planes.Update(plane);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return plane;
        }
    }
}
