using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ClinicManagement.Core.Models;

namespace ClinicManagement.Data;

public class ClinicDbContext : DbContext
{
    public ClinicDbContext()
    {
    }

    public ClinicDbContext(DbContextOptions<ClinicDbContext> options)
        : base(options)
    {
    }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<MedicalEmployee> MedicalEmployees { get; set; }
    public DbSet<MedicalProcedure> MedicalProcedures { get; set; }
    public DbSet<Office> Offices { get; set; }
    public DbSet<WorkSchedule> WorkSchedules { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<AuthorizedPerson> AuthorizedPersons { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            @"Server=(localdb)\MSSQLLocalDB;Database=ClinicManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
        );
    }
}
