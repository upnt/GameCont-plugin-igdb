using GameCont.Models;

namespace GameCont.Plugin.Igdb;

/// <summary>IGDB の英語名を日本語にする翻訳表</summary>
public static class IgdbTranslations
{
    /// <summary>
    /// IGDB の英語名を日本語にする。翻訳がなければ null。
    /// IGDB には名前の日本語版を取得する仕組みがないため、こちらで翻訳表を持つ。
    /// </summary>
    public static string? Translate(TagKind kind, string englishName)
    {
        if (kind == TagKind.Keyword)
            return Keywords.TryGetValue(NormalizeKeyword(englishName), out var keyword) ? keyword : null;

        var table = kind switch
        {
            TagKind.Genre => Genres,
            TagKind.Theme => Themes,
            TagKind.GameMode => GameModes,
            TagKind.Perspective => Perspectives,
            _ => null,
        };
        return table != null && table.TryGetValue(englishName.Trim(), out var ja) ? ja : null;
    }

    /// <summary>
    /// キーワードの表記ゆれをそろえる（大文字/小文字、ハイフン・下線・スラッシュ、連続した空白）。
    /// 例: "Free-to-Play" と "free to play" を同じものとして扱う。
    /// </summary>
    public static string NormalizeKeyword(string keyword) =>
        string.Join(' ', keyword.ToLowerInvariant()
            .Replace('-', ' ').Replace('_', ' ').Replace('/', ' ')
            .Split(' ', StringSplitOptions.RemoveEmptyEntries));

