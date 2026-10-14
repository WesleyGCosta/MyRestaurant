using Aplication.Settings;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infra.Seeds
{
    public class IdentitySeeder(
        UserManager<User> userManager, 
        RoleManager<Role> roleManager,
        IOptions<AdminSeedSettings> adminSeedSettings)
    {
        public async Task SeedAsync()
        {
            foreach (var role in Enum.GetNames<ERole>())
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new Role(role));
            }

            var admins = await userManager.GetUsersInRoleAsync(nameof(ERole.Admin));
            if (admins.Any())
                return;

            var settings = adminSeedSettings.Value;

            var admin = new User(
                    "Admin",
                    "User",
                    settings.Email
                );

            var result = await userManager.CreateAsync(admin, settings.Password);
            if(!result.Succeeded)
            {
                var errors = new StringBuilder();
                foreach (var error in result.Errors)
                {
                    errors.AppendLine(error.Description);
                }
                throw new ArgumentException($"Falha ao criar usuário admin: {errors.ToString()}");
            }

            await userManager.AddToRoleAsync(admin, nameof(ERole.Admin));

        }
    }
}
