using Microsoft.AspNetCore.Identity;

namespace CampusStudy.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAndUsersAsync(IServiceProvider services, IConfiguration config)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            string[] roles = { "Admin", "Student" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            var adminEmail = config["AdminSeed:Email"] ?? "admin@campusstudy.local";
            var adminPass = config["AdminSeed:Password"] ?? "TestPassword123!";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                if ((await userManager.CreateAsync(admin, adminPass)).Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }

            var studentEmail = "student@campusstudy.local";
            if (await userManager.FindByEmailAsync(studentEmail) == null)
            {
                var student = new IdentityUser { UserName = studentEmail, Email = studentEmail, EmailConfirmed = true };
                if ((await userManager.CreateAsync(student, "TestPassword123!")).Succeeded)
                    await userManager.AddToRoleAsync(student, "Student");
            }
        }
    }
}
