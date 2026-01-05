using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            const string adminRole = "Admin";
            if(!await roleManager.RoleExistsAsync(adminRole))
            {
                await roleManager.CreateAsync(new IdentityRole(adminRole));
            }


            var adminUsers = new List<(string Email, string Password)>
            {
                ("admin@gmail.com", "Admin@123"),
                ("admin1@gmailcom", "Admin@123"),
                ("superadmin@gmail.com", "Admin@123")
            };


            foreach(var user in adminUsers)
            {
                if(await userManager.FindByEmailAsync(user.Email) == null)
                {
                    var users = new IdentityUser
                    {
                        UserName = user.Email,
                        Email = user.Email,
                        EmailConfirmed = true
                    };

                    var result = await userManager.CreateAsync(users,user.Password);
                    if(result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(users, adminRole);
                    }
                }
            }


        }
    }
}
