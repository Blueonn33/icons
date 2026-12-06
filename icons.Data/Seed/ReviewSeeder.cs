using icons.Data.Enums;
using icons.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace icons.Data.Seed
{
    public class ReviewSeeder
    {
        public static async Task SeedReviewsAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            if (!await context.Reviews.AnyAsync())
            {
                const string adminId = "cb5d1652-65c2-4990-b240-f6a3ce1e4a18";
                const string adminName = "Byakuya Kuchiki";
                const string adminPic = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fcdn.pfps.gg%2Fpfps%2F3724-byakuya-kuchiki-profile-icon.png&f=1&nofb=1&ipt=283078b025b39d601a1144577ca49b0b998d9c7364af9739b0e7a48548deca79&ipo=images";

                const string leviId = "18d96ab2-c4b3-4f7f-9af5-735e9dbcd348";
                const string leviName = "Levi Ackerman";
                const string leviPic = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fi.pinimg.com%2Foriginals%2Fd8%2F6f%2Fa8%2Fd86fa8d4058a23638dcbc894b052c096.jpg&f=1&nofb=1&ipt=9a7d2c58d5d1abba784b3bbc23f471848a24c33e1ba0797c3eeae7c88296d12b&ipo=images";

                const string jinwooId = "fca0ea4c-bc91-4d6d-8c95-f1ef4e3d71e6";
                const string jinwooName = "Sung Jinwoo";
                const string jinwooPic = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwww.anime-colors.com%2Fwp-content%2Fuploads%2Fsung-jin-woo-before-awakening.png&f=1&nofb=1&ipt=700fa4e6c41face390ff1d242c348ec2e79d0d3c846e4e20d1d0b894bd52a635&ipo=images";

                const string marinId = "5c7d5a34-0a63-4e4c-7f33-4d8a6b0c3003";
                const string marinName = "Marin Kitagawa";
                const string marinPic = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwallpapers.com%2Fimages%2Fhigh%2Fanime-profile-picture-marin-kitagawa-bb9eofbb7agl37e2.jpg&f=1&nofb=1&ipt=def08ab391d1e37342b9814ced42d5d112789b03f40f8027dbc3dcbf9c4832f6&ipo=images";

                const string noelleId = "3a9f7b12-8e41-4c2a-9d11-2b6e4f8a1001";
                const string noelleName = "Noelle Silva";
                const string noellePic = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fi.pinimg.com%2Foriginals%2F59%2Fb8%2F70%2F59b870033e157f055d34f0d65173b65c.jpg&f=1&nofb=1&ipt=29e52068ae61974de8a95a3f0642cf97d5527245773ff4c1c303b92fd72ab43f&ipo=images";

                const string rezeId = "4b8e6c23-9f52-4d3b-8e22-3c7f5a9b2002";
                const string rezeName = "Reze";
                const string rezePic = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwallpapers.com%2Fimages%2Fhd%2Freze-the-bomb-devil-from-chainsaw-man-manga-ibmo07tkzllacewy.jpg&f=1&nofb=1&ipt=5f74d2f4c521c2243d6e3c472efa632449ee9e79e6da0b02df5577b9c65af807&ipo=images";

                var reviews = new List<Review>
                {
                    // Icon 1: Mikasa Ackerman -> (5 + 4) / 2 = 4.5
                    new Review
                    {
                        Title = "Безупречен запис",
                        Description = "Много точно представяне на Mikasa Ackerman и чудесен подбор на изображение.",
                        Rating = EnumReviewRating.Excellent,
                        PublishedTime = new DateTime(2026, 8, 12),
                        IconId = 1,
                        UserId = adminId,
                        Username = adminName,
                        UserProfilePictureUrl = adminPic
                    },
                    new Review
                    {
                        Title = "Силно присъствие",
                        Description = "Добре предаден характер и отдаденост на Mikasa Ackerman.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 8, 13),
                        IconId = 1,
                        UserId = marinId,
                        Username = marinName,
                        UserProfilePictureUrl = marinPic
                    },

                    // Icon 2: Nozel Silva -> (4 + 3) / 2 = 3.5
                    new Review
                    {
                        Title = "Достоен капитан",
                        Description = "Стегнато и ясно описание за Nozel Silva.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 8, 16),
                        IconId = 2,
                        UserId = leviId,
                        Username = leviName,
                        UserProfilePictureUrl = leviPic
                    },
                    new Review
                    {
                        Title = "Добро обобщение",
                        Description = "Можеше да се добавят още детайли за способностите на Nozel Silva.",
                        Rating = EnumReviewRating.Good,
                        PublishedTime = new DateTime(2026, 8, 17),
                        IconId = 2,
                        UserId = jinwooId,
                        Username = jinwooName,
                        UserProfilePictureUrl = jinwooPic
                    },

                    // Icon 3: Rukia Kuchiki -> (5 + 5 + 4) / 3 = 4.67
                    new Review
                    {
                        Title = "Класически образ",
                        Description = "Много добре улавя развитието на Rukia Kuchiki.",
                        Rating = EnumReviewRating.Excellent,
                        PublishedTime = new DateTime(2026, 8, 20),
                        IconId = 3,
                        UserId = marinId,
                        Username = marinName,
                        UserProfilePictureUrl = marinPic
                    },
                    new Review
                    {
                        Title = "Чудесен подбор",
                        Description = "Отлична снимка и точно описание на Rukia Kuchiki.",
                        Rating = EnumReviewRating.Excellent,
                        PublishedTime = new DateTime(2026, 8, 21),
                        IconId = 3,
                        UserId = noelleId,
                        Username = noelleName,
                        UserProfilePictureUrl = noellePic
                    },
                    new Review
                    {
                        Title = "Много хубав профил",
                        Description = "Приятно и стегнато представяне на Rukia Kuchiki.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 8, 22),
                        IconId = 3,
                        UserId = rezeId,
                        Username = rezeName,
                        UserProfilePictureUrl = rezePic
                    },

                    // Icon 4: Cha Hae-In -> (5 + 4 + 4) / 3 = 4.33
                    new Review
                    {
                        Title = "Впечатляващ профил",
                        Description = "Чудесно представяне на Cha Hae-In и нейните умения.",
                        Rating = EnumReviewRating.Excellent,
                        PublishedTime = new DateTime(2026, 8, 25),
                        IconId = 4,
                        UserId = rezeId,
                        Username = rezeName,
                        UserProfilePictureUrl = rezePic
                    },
                    new Review
                    {
                        Title = "Прецизно описание",
                        Description = "Много точно отразява характера на Cha Hae-In.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 8, 26),
                        IconId = 4,
                        UserId = leviId,
                        Username = leviName,
                        UserProfilePictureUrl = leviPic
                    },
                    new Review
                    {
                        Title = "Добър запис",
                        Description = "Хубав кадър и ясно съдържание за Cha Hae-In.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 8, 27),
                        IconId = 4,
                        UserId = adminId,
                        Username = adminName,
                        UserProfilePictureUrl = adminPic
                    },

                    // Icon 5: Fuegoleon Vermillion -> (4 + 4 + 3) / 3 = 3.67
                    new Review
                    {
                        Title = "Истински лидер",
                        Description = "Много точно описание за Fuegoleon Vermillion.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 8, 29),
                        IconId = 5,
                        UserId = jinwooId,
                        Username = jinwooName,
                        UserProfilePictureUrl = jinwooPic
                    },
                    new Review
                    {
                        Title = "Силно представяне",
                        Description = "Добре подчертава честта и смелостта на Fuegoleon Vermillion.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 8, 30),
                        IconId = 5,
                        UserId = adminId,
                        Username = adminName,
                        UserProfilePictureUrl = adminPic
                    },
                    new Review
                    {
                        Title = "Кратко и ясно",
                        Description = "Добър профил на Fuegoleon Vermillion, макар и доста кратък.",
                        Rating = EnumReviewRating.Good,
                        PublishedTime = new DateTime(2026, 8, 31),
                        IconId = 5,
                        UserId = marinId,
                        Username = marinName,
                        UserProfilePictureUrl = marinPic
                    },

                    // Icon 6: Mimosa Vermillion -> (3 + 2) / 2 = 2.5
                    new Review
                    {
                        Title = "Приличен запис",
                        Description = "Основните неща за Mimosa Vermillion са споменати.",
                        Rating = EnumReviewRating.Good,
                        PublishedTime = new DateTime(2026, 9, 2),
                        IconId = 6,
                        UserId = noelleId,
                        Username = noelleName,
                        UserProfilePictureUrl = noellePic
                    },
                    new Review
                    {
                        Title = "Може по-подробно",
                        Description = "Описанието на Mimosa Vermillion е твърде кратко.",
                        Rating = EnumReviewRating.Fair,
                        PublishedTime = new DateTime(2026, 9, 3),
                        IconId = 6,
                        UserId = leviId,
                        Username = leviName,
                        UserProfilePictureUrl = leviPic
                    },

                    // Icon 7: Eren Yeager -> (5 + 3 + 3 + 2) / 4 = 3.25
                    new Review
                    {
                        Title = "Силна история",
                        Description = "Добре поднесено резюме за Eren Yeager.",
                        Rating = EnumReviewRating.Excellent,
                        PublishedTime = new DateTime(2026, 9, 6),
                        IconId = 7,
                        UserId = noelleId,
                        Username = noelleName,
                        UserProfilePictureUrl = noellePic
                    },
                    new Review
                    {
                        Title = "Добро начало",
                        Description = "Покрива ранния етап от развитието на Eren Yeager.",
                        Rating = EnumReviewRating.Good,
                        PublishedTime = new DateTime(2026, 9, 7),
                        IconId = 7,
                        UserId = jinwooId,
                        Username = jinwooName,
                        UserProfilePictureUrl = jinwooPic
                    },
                    new Review
                    {
                        Title = "Стандартен профил",
                        Description = "Приятна снимка на Eren Yeager, но текстът е общ.",
                        Rating = EnumReviewRating.Good,
                        PublishedTime = new DateTime(2026, 9, 8),
                        IconId = 7,
                        UserId = marinId,
                        Username = marinName,
                        UserProfilePictureUrl = marinPic
                    },
                    new Review
                    {
                        Title = "Липсват детайли",
                        Description = "За персонаж като Eren Yeager може да се напише доста повече.",
                        Rating = EnumReviewRating.Fair,
                        PublishedTime = new DateTime(2026, 9, 9),
                        IconId = 7,
                        UserId = rezeId,
                        Username = rezeName,
                        UserProfilePictureUrl = rezePic
                    },

                    // Icon 8: Byakuya Kuchiki -> (5 + 5 + 5 + 4) / 4 = 4.75
                    new Review
                    {
                        Title = "Отлично оформление",
                        Description = "Перфектно представяне на Byakuya Kuchiki.",
                        Rating = EnumReviewRating.Excellent,
                        PublishedTime = new DateTime(2026, 9, 11),
                        IconId = 8,
                        UserId = leviId,
                        Username = leviName,
                        UserProfilePictureUrl = leviPic
                    },
                    new Review
                    {
                        Title = "Впечатляващо",
                        Description = "Много стилен портрет и точно описание на Byakuya Kuchiki.",
                        Rating = EnumReviewRating.Excellent,
                        PublishedTime = new DateTime(2026, 9, 12),
                        IconId = 8,
                        UserId = jinwooId,
                        Username = jinwooName,
                        UserProfilePictureUrl = jinwooPic
                    },
                    new Review
                    {
                        Title = "Топ запис",
                        Description = "Един от най-добрите записи в каталога за Byakuya Kuchiki.",
                        Rating = EnumReviewRating.Excellent,
                        PublishedTime = new DateTime(2026, 9, 13),
                        IconId = 8,
                        UserId = rezeId,
                        Username = rezeName,
                        UserProfilePictureUrl = rezePic
                    },
                    new Review
                    {
                        Title = "Много добро",
                        Description = "Стегнато и издържано представяне на Byakuya Kuchiki.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 9, 14),
                        IconId = 8,
                        UserId = marinId,
                        Username = marinName,
                        UserProfilePictureUrl = marinPic
                    },

                    // Icon 9: Noelle Silva -> (4 + 3 + 3 + 1) / 4 = 2.75
                    new Review
                    {
                        Title = "Силен развой",
                        Description = "Много хубав запис за Noelle Silva.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 9, 16),
                        IconId = 9,
                        UserId = marinId,
                        Username = marinName,
                        UserProfilePictureUrl = marinPic
                    },
                    new Review
                    {
                        Title = "Хубав кадър",
                        Description = "Добре подбрана визия за Noelle Silva.",
                        Rating = EnumReviewRating.Good,
                        PublishedTime = new DateTime(2026, 9, 17),
                        IconId = 9,
                        UserId = adminId,
                        Username = adminName,
                        UserProfilePictureUrl = adminPic
                    },
                    new Review
                    {
                        Title = "Нелошо",
                        Description = "Добро базово представяне на Noelle Silva.",
                        Rating = EnumReviewRating.Good,
                        PublishedTime = new DateTime(2026, 9, 18),
                        IconId = 9,
                        UserId = jinwooId,
                        Username = jinwooName,
                        UserProfilePictureUrl = jinwooPic
                    },
                    new Review
                    {
                        Title = "Твърде бегло",
                        Description = "Недостатъчно информация за способностите на Noelle Silva.",
                        Rating = EnumReviewRating.Poor,
                        PublishedTime = new DateTime(2026, 9, 19),
                        IconId = 9,
                        UserId = leviId,
                        Username = leviName,
                        UserProfilePictureUrl = leviPic
                    },

                    // Icon 10: Reze -> (5 + 4 + 4 + 4) / 4 = 4.25
                    new Review
                    {
                        Title = "Запомнящ се образ",
                        Description = "Много добро представяне на Reze и атмосферата около нея.",
                        Rating = EnumReviewRating.Excellent,
                        PublishedTime = new DateTime(2026, 9, 21),
                        IconId = 10,
                        UserId = jinwooId,
                        Username = jinwooName,
                        UserProfilePictureUrl = jinwooPic
                    },
                    new Review
                    {
                        Title = "Страхотен стил",
                        Description = "Чудесна визия и добре написано описание за Reze.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 9, 22),
                        IconId = 10,
                        UserId = marinId,
                        Username = marinName,
                        UserProfilePictureUrl = marinPic
                    },
                    new Review
                    {
                        Title = "Много добро",
                        Description = "Точно и стегнато резюме за Reze.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 9, 23),
                        IconId = 10,
                        UserId = adminId,
                        Username = adminName,
                        UserProfilePictureUrl = adminPic
                    },
                    new Review
                    {
                        Title = "Харесва ми",
                        Description = "Добре балансиран профил на Reze без излишни спойлери.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 9, 24),
                        IconId = 10,
                        UserId = noelleId,
                        Username = noelleName,
                        UserProfilePictureUrl = noellePic
                    },

                    // Icon 11: Orihime Inoue -> (4 + 4 + 4 + 4 + 3) / 5 = 3.8
                    new Review
                    {
                        Title = "Топло представяне",
                        Description = "Много добре улавя добротата и силата на Orihime Inoue.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 9, 26),
                        IconId = 11,
                        UserId = marinId,
                        Username = marinName,
                        UserProfilePictureUrl = marinPic
                    },
                    new Review
                    {
                        Title = "Хубав профил",
                        Description = "Приятно и точно описание на Orihime Inoue.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 9, 27),
                        IconId = 11,
                        UserId = noelleId,
                        Username = noelleName,
                        UserProfilePictureUrl = noellePic
                    },
                    new Review
                    {
                        Title = "Добър избор",
                        Description = "Много свежа снимка на Orihime Inoue.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 9, 28),
                        IconId = 11,
                        UserId = rezeId,
                        Username = rezeName,
                        UserProfilePictureUrl = rezePic
                    },
                    new Review
                    {
                        Title = "Ясно и точно",
                        Description = "Добре описана роля на Orihime Inoue в екипа.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 9, 29),
                        IconId = 11,
                        UserId = jinwooId,
                        Username = jinwooName,
                        UserProfilePictureUrl = jinwooPic
                    },
                    new Review
                    {
                        Title = "Приличен запис",
                        Description = "Добро резюме на Orihime Inoue.",
                        Rating = EnumReviewRating.Good,
                        PublishedTime = new DateTime(2026, 9, 30),
                        IconId = 11,
                        UserId = leviId,
                        Username = leviName,
                        UserProfilePictureUrl = leviPic
                    },

                    // Icon 12: Marin Kitagawa -> (5 + 5 + 5 + 4 + 4) / 5 = 4.6
                    new Review
                    {
                        Title = "Много позитивен профил",
                        Description = "Чудесно предава енергията и характера на Marin Kitagawa.",
                        Rating = EnumReviewRating.Excellent,
                        PublishedTime = new DateTime(2026, 10, 1),
                        IconId = 12,
                        UserId = adminId,
                        Username = adminName,
                        UserProfilePictureUrl = adminPic
                    },
                    new Review
                    {
                        Title = "Страхотен кадър",
                        Description = "Много хубава снимка и точно описание на Marin Kitagawa.",
                        Rating = EnumReviewRating.Excellent,
                        PublishedTime = new DateTime(2026, 10, 2),
                        IconId = 12,
                        UserId = rezeId,
                        Username = rezeName,
                        UserProfilePictureUrl = rezePic
                    },
                    new Review
                    {
                        Title = "Отличен запис",
                        Description = "Едно от най-свежите попълнения – браво за Marin Kitagawa.",
                        Rating = EnumReviewRating.Excellent,
                        PublishedTime = new DateTime(2026, 10, 3),
                        IconId = 12,
                        UserId = noelleId,
                        Username = noelleName,
                        UserProfilePictureUrl = noellePic
                    },
                    new Review
                    {
                        Title = "Много добро",
                        Description = "Добре написано и приятно за четене за Marin Kitagawa.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 10, 4),
                        IconId = 12,
                        UserId = jinwooId,
                        Username = jinwooName,
                        UserProfilePictureUrl = jinwooPic
                    },
                    new Review
                    {
                        Title = "Симпатичен образ",
                        Description = "Точно описание на увлеченията на Marin Kitagawa.",
                        Rating = EnumReviewRating.VeryGood,
                        PublishedTime = new DateTime(2026, 10, 5),
                        IconId = 12,
                        UserId = leviId,
                        Username = leviName,
                        UserProfilePictureUrl = leviPic
                    }
                };

                await context.Reviews.AddRangeAsync(reviews);
                await context.SaveChangesAsync();
            }
        }
    }
}