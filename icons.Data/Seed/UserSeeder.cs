using icons.Data.Constants;
using icons.Data.Enums;
using icons.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace icons.Data.Seed
{
    public class UserSeeder
    {
        public static async Task SeedUsersAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var admin = new ApplicationUser
            {
                Id = "cb5d1652-65c2-4990-b240-f6a3ce1e4a18",
                Email = "admin@icons.com",
                Name = "Byakuya Kuchiki",
                ProfilePictureUrl =
                    "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fcdn.pfps.gg%2Fpfps%2F3724-byakuya-kuchiki-profile-icon.png&f=1&nofb=1&ipt=283078b025b39d601a1144577ca49b0b998d9c7364af9739b0e7a48548deca79&ipo=images",
                Elixir = 11999,
                Rank = EnumUserElixirRank.Admin,
                DateRegistered = new DateTime(2026, 7, 1)
            };

            var user1 = new ApplicationUser
            {
                Id = "18d96ab2-c4b3-4f7f-9af5-735e9dbcd348",
                Email = "levi119@gmail.com",
                Name = "Levi Ackerman",
                ProfilePictureUrl =
                    "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fi.pinimg.com%2Foriginals%2Fd8%2F6f%2Fa8%2Fd86fa8d4058a23638dcbc894b052c096.jpg&f=1&nofb=1&ipt=9a7d2c58d5d1abba784b3bbc23f471848a24c33e1ba0797c3eeae7c88296d12b&ipo=images",
                Elixir = 2450, // 1700 - 3000 -> Titan
                Rank = EnumUserElixirRank.Titan,
                DateRegistered = new DateTime(2026, 7, 15)
            };

            var user2 = new ApplicationUser
            {
                Id = "fca0ea4c-bc91-4d6d-8c95-f1ef4e3d71e6",
                Email = "sung.jinwoo@gmail.com",
                Name = "Sung Jinwoo",
                ProfilePictureUrl =
                    "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwww.anime-colors.com%2Fwp-content%2Fuploads%2Fsung-jin-woo-before-awakening.png&f=1&nofb=1&ipt=700fa4e6c41face390ff1d242c348ec2e79d0d3c846e4e20d1d0b894bd52a635&ipo=images",
                Elixir = 1280, // 601 - 1700 -> Captain
                Rank = EnumUserElixirRank.Captain,
                DateRegistered = new DateTime(2026, 7, 20)
            };

            var user3 = new ApplicationUser
            {
                Id = "5c7d5a34-0a63-4e4c-7f33-4d8a6b0c3003",
                Email = "marin.kitagawa@gmail.com",
                Name = "Marin Kitagawa",
                ProfilePictureUrl =
                    "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwallpapers.com%2Fimages%2Fhigh%2Fanime-profile-picture-marin-kitagawa-bb9eofbb7agl37e2.jpg&f=1&nofb=1&ipt=def08ab391d1e37342b9814ced42d5d112789b03f40f8027dbc3dcbf9c4832f6&ipo=images",
                Elixir = 3450, // > 3000 -> Moderator
                Rank = EnumUserElixirRank.Moderator,
                DateRegistered = new DateTime(2026, 8, 5)
            };

            var user4 = new ApplicationUser
            {
                Id = "3a9f7b12-8e41-4c2a-9d11-2b6e4f8a1001",
                Email = "noelle.silva@gmail.com",
                Name = "Noelle Silva",
                ProfilePictureUrl =
                    "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fi.pinimg.com%2Foriginals%2F59%2Fb8%2F70%2F59b870033e157f055d34f0d65173b65c.jpg&f=1&nofb=1&ipt=29e52068ae61974de8a95a3f0642cf97d5527245773ff4c1c303b92fd72ab43f&ipo=images",
                Elixir = 420, // 101 - 600 -> Scout
                Rank = EnumUserElixirRank.Scout,
                DateRegistered = new DateTime(2026, 8, 12)
            };

            var user5 = new ApplicationUser
            {
                Id = "4b8e6c23-9f52-4d3b-8e22-3c7f5a9b2002",
                Email = "reze@gmail.com",
                Name = "Reze",
                ProfilePictureUrl =
                    "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fcdn.pfps.gg%2Fpfps%2F9725-reze-chainsaw-man.png&f=1&nofb=1&ipt=0b852c68a32d28beb467ae6b486590861e1fc3851682fdaefa96d6fa9c93e9a7&ipo=images",
                Elixir = 75, // 1 - 100 -> Newbie
                Rank = EnumUserElixirRank.Newbie,
                DateRegistered = new DateTime(2026, 9, 1)
            };

            await CreateUserWithRole(userManager, user1.Id, user1.Email, "Levi119@", user1.Name, user1.ProfilePictureUrl!, user1.Elixir, user1.Rank, user1.DateRegistered, Roles.User);
            await CreateUserWithRole(userManager, user2.Id, user2.Email, "Jinwoo123!", user2.Name, user2.ProfilePictureUrl!, user2.Elixir, user2.Rank, user2.DateRegistered, Roles.User);
            await CreateUserWithRole(userManager, user3.Id, user3.Email, "Marin123!", user3.Name, user3.ProfilePictureUrl!, user3.Elixir, user3.Rank, user3.DateRegistered, Roles.Moderator);
            await CreateUserWithRole(userManager, user4.Id, user4.Email, "Noelle123!", user4.Name, user4.ProfilePictureUrl!, user4.Elixir, user4.Rank, user4.DateRegistered, Roles.User);
            await CreateUserWithRole(userManager, user5.Id, user5.Email, "Reze123!", user5.Name, user5.ProfilePictureUrl!, user5.Elixir, user5.Rank, user5.DateRegistered, Roles.User);
            await CreateUserWithRole(userManager, admin.Id, admin.Email, "Admin123!", admin.Name, admin.ProfilePictureUrl!, admin.Elixir, admin.Rank, admin.DateRegistered, Roles.Admin);
        }

        public static async Task CreateUserWithRole(
            UserManager<ApplicationUser> userManager,
            string id,
            string email,
            string password,
            string name,
            string profilePictureUrl,
            int elixir,
            EnumUserElixirRank rank,
            DateTime dateRegistered,
            string role)
        {
            if (await userManager.FindByEmailAsync(email) == null)
            {
                var user = new ApplicationUser
                {
                    Id = id,
                    Email = email,
                    NormalizedEmail = email.ToUpper(),
                    EmailConfirmed = true,
                    UserName = email,
                    NormalizedUserName = email.ToUpper(),
                    Name = name,
                    ProfilePictureUrl = profilePictureUrl,
                    IsDeleted = false,
                    Elixir = elixir,
                    Rank = rank,
                    DateRegistered = dateRegistered
                };

                var result = await userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                }
                else
                {
                    throw new Exception(
                        $"Възникна проблем при създаването на профил с имейл: {email}. Грешки: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
        }
    }
}