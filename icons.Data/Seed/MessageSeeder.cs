using icons.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace icons.Data.Seed
{
    public class MessageSeeder
    {
        public static async Task SeedMessagesAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            if (!await context.Messages.AnyAsync())
            {
                const string adminId = "cb5d1652-65c2-4990-b240-f6a3ce1e4a18";
                const string leviId = "18d96ab2-c4b3-4f7f-9af5-735e9dbcd348";
                const string jinwooId = "fca0ea4c-bc91-4d6d-8c95-f1ef4e3d71e6";
                const string marinId = "5c7d5a34-0a63-4e4c-7f33-4d8a6b0c3003";
                const string noelleId = "3a9f7b12-8e41-4c2a-9d11-2b6e4f8a1001";
                const string rezeId = "4b8e6c23-9f52-4d3b-8e22-3c7f5a9b2002";

                var messages = new List<Message>
                {
                    new Message
                    {
                        Content = "Здравей, Levi Ackerman! Добре дошъл в платформата.",
                        SentTime = new DateTime(2026, 8, 15, 10, 15, 0),
                        SenderId = adminId,
                        ReceiverId = leviId
                    },
                    new Message
                    {
                        Content = "Благодаря, Byakuya Kuchiki! Качих записи за Mikasa Ackerman и Eren Yeager.",
                        SentTime = new DateTime(2026, 8, 15, 10, 22, 0),
                        SenderId = leviId,
                        ReceiverId = adminId
                    },
                    new Message
                    {
                        Content = "Привет! Добавих профила и източника на Cha Hae-In, виж ги при възможност.",
                        SentTime = new DateTime(2026, 8, 23, 16, 40, 0),
                        SenderId = jinwooId,
                        ReceiverId = adminId
                    },
                    new Message
                    {
                        Content = "Отлична работа, Sung Jinwoo – записът изглежда супер.",
                        SentTime = new DateTime(2026, 8, 23, 16, 55, 0),
                        SenderId = adminId,
                        ReceiverId = jinwooId
                    },
                    new Message
                    {
                        Content = "Здравей! Има ли ограничение колко ревюта мога да пиша на ден?",
                        SentTime = new DateTime(2026, 9, 1, 13, 10, 0),
                        SenderId = noelleId,
                        ReceiverId = adminId
                    },
                    new Message
                    {
                        Content = "Няма ограничение, Noelle Silva, стига ревютата да са по темата.",
                        SentTime = new DateTime(2026, 9, 1, 13, 18, 0),
                        SenderId = adminId,
                        ReceiverId = noelleId
                    },
                    new Message
                    {
                        Content = "Здравей, Byakuya Kuchiki! Качих записите за Mimosa Vermillion и Marin Kitagawa.",
                        SentTime = new DateTime(2026, 9, 30, 14, 10, 0),
                        SenderId = marinId,
                        ReceiverId = adminId
                    },
                    new Message
                    {
                        Content = "Благодаря, Marin Kitagawa! Много свежи попълнения в каталога.",
                        SentTime = new DateTime(2026, 9, 30, 14, 25, 0),
                        SenderId = adminId,
                        ReceiverId = marinId
                    },
                    new Message
                    {
                        Content = "Привет! Добавих профила на Reze и оставих няколко ревюта.",
                        SentTime = new DateTime(2026, 10, 2, 18, 5, 0),
                        SenderId = rezeId,
                        ReceiverId = adminId
                    },
                    new Message
                    {
                        Content = "Супер, Reze! Продължавай в същия дух, за да качиш ранга си.",
                        SentTime = new DateTime(2026, 10, 2, 18, 15, 0),
                        SenderId = adminId,
                        ReceiverId = rezeId
                    }
                };

                await context.Messages.AddRangeAsync(messages);
                await context.SaveChangesAsync();
            }
        }
    }
}