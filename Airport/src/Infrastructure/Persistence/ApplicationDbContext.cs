using Domain.Flights;
using Domain.Pilots;
using Domain.Planes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Flight> Flights { get; init; }
        public DbSet<FlightAttachment> FlightAttachments { get; init; }
        public DbSet<FlightPilot> FlightPilots { get; init; }
        public DbSet<Pilot> Pilots { get; init; }
        public DbSet<Plane> Planes { get; init; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }
    }
}
