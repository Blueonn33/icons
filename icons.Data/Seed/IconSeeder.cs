using icons.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace icons.Data.Seed
{
    public class IconSeeder
    {
        public static async Task SeedIconsAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            if (!await context.Icons.AnyAsync())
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

                var icons = new List<Icon>
                {
                    new Icon
                    {
                        PublishedTime = new DateTime(2026, 8, 10),
                        AverageRating = 4.5,
                        Description = "Mikasa Ackerman е един от най-силните бойци в разузнавателния корпус, известна с хладнокръвието си, изключителните си бойни умения и безграничната си лоялност.",
                        ImageUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fi.pinimg.com%2Foriginals%2Fc0%2F19%2Faa%2Fc019aab4275a5f836e5ceff8f3326ead.jpg&f=1&nofb=1&ipt=8cf2ac7d065131b4001227987517ba8529d7ca95528fbd115c5cc02eee0b5c6c&ipo=images",
                        Title = "Mikasa Ackerman",
                        UserId = leviId,
                        Username = leviName,
                        UserProfilePictureUrl = leviPic
                    },
                    new Icon
                    {
                        PublishedTime = new DateTime(2026, 8, 14),
                        AverageRating = 3.5,
                        Description = "Nozel Silva е капитан на отряда на сребърните орли и най-големият брат в рода си, владеещ магията на живака с прецизност и аристократична сдържаност.",
                        ImageUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Ftse3.mm.bing.net%2Fth%2Fid%2FOIP.CWqpTEpbBrj0mQA5pjTXYgHaFC%3Fr%3D0%26pid%3DApi&f=1&ipt=97d6fa3b6610daebe0e8c6f36e4bfc4cbf8caafab57cde964bf6a60ff97391bd&ipo=images",
                        Title = "Nozel Silva",
                        UserId = noelleId,
                        Username = noelleName,
                        UserProfilePictureUrl = noellePic
                    },
                    new Icon
                    {
                        PublishedTime = new DateTime(2026, 8, 18),
                        AverageRating = 4.67,
                        Description = "Rukia Kuchiki е жнец на души с леден меч, която преминава през сериозно израстване и се превръща в капитан в обществото на душите.",
                        ImageUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwallpapers.com%2Fimages%2Fhd%2Frukia-kuchiki-1440-x-1080-wallpaper-ia3dgk4161a57bmp.jpg&f=1&nofb=1&ipt=396eefa87eae8bc3010e80c2eb229c889ef4c9350687f20413b9a71e01bd1906&ipo=images",
                        Title = "Rukia Kuchiki",
                        UserId = adminId,
                        Username = adminName,
                        UserProfilePictureUrl = adminPic
                    },
                    new Icon
                    {
                        PublishedTime = new DateTime(2026, 8, 22),
                        AverageRating = 4.33,
                        Description = "Cha Hae-In е ловец от най-висок ранг и вицекапитан на гилдията на ловците, отличаваща се с изключителна скорост, фехтовка и силно чувство за справедливост.",
                        ImageUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwallpaperaccess.com%2Ffull%2F8165414.jpg&f=1&nofb=1&ipt=f707d08c3a8791783c4815c1cb1f112b62bfa9d19c065267a870f993b2014d6a&ipo=images",
                        Title = "Cha Hae-In",
                        UserId = jinwooId,
                        Username = jinwooName,
                        UserProfilePictureUrl = jinwooPic
                    },
                    new Icon
                    {
                        PublishedTime = new DateTime(2026, 8, 26),
                        AverageRating = 3.67,
                        Description = "Fuegoleon Vermillion е капитан на алените лъвове, носител на магията на огъня и символ на чест, смелост и истинско лидерство.",
                        ImageUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Ffictionhorizon.com%2Fwp-content%2Fuploads%2F2022%2F02%2FFuegoleon-Vermillion-1024x576.jpg&f=1&nofb=1&ipt=6534ed1551be367767d6096b41f56b4484327e0ed54c4ad07856ea96fa4b5799&ipo=images",
                        Title = "Fuegoleon Vermillion",
                        UserId = noelleId,
                        Username = noelleName,
                        UserProfilePictureUrl = noellePic
                    },
                    new Icon
                    {
                        PublishedTime = new DateTime(2026, 8, 30),
                        AverageRating = 2.5,
                        Description = "Mimosa Vermillion е магьосник от златната зора с изключителни лечебни и сензорни умения, винаги готова да подкрепи съотборниците си.",
                        ImageUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwallpapers.com%2Fimages%2Fhd%2Fmimosa-vermillion-anime-portrait-ethrnv1hg3ktjz6e.jpg&f=1&nofb=1&ipt=50c36bb5b8ec72c5215a123b73933596ebc5ee43cf6405035c6720cf2a946bfd&ipo=images",
                        Title = "Mimosa Vermillion",
                        UserId = marinId,
                        Username = marinName,
                        UserProfilePictureUrl = marinPic
                    },
                    new Icon
                    {
                        PublishedTime = new DateTime(2026, 9, 4),
                        AverageRating = 3.25,
                        Description = "Eren Yeager е главният герой в историята зад стените, воден от непоколебимия си стремеж към свобода и защита на близките си.",
                        ImageUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwallpapers.com%2Fimages%2Fhd%2Feren-yeager-pfp-with-cloudy-sky-p4ff16eninzqrgui.jpg&f=1&nofb=1&ipt=2a405e9fc276e2affdd8bed97c5228f301177b120373b9c380c22cf8946845ab&ipo=images",
                        Title = "Eren Yeager",
                        UserId = leviId,
                        Username = leviName,
                        UserProfilePictureUrl = leviPic
                    },
                    new Icon
                    {
                        PublishedTime = new DateTime(2026, 9, 9),
                        AverageRating = 4.75,
                        Description = "Byakuya Kuchiki е двадесет и осмият глава на благородния си род и капитан на шести отряд, прочут с хладнокръвието си и безупречната си техника.",
                        ImageUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Ftse1.mm.bing.net%2Fth%2Fid%2FOIP.ZpKhuSbmotjFBPNtW82ctAHaNK%3Fr%3D0%26pid%3DApi&f=1&ipt=aca92d345b26d3fbc91f27fe1703d8c8dd5159a802b2f4938e22635eff5e7d5b&ipo=images",
                        Title = "Byakuya Kuchiki",
                        UserId = adminId,
                        Username = adminName,
                        UserProfilePictureUrl = adminPic
                    },
                    new Icon
                    {
                        PublishedTime = new DateTime(2026, 9, 14),
                        AverageRating = 2.75,
                        Description = "Noelle Silva произхожда от кралски род и като член на черните бикове овладява мощна водна магия и преодолява всички съмнения в себе си.",
                        ImageUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Frare-gallery.com%2Fuploads%2Fposts%2F1193612-Black-Clover-anime-girls-Noelle-Silva.jpg&f=1&nofb=1&ipt=4837587a18713cccd8b877ca4b8847598b261745ac9b3e326b4a0b2c913590bd&ipo=images",
                        Title = "Noelle Silva",
                        UserId = noelleId,
                        Username = noelleName,
                        UserProfilePictureUrl = noellePic
                    },
                    new Icon
                    {
                        PublishedTime = new DateTime(2026, 9, 20),
                        AverageRating = 4.25,
                        Description = "Reze е мистериозна и харизматична героиня, съчетаваща непринудено очарование с разрушителна бойна сила.",
                        ImageUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwallpapers.com%2Fimages%2Fhd%2Freze-the-bomb-devil-from-chainsaw-man-manga-ibmo07tkzllacewy.jpg&f=1&nofb=1&ipt=5f74d2f4c521c2243d6e3c472efa632449ee9e79e6da0b02df5577b9c65af807&ipo=images",
                        Title = "Reze",
                        UserId = rezeId,
                        Username = rezeName,
                        UserProfilePictureUrl = rezePic
                    },
                    new Icon
                    {
                        PublishedTime = new DateTime(2026, 9, 25),
                        AverageRating = 3.8,
                        Description = "Orihime Inoue е дружелюбна, оптимистична и грижовна героиня с изключителни лечебни и защитни способности, готова винаги да помогне на приятелите си.",
                        ImageUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fi.pinimg.com%2F736x%2F51%2Fd6%2Fa4%2F51d6a4428a1bb66660820f4e85ff457f.jpg&f=1&nofb=1&ipt=8c241cb7e8dbf4c8596b3b6ba1a9ba8372f1ad35fe658bd2dd136055085e39c8&ipo=images",
                        Title = "Orihime Inoue",
                        UserId = adminId,
                        Username = adminName,
                        UserProfilePictureUrl = adminPic
                    },
                    new Icon
                    {
                        PublishedTime = new DateTime(2026, 9, 30),
                        AverageRating = 4.6,
                        Description = "Marin Kitagawa е жизнерадостна, открита и артистична ученичка, която преследва с ентусиазъм страстта си към костюмите и фотографията.",
                        ImageUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwallpapers.com%2Fimages%2Fhd%2Fmarin-kitagawa-with-classmates-tsntnyks79xm0ztn.jpg&f=1&nofb=1&ipt=2381efcc044e2ccf662e8189750f2bf1859bc0ee941df0ac1b4fd5d23d212c60&ipo=images",
                        Title = "Marin Kitagawa",
                        UserId = marinId,
                        Username = marinName,
                        UserProfilePictureUrl = marinPic
                    }
                };

                await context.Icons.AddRangeAsync(icons);
                await context.SaveChangesAsync();
            }
        }
    }
}