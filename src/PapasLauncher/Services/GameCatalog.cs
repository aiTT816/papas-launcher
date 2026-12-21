using PapasLauncher.Models;

namespace PapasLauncher.Services;

/// <summary>
/// The 17-game catalog. Payload files are expected at
/// Payload\{Id}.swf (Chinese) or PayloadEn\{Id}.swf (English) next to the
/// launcher executable; they are not part of this source tree.
/// </summary>
public static class GameCatalog
{
    public static IReadOnlyList<GameInfo> All { get; } = new List<GameInfo>
    {
        new() { Id = "pizzeria",         NameZh = "老爹披萨店",       NameEn = "Papa's Pizzeria",        Year = 2007, Kind = GameKind.Flash,  GlyphZh = "披", GlyphEn = "P", Color1 = "#E86A2C", Color2 = "#B33A1F" },
        new() { Id = "burgeria",         NameZh = "老爹汉堡店",       NameEn = "Papa's Burgeria",        Year = 2010, Kind = GameKind.Flash,  GlyphZh = "汉", GlyphEn = "B", Color1 = "#D99A2B", Color2 = "#9C5A14" },
        new() { Id = "taco_mia",         NameZh = "老爹塔可店",       NameEn = "Papa's Taco Mia!",       Year = 2011, Kind = GameKind.Flash,  GlyphZh = "塔", GlyphEn = "T", Color1 = "#3FA34D", Color2 = "#1F6B33" },
        new() { Id = "freezeria",        NameZh = "老爹冷饮店",       NameEn = "Papa's Freezeria",       Year = 2011, Kind = GameKind.Flash,  GlyphZh = "冷", GlyphEn = "F", Color1 = "#4FA8C9", Color2 = "#256A8A" },
        new() { Id = "pancakeria",       NameZh = "老爹煎饼店",       NameEn = "Papa's Pancakeria",      Year = 2012, Kind = GameKind.Flash,  GlyphZh = "煎", GlyphEn = "P", Color1 = "#C98A4B", Color2 = "#8A5524" },
        new() { Id = "wingeria",         NameZh = "老爹鸡翅店",       NameEn = "Papa's Wingeria",        Year = 2012, Kind = GameKind.Flash,  GlyphZh = "鸡", GlyphEn = "W", Color1 = "#C94F4F", Color2 = "#8A2424" },
        new() { Id = "hotdoggeria",      NameZh = "老爹热狗店",       NameEn = "Papa's Hot Doggeria",    Year = 2012, Kind = GameKind.Flash,  GlyphZh = "热", GlyphEn = "H", Color1 = "#B03A5B", Color2 = "#701F3A" },
        new() { Id = "cupcakeria",       NameZh = "老爹纸杯蛋糕店",   NameEn = "Papa's Cupcakeria",      Year = 2013, Kind = GameKind.Flash,  GlyphZh = "杯", GlyphEn = "C", Color1 = "#D96BA8", Color2 = "#9C3A73" },
        new() { Id = "pastaria",         NameZh = "老爹意面店",       NameEn = "Papa's Pastaria",        Year = 2013, Kind = GameKind.Flash,  GlyphZh = "意", GlyphEn = "P", Color1 = "#7A9E43", Color2 = "#4C6B24" },
        new() { Id = "donuteria",        NameZh = "老爹甜甜圈店",     NameEn = "Papa's Donuteria",       Year = 2014, Kind = GameKind.Flash,  GlyphZh = "甜", GlyphEn = "D", Color1 = "#E08BB0", Color2 = "#A8547E" },
        new() { Id = "cheeseria",        NameZh = "老爹芝士店",       NameEn = "Papa's Cheeseria",       Year = 2015, Kind = GameKind.Flash,  GlyphZh = "芝", GlyphEn = "C", Color1 = "#E3B93B", Color2 = "#A67F14" },
        new() { Id = "bakeria",          NameZh = "老爹烘焙店",       NameEn = "Papa's Bakeria",         Year = 2016, Kind = GameKind.Flash,  GlyphZh = "烘", GlyphEn = "B", Color1 = "#A87B4F", Color2 = "#6E4A28" },
        new() { Id = "sushiria",         NameZh = "老爹寿司店",       NameEn = "Papa's Sushiria",        Year = 2016, Kind = GameKind.Flash,  GlyphZh = "寿", GlyphEn = "S", Color1 = "#4F7AC9", Color2 = "#2A4A8A" },
        new() { Id = "scooperia",        NameZh = "老爹冰淇淋店",     NameEn = "Papa's Scooperia",       Year = 2018, Kind = GameKind.Flash,  GlyphZh = "冰", GlyphEn = "S", Color1 = "#7AC9C0", Color2 = "#3A8A80" },
        new() { Id = "freezeria_deluxe", NameZh = "老爹冷饮店 豪华版", NameEn = "Papa's Freezeria Deluxe", Year = 2023, Kind = GameKind.Deluxe, GlyphZh = "冷", GlyphEn = "F", Color1 = "#5B8DEF", Color2 = "#2E4FA3" },
        new() { Id = "pizzeria_deluxe",  NameZh = "老爹披萨店 豪华版", NameEn = "Papa's Pizzeria Deluxe",  Year = 2024, Kind = GameKind.Deluxe, GlyphZh = "披", GlyphEn = "P", Color1 = "#F07D3A", Color2 = "#C24E14" },
        new() { Id = "mocharia_deluxe",  NameZh = "老爹摩卡店 豪华版", NameEn = "Papa's Mocharia Deluxe",  Year = 2026, Kind = GameKind.Deluxe, GlyphZh = "摩", GlyphEn = "M", Color1 = "#8A5A3B", Color2 = "#54331C" },
    };

    public static GameInfo? Find(string id)
    {
        foreach (GameInfo game in All)
        {
            if (string.Equals(game.Id, id, StringComparison.Ordinal))
            {
                return game;
            }
        }

        return null;
    }
}
