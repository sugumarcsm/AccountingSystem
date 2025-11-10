//using Accounting.Core.Entities;
//using Accounting.Infrastructure.Data;
//using Microsoft.EntityFrameworkCore;

//namespace Accounting.Infrastructure.Seed
//{
//    public static class DataSeeder
//    {
//        public static async Task SeedAsync(AppDbContext context)
//        {
//            if (!await context.Roles.AnyAsync())
//            {
//                context.Roles.AddRange(
//                    new Role { Name = "Admin" },
//                    new Role { Name = "Accountant" },
//                    new Role { Name = "Staff" }
//                );
//            }

//            if (!await context.Users.AnyAsync())
//            {
//                context.Users.Add(new User
//                {
//                    FullName = "Super Admin",
//                    Email = "admin@accounting.com",
//                    PasswordHash = "admin123", // later replace with BCrypt hash
//                    RoleId = 1,
//                    CreatedAtUtc = DateTime.UtcNow
//                });
//            }

//            await context.SaveChangesAsync();
//        }
//    }
//}
