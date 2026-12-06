using icons.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace icons.Data.Seed
{
    public class SourceSeeder
    {
        public static async Task SeedSourcesAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            if (!await context.Sources.AnyAsync())
            {
                const string adminId = "cb5d1652-65c2-4990-b240-f6a3ce1e4a18";
                const string leviId = "18d96ab2-c4b3-4f7f-9af5-735e9dbcd348";
                const string jinwooId = "fca0ea4c-bc91-4d6d-8c95-f1ef4e3d71e6";
                const string marinId = "5c7d5a34-0a63-4e4c-7f33-4d8a6b0c3003";
                const string noelleId = "3a9f7b12-8e41-4c2a-9d11-2b6e4f8a1001";
                const string rezeId = "4b8e6c23-9f52-4d3b-8e22-3c7f5a9b2002";

                var sources = new List<Source>
                {
                    new Source
                    {
                        Name = "Уики профил на Mikasa Ackerman",
                        SourceUrl = "https://attackontitan.fandom.com/wiki/Mikasa_Ackermann",
                        UserId = leviId,
                        IconId = 1
                    },
                    new Source
                    {
                        Name = "Уики профил на Nozel Silva",
                        SourceUrl = "https://blackclover.fandom.com/wiki/Nozel_Silva",
                        UserId = noelleId,
                        IconId = 2
                    },
                    new Source
                    {
                        Name = "Уики профил на Rukia Kuchiki",
                        SourceUrl = "https://bleach.fandom.com/wiki/Rukia_Kuchiki",
                        UserId = adminId,
                        IconId = 3
                    },
                    new Source
                    {
                        Name = "Уики профил на Cha Hae-In",
                        SourceUrl = "https://solo-leveling.fandom.com/wiki/Cha_Hae-In",
                        UserId = jinwooId,
                        IconId = 4
                    },
                    new Source
                    {
                        Name = "Уики профил на Fuegoleon Vermillion",
                        SourceUrl = "https://blackclover.fandom.com/wiki/Fuegoleon_Vermillion",
                        UserId = noelleId,
                        IconId = 5
                    },
                    new Source
                    {
                        Name = "Уики профил на Mimosa Vermillion",
                        SourceUrl = "https://blackclover.fandom.com/wiki/Mimosa_Vermillion",
                        UserId = marinId,
                        IconId = 6
                    },
                    new Source
                    {
                        Name = "Уики профил на Eren Yeager",
                        SourceUrl = "https://attackontitan.fandom.com/wiki/Eren_Yeager",
                        UserId = leviId,
                        IconId = 7
                    },
                    new Source
                    {
                        Name = "Уики профил на Byakuya Kuchiki",
                        SourceUrl = "https://bleach.fandom.com/wiki/Byakuya_Kuchiki",
                        UserId = adminId,
                        IconId = 8
                    },
                    new Source
                    {
                        Name = "Уики профил на Noelle Silva",
                        SourceUrl = "https://blackclover.fandom.com/wiki/Noelle_Silva",
                        UserId = noelleId,
                        IconId = 9
                    },
                    new Source
                    {
                        Name = "Уики профил на Reze",
                        SourceUrl = "https://chainsaw-man.fandom.com/wiki/Reze",
                        UserId = rezeId,
                        IconId = 10
                    },
                    new Source
                    {
                        Name = "Уики профил на Orihime Inoue",
                        SourceUrl = "https://bleach.fandom.com/wiki/Orihime_Inoue",
                        UserId = adminId,
                        IconId = 11
                    },
                    new Source
                    {
                        Name = "Уики профил на Marin Kitagawa",
                        SourceUrl = "https://sono-bisque-doll-wa-koi-wo-suru.fandom.com/wiki/Marin_Kitagawa",
                        UserId = marinId,
                        IconId = 12
                    }
                };

                await context.Sources.AddRangeAsync(sources);
                await context.SaveChangesAsync();
            }
        }
    }
}