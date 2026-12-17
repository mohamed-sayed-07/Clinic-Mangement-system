using Clinic_Mangement_system.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Clinic_Mangement_system.Contexts
{
    public class ClinicDbContext:DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options) 
        { 

        }
        public DbSet<Clinics> Clinics { get; set; }
        public DbSet<Doctors> Doctors { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
