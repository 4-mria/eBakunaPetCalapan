using Microsoft.EntityFrameworkCore;
using eBakunaPetCalapan.Models;

namespace eBakunaPetCalapan.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } // New Users table for RBAC
        public DbSet<Pet> Pets { get; set; }
        public DbSet<VaccineCatalog> VaccineCatalogs { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<VaccinationRecord> VaccinationRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Enforce unique email addresses in MySQL
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<Pet>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.HasIndex(p => p.PetCode).IsUnique();
                entity.Property(p => p.PetCode).HasMaxLength(20).IsRequired();
                entity.Property(p => p.PetName).HasMaxLength(50).IsRequired();
                entity.Property(p => p.OwnerName).HasMaxLength(100).IsRequired();
                entity.Property(p => p.Barangay).HasMaxLength(100).IsRequired();
            });

            modelBuilder.Entity<VaccineCatalog>().HasData(
                new VaccineCatalog { Id = 1, VaccineName = "Anti-Rabies", TargetSpecies = "Both", BoosterIntervalDays = 365, StockQuantity = 500 },
                new VaccineCatalog { Id = 2, VaccineName = "5-in-1 (Dog Combo)", TargetSpecies = "Dog", BoosterIntervalDays = 21, StockQuantity = 200 },
                new VaccineCatalog { Id = 3, VaccineName = "4-in-1 (Cat Combo)", TargetSpecies = "Cat", BoosterIntervalDays = 21, StockQuantity = 200 },
                new VaccineCatalog { Id = 4, VaccineName = "Preventive Deworming", TargetSpecies = "Both", BoosterIntervalDays = 90, StockQuantity = 300 }
            );
        }
    }
}