    static readonly Dictionary<string, string> Genres = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Point-and-click"] = "ポイント＆クリック",
        ["Fighting"] = "格闘",
        ["Shooter"] = "シューター",
        ["Music"] = "音楽",
        ["Platform"] = "プラットフォーマー",
        ["Puzzle"] = "パズル",
        ["Racing"] = "レース",
        ["Real Time Strategy (RTS)"] = "リアルタイムストラテジー",
        ["Role-playing (RPG)"] = "RPG",
        ["Simulator"] = "シミュレーション",
        ["Sport"] = "スポーツ",
        ["Strategy"] = "ストラテジー",
        ["Turn-based strategy (TBS)"] = "ターン制ストラテジー",
        ["Tactical"] = "タクティカル",
        ["Hack and slash/Beat 'em up"] = "ハクスラ・ベルトスクロール",
        ["Quiz/Trivia"] = "クイズ",
        ["Pinball"] = "ピンボール",
        ["Adventure"] = "アドベンチャー",
        ["Indie"] = "インディー",
        ["Arcade"] = "アーケード",
        ["Visual Novel"] = "ビジュアルノベル",
        ["Card & Board Game"] = "カード・ボードゲーム",
        ["MOBA"] = "MOBA",
    };

    static readonly Dictionary<string, string> Themes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Action"] = "アクション",
        ["Fantasy"] = "ファンタジー",
        ["Science fiction"] = "SF",
        ["Horror"] = "ホラー",
        ["Thriller"] = "スリラー",
        ["Survival"] = "サバイバル",
        ["Historical"] = "歴史",
        ["Stealth"] = "ステルス",
        ["Comedy"] = "コメディ",
        ["Business"] = "ビジネス",
        ["Drama"] = "ドラマ",
        ["Non-fiction"] = "ノンフィクション",
        ["Sandbox"] = "サンドボックス",
        ["Educational"] = "教育",
        ["Kids"] = "キッズ",
        ["Open world"] = "オープンワールド",
        ["Warfare"] = "戦争",
        ["Party"] = "パーティー",
        ["4X (explore, expand, exploit, and exterminate)"] = "4X",
        ["Erotic"] = "アダルト",
        ["Mystery"] = "ミステリー",
        ["Romance"] = "恋愛",
    };

    static readonly Dictionary<string, string> GameModes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Single player"] = "シングルプレイヤー",
        ["Multiplayer"] = "マルチプレイヤー",
        ["Co-operative"] = "協力プレイ",
        ["Split screen"] = "画面分割",
        ["Massively Multiplayer Online (MMO)"] = "MMO",
        ["Battle Royale"] = "バトルロイヤル",
    };

    static readonly Dictionary<string, string> Perspectives = new(StringComparer.OrdinalIgnoreCase)
    {
        ["First person"] = "一人称視点",
        ["Third person"] = "三人称視点",
        ["Bird view / Isometric"] = "見下ろし視点",
        ["Side view"] = "横視点",
        ["Text"] = "テキスト",
        ["Auditory"] = "音声",
        ["Virtual Reality"] = "VR",
    };

    /// <summary>
    /// キーワードは数が膨大で、同じ意味でも表記がばらばら（例: pvp / online pvp / competitive / つづり誤りの competitve）。
    /// そこで「タグ名 → 同じ意味の英語キーワード」の同義語表を持ち、どれか 1 つでもあればそのタグを付ける。
    /// 表にないキーワードはタグにしない（英語のキーワードが大量に並ぶのを防ぐ）。
    /// キーワードは <see cref="NormalizeKeyword"/> で表記をそろえてから照合する。
    /// </summary>
    static readonly (string Tag, string[] Synonyms)[] KeywordGroups =
    [
        // 対戦・協力の形式（ジャンルやプレイモードでは区別できないため特に重要）
        ("対人戦", ["pvp", "online pvp", "pvp combat", "player versus player", "player vs player", "competitive",
                  "competitve", "competitive multiplayer", "ranked", "ranked matches", "ranked play",
                  "5v5", "6v6", "4v4", "3v3", "team deathmatch", "deathmatch", "capture the flag", "bomb defusal mode"]),
        ("PvE", ["pve", "player versus environment", "player vs environment"]),
        ("チーム戦", ["team based", "team based multiplayer", "squad based", "squad based shooter", "squad", "squad play"]),
        ("ヒーローシューター", ["hero shooter", "hero based shooter", "hero based", "class based", "class based shooter"]),
        ("タクティカルシューター", ["tactical shooter", "tactical fps"]),
        ("ルーターシューター", ["looter shooter"]),
        ("バトルロイヤル", ["battle royale", "battle royale shooter"]),
        ("eスポーツ", ["esports", "e sports", "electronic sports"]),
        ("オンライン協力", ["online co op", "online coop", "online co operative", "online cooperative"]),
        ("ローカル協力", ["local co op", "local coop", "couch co op", "couch coop"]),
        ("ローカルマルチ", ["local multiplayer", "couch multiplayer", "split screen multiplayer"]),
        ("正体隠匿", ["social deduction", "hidden role", "traitor"]),

        // 遊び方・システム
        ("ローグライク", ["roguelike", "rogue like"]),
        ("ローグライト", ["roguelite", "rogue lite"]),
        ("メトロイドヴァニア", ["metroidvania"]),
        ("ソウルライク", ["soulslike", "souls like", "soulsborne"]),
        ("デッキ構築", ["deckbuilding", "deck building", "deckbuilder", "deck builder"]),
        ("クラフト", ["crafting", "crafting system"]),
        ("拠点建築", ["base building"]),
        ("街づくり", ["city builder", "city building"]),
        ("コロニーシム", ["colony sim", "colony simulation"]),
        ("自動化", ["automation", "factory building"]),
        ("経営", ["management", "business management"]),
        ("タワーディフェンス", ["tower defense", "tower defence"]),
        ("オートバトラー", ["auto battler", "autobattler"]),
        ("グランドストラテジー", ["grand strategy"]),
        ("弾幕", ["bullet hell", "danmaku"]),
        ("自動生成", ["procedural generation", "procedurally generated"]),
        ("パーマデス", ["permadeath", "permanent death"]),
        ("オープンワールド", ["open world"]),
        ("探索", ["exploration"]),
        ("ダンジョン探索", ["dungeon crawler", "dungeon crawl"]),
        ("ターン制バトル", ["turn based combat", "turn based battles"]),
        ("アクションRPG", ["action rpg", "arpg"]),
        ("JRPG", ["jrpg", "japanese rpg"]),
        ("MMORPG", ["mmorpg"]),
        ("3Dプラットフォーマー", ["3d platformer"]),
        ("パズルプラットフォーマー", ["puzzle platformer"]),
        ("リズム", ["rhythm", "rhythm game"]),
        ("カードゲーム", ["card game", "collectible card game", "ccg"]),
        ("恋愛シミュレーション", ["dating sim", "dating simulation"]),
        ("放置ゲーム", ["idle", "idle game", "clicker", "incremental"]),
        ("農業", ["farming", "farming sim"]),
        ("釣り", ["fishing"]),
        ("料理", ["cooking"]),
        ("パルクール", ["parkour"]),
        ("物理演算", ["physics", "physics based"]),
        ("ミリタリー", ["military", "modern warfare"]),
        ("スナイパー", ["sniper"]),
        ("基本無料", ["free to play", "f2p"]),
        ("早期アクセス", ["early access"]),
        ("マルチエンディング", ["multiple endings"]),
        ("ストーリー重視", ["story rich", "story driven"]),
        ("高難度", ["difficult", "challenging", "high difficulty"]),

        // 雰囲気・題材
        ("ドット絵", ["pixel art", "pixel graphics"]),
        ("サバイバルホラー", ["survival horror"]),
        ("心理ホラー", ["psychological horror"]),
        ("ゾンビ", ["zombies", "zombie"]),
        ("ポストアポカリプス", ["post apocalyptic", "post apocalypse"]),
        ("サイバーパンク", ["cyberpunk"]),
        ("スチームパンク", ["steampunk"]),
        ("宇宙", ["space", "outer space"]),
        ("タイムトラベル", ["time travel"]),
        ("海賊", ["pirates", "pirate"]),
        ("忍者", ["ninja", "ninjas"]),
        ("侍", ["samurai"]),
        ("ドラゴン", ["dragons", "dragon"]),
        ("吸血鬼", ["vampire", "vampires"]),
        ("魔法", ["magic"]),
        ("第二次世界大戦", ["world war ii", "world war 2", "ww2", "wwii"]),
        ("第一次世界大戦", ["world war i", "world war 1", "ww1", "wwi"]),
        ("アニメ風", ["anime", "anime style"]),
        ("かわいい", ["cute"]),
        ("リラックス", ["relaxing", "cozy"]),
        ("女性主人公", ["female protagonist"]),
    ];

    static readonly Dictionary<string, string> Keywords = KeywordGroups
        .SelectMany(g => g.Synonyms.Select(s => (Key: NormalizeKeyword(s), g.Tag)))
        .ToDictionary(x => x.Key, x => x.Tag);
}
