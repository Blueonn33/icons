using icons.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace icons.Data.Seed
{
    public class NoteSeeder
    {
        public static async Task SeedNotesAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            if (!await context.Notes.AnyAsync())
            {
                const string adminId = "cb5d1652-65c2-4990-b240-f6a3ce1e4a18";
                const string leviId = "18d96ab2-c4b3-4f7f-9af5-735e9dbcd348";
                const string jinwooId = "fca0ea4c-bc91-4d6d-8c95-f1ef4e3d71e6";
                const string marinId = "5c7d5a34-0a63-4e4c-7f33-4d8a6b0c3003";
                const string noelleId = "3a9f7b12-8e41-4c2a-9d11-2b6e4f8a1001";
                const string rezeId = "4b8e6c23-9f52-4d3b-8e22-3c7f5a9b2002";

                var notes = new List<Note>
                {
                    new Note
                    {
                        Content = "Проверих източниците към Cha Hae-In и всичко е актуално.",
                        SenderId = jinwooId,
                        ReceiverId = adminId
                    },
                    new Note
                    {
                        Content = "Добавих нови профили за Mikasa Ackerman и Eren Yeager.",
                        SenderId = leviId,
                        ReceiverId = adminId
                    },
                    new Note
                    {
                        Content = "Прегледах записите за Nozel Silva и Fuegoleon Vermillion.",
                        SenderId = noelleId,
                        ReceiverId = adminId
                    },
                    new Note
                    {
                        Content = "Обнових снимката и описанието за Marin Kitagawa в каталога.",
                        SenderId = marinId,
                        ReceiverId = adminId
                    },
                    new Note
                    {
                        Content = "Благодаря за одобрението на профила ми в платформата.",
                        SenderId = rezeId,
                        ReceiverId = adminId
                    }
                };

                await context.Notes.AddRangeAsync(notes);
                await context.SaveChangesAsync();
            }
        }
    }
}