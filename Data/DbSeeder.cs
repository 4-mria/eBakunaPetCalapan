using Microsoft.AspNetCore.Identity;
using eBakunaPetCalapan.Models;

namespace eBakunaPetCalapan.Data
{
    public static class DbSeeder
    {
        public static async Task SeedDefaultUsersAsync(AppDbContext context)
        {
            var hasher = new PasswordHasher<User>();

            if (!context.Users.Any(u => u.Email == "admin@calapan.gov.ph"))
            {
                var admin = new User
                {
                    FullName = "City Veterinarian / City Admin",
                    Email = "admin@calapan.gov.ph",
                    Role = "CityAdmin",
                    Barangay = "Camilmil",
                    Address = "City Veterinary Office, Calapan City"
                };
                admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");
                context.Users.Add(admin);
            }

            // 2. Seed CityVetStaff account if not present
            if (!context.Users.Any(u => u.Email == "staff@calapan.gov.ph"))
            {
                var staff = new User
                {
                    FullName = "City Vet Staff / Vaccinator",
                    Email = "staff@calapan.gov.ph",
                    Role = "CityVetStaff",
                    Barangay = "Ibaba East",
                    Address = "City Veterinary Office, Calapan City"
                };
                staff.PasswordHash = hasher.HashPassword(staff, "Staff123!");
                context.Users.Add(staff);
            }

            await context.SaveChangesAsync();
        }
    }
}