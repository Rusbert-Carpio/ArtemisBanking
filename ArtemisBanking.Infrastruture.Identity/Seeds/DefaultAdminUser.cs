
using ArtemisBanking.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace ArtemisBanking.Infrastructure.Identity.Seeds
{
    public static class DefaultAdminUser
    {


        public static async Task SeedAsync(UserManager<ApplicationUser> userManager)
        {
            if (await userManager.FindByEmailAsync("20242517@itla.edu.do") == null)
            {
                var id = Guid.NewGuid().ToString();
                var poweruser = new ApplicationUser
                {
                    UserName = "Kimetsu23",
                    Email = "20242517@itla.edu.do",
                    EmailConfirmed = true,
                    FirstName = "Geraldino",
                    LastName = "Geraldo",
                    Identification = "00000000000",
                    CreatedById = "",
                    CreatedDate = DateTime.Now,
                    Id = id,
                    ParentApplicationUserId = id,
                    PhoneNumber = "8496339429",
                    IsDeleted = false,
                    IsActive = true
                };

                string UserPassword = "@Geraldo03";
                var _user = await userManager.FindByEmailAsync("20242517@itla.edu.do");
                if (_user == null)
                {
                    var createPowerUser = await userManager.CreateAsync(poweruser, UserPassword);
                    if (createPowerUser.Succeeded)
                    {
                        await userManager.AddToRoleAsync(poweruser, "Admin");
                    }
                }
            }

        }
    }
}
