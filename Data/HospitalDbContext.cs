using HospitalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Data
{
    public class HospitalDbContext : DbContext
    {
        public HospitalDbContext(DbContextOptions<HospitalDbContext> options)
            : base(options) { }

        public DbSet<Ward> Wards => Set<Ward>();
        public DbSet<BedType> BedTypes => Set<BedType>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Bed> Beds => Set<Bed>();
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Admission> Admissions => Set<Admission>();
        public DbSet<BedAssignment> BedAssignments => Set<BedAssignment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Patient>()
                .Property(p => p.Pesel)
                .IsFixedLength()
                .HasMaxLength(11);

            modelBuilder.Entity<Admission>()
                .Property(a => a.PatientPesel)
                .IsFixedLength()
                .HasMaxLength(11);

            modelBuilder.Entity<BedAssignment>()
                .Property(b => b.From)
                .HasColumnName("From");

            modelBuilder.Entity<BedAssignment>()
                .Property(b => b.To)
                .HasColumnName("To");

            modelBuilder.Entity<BedAssignment>()
                .Property(b => b.PatientPesel)
                .IsFixedLength()
                .HasMaxLength(11);

            modelBuilder.Entity<Room>()
                .Property(r => r.Id)
                .HasMaxLength(4)
                .IsUnicode(false);

            modelBuilder.Entity<Bed>()
                .Property(b => b.Id)
                .ValueGeneratedNever();
        }
    }
}
