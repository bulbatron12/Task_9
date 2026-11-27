using System;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using Task9.Models;

namespace Task9
{
    public class ClinicContext : DbContext
    {
        public DbSet<Position> Positions => Set<Position>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<VisitType> VisitTypes => Set<VisitType>();
        public DbSet<Visit> Visits => Set<Visit>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySql(
                    "server=localhost;port=3306;database=isp-44_anufriev_va_zadanie_8;uid=root;pwd=isp-44_anufriev_va_zadanie_8;charset=utf8mb4;",
                    new MySqlServerVersion(new Version(8, 0, 30)),
                    mysqlOptions => mysqlOptions.EnableRetryOnFailure());
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(e =>
            {
                e.ToTable("users");
                e.HasOne(u => u.Position)
                 .WithMany(p => p.Users)
                 .HasForeignKey(u => u.PositionId);
            });

            modelBuilder.Entity<Visit>(e =>
            {
                e.ToTable("visits");
                e.HasOne(v => v.Patient)
                 .WithMany(p => p.Visits)
                 .HasForeignKey(v => v.PatientId);
                e.HasOne(v => v.Doctor)
                 .WithMany(d => d.Visits)
                 .HasForeignKey(v => v.DoctorId);
                e.HasOne(v => v.VisitType)
                 .WithMany(vt => vt.Visits)
                 .HasForeignKey(v => v.VisitTypeId);
            });
        }
    }
}
