using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using up1.models;

namespace up1.data
{
    class AppDbContex : DbContext
    {
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Program> Programs { get; set; }
        public DbSet<Rehabilitation> Rehabilitations { get; set; }
        public DbSet<Scale> Scales { get; set; }
        public DbSet<Assessment> Assessments { get; set; }
        public DbSet<EfficiencySummary> EfficiencySummaries { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"server=DESKTOP-O5GOBAQ\SQLEXPRESS;Database=test;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Rehabilitation>()
            .HasOne(r => r.Program)
            .WithMany()
            .HasForeignKey(r => r.ProgramId);

            modelBuilder.Entity<Rehabilitation>()
                .HasOne(r => r.Patient)
                .WithMany()
                .HasForeignKey(r => r.PatientId);

            modelBuilder.Entity<Rehabilitation>()
                .HasOne(r => r.Doctor)
                .WithMany()
                .HasForeignKey(r => r.DoctorId);

            modelBuilder.Entity<Assessment>()
                .HasOne(a => a.Rehabilitation)
                .WithMany()
                .HasForeignKey(a => a.RehabilitationId);

            modelBuilder.Entity<Assessment>()
                .HasOne(a => a.Scale)
                .WithMany()
                .HasForeignKey(a => a.ScaleId);

            modelBuilder.Entity<EfficiencySummary>()
            .HasOne(e => e.Program)
            .WithMany()
            .HasForeignKey(e => e.ProgramId);

            modelBuilder.Entity<EfficiencySummary>()
                .HasOne(e => e.Scale)
                .WithMany()
                .HasForeignKey(e => e.ScaleId);
        }
    }
}
