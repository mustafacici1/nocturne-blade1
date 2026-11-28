using System;
using UnityEngine;

namespace NocturneBlade
{
    public enum GameState
    {
        Menu,
        Playing,
        Paused,
        GameOver
    }

    public enum EnemyArchetype
    {
        Thug = 0,
        Shooter = 1,
        Tank = 2,
        Ninja = 3,
        BossDemirYeniceri = 4, // Boss 1 (100, 300, 500...)
        BossGolgeAga = 5       // Boss 2 (200, 400, 600...)
    }

    public enum KatanaId { Yatagan = 0, Turkuaz = 1, Zulfikar = 3 }
    public enum GunId { Pistov = 0, Balyoz = 1, Atmaca = 2 }
    public enum ChipId { Nazar = 0, Refleks = 1, Bozkurt = 2 }

    [Serializable]
    public struct GearDef
    {
        public int Index;
        public string Name;
        public string ShortTag;
        public int PriceGold;       // High aspirational Gold cost to unlock (0 = starter)
        public Color Accent;
        public float Stat1;         // Power bar 0..1
        public float Stat2;         // Range / Utility bar 0..1
        public float Stat3;         // Speed / Special bar 0..1
        // Concrete gameplay bonuses (scaled further by Upgrade Level 1..5!)
        public float ReachMult;
        public int ExtraDamage;
        public float SpecialMult;
        public int ExtraAmmo;
        public int FireSpread;      // 1, 3, or 5
        public int FireStyle;       // 0=Amber/Orange, 1=Cyan, 2=Purple
        public float StaminaMult;
        public float GoldMult;
        public bool StartBonusShield;
        public bool WideParry;
    }

    [Serializable]
    public struct IapPackDef
    {
        public string ProductId;
        public string Title;
        public string Badge;
        public int GoldAmount;
        public string PriceLabel;
        public bool RemovesAds;
        public Color Accent;
    }

    public struct StreetObstacle
    {
        public Vector2 Center;
        public Vector2 HalfSize;
        public int Kind; // 0 = Simitci Cart, 1 = Vending Machine, 2 = Cay/Bufe Kiosk, 3 = Street Barrier
        public Color GlowColor;
    }

    public static class NocturneConfig
    {
        // Expanded 2.5D Beat-'em-Up Midnight Paris 2121 Boulevard (56 x 13.6 sprawling neon street!)
        public const float ArenaHalfW = 28.0f;
        public const float ArenaHalfH = 6.8f;
        public const float CameraOrtho = 7.4f; // Frames rich midnight boulevard + Haussmann skyline & passing cars!
        public const int KillsPerBoss = 100;
        public const int MaxItemLevel = 5;
        public const int ItemsPerCategory = 9; // 9 x 3 = 27 Upgradeable Items!

        // Cohesive Paris 2121 HUD Theme (Unified Deep Violet + Soft Lavender + Crimson accents)
        public static readonly Color HudPrimary = Hex("#A855F7");
        public static readonly Color HudBright  = Hex("#D8B4FE");
        public static readonly Color HudPanel   = new Color(0.05f, 0.04f, 0.09f, 0.86f);
        public static readonly Color HudBorder  = new Color(0.66f, 0.34f, 0.98f, 0.62f);

        // Futuristic Neon Purple & Emerald Green Paris 2121 Palette!
        public static readonly Color NeonPink = Hex("#E61945");
        public static readonly Color NeonCyan = Hex("#00E5C4");
        public static readonly Color NeonGold = Hex("#F59E0B");
        public static readonly Color BloodRed = Hex("#B80626");
        public static readonly Color Obsidian = Hex("#05040A");
        public static readonly Color CyberPurple = Hex("#A855F7");
        public static readonly Color AcidGreen = Hex("#10F57A");
        public static readonly Color EmberOrange = Hex("#EA580C");
        public static readonly Color SteelSilver = Hex("#CBD5E1");

        public static readonly StreetObstacle[] Obstacles =
        {
            new StreetObstacle { Center = new Vector2(-20.2f,  4.8f), HalfSize = new Vector2(1.40f, 0.72f), Kind = 0, GlowColor = CyberPurple },
            new StreetObstacle { Center = new Vector2( -8.6f,  5.0f), HalfSize = new Vector2(1.30f, 0.52f), Kind = 3, GlowColor = AcidGreen },
            new StreetObstacle { Center = new Vector2(  9.4f,  5.0f), HalfSize = new Vector2(1.00f, 0.72f), Kind = 1, GlowColor = CyberPurple },
            new StreetObstacle { Center = new Vector2( 20.6f,  4.8f), HalfSize = new Vector2(1.60f, 0.76f), Kind = 2, GlowColor = AcidGreen },
            new StreetObstacle { Center = new Vector2(-19.5f, -4.9f), HalfSize = new Vector2(1.00f, 0.72f), Kind = 1, GlowColor = AcidGreen },
            new StreetObstacle { Center = new Vector2( -2.4f, -5.2f), HalfSize = new Vector2(1.35f, 0.52f), Kind = 3, GlowColor = CyberPurple },
            new StreetObstacle { Center = new Vector2( 17.8f, -4.9f), HalfSize = new Vector2(1.40f, 0.72f), Kind = 0, GlowColor = CyberPurple }
        };

        public static Vector2 ResolveObstacles(Vector2 pos, float radius)
        {
            for (int i = 0; i < Obstacles.Length; i++)
            {
                var o = Obstacles[i];
                float dx = pos.x - o.Center.x;
                float dy = pos.y - o.Center.y;
                float px = (o.HalfSize.x + radius) - Mathf.Abs(dx);
                float py = (o.HalfSize.y + radius) - Mathf.Abs(dy);
                if (px > 0f && py > 0f)
                {
                    if (px < py) pos.x += dx >= 0f ? px : -px;
                    else pos.y += dy >= 0f ? py : -py;
                }
            }
            return pos;
        }

        public static bool HitsObstacle(Vector2 pos, float pad = 0.1f)
        {
            for (int i = 0; i < Obstacles.Length; i++)
            {
                var o = Obstacles[i];
                if (Mathf.Abs(pos.x - o.Center.x) <= o.HalfSize.x + pad &&
                    Mathf.Abs(pos.y - o.Center.y) <= o.HalfSize.y + pad)
                    return true;
            }
            return false;
        }

        // =========================================================================
        // 27 UPGRADEABLE ITEMS (9 YATAGAN + 9 ALEV + 9 TILSIM) — LV.1 TO LV.5!
        // =========================================================================

        public static readonly GearDef[] Katanas =
        {
            new GearDef { Index = 0, Name = "KARA YATAGAN",    ShortTag = "DENGELI 3'LU KOMBO",         PriceGold = 0,     Accent = SteelSilver, Stat1 = 0.40f, Stat2 = 0.42f, Stat3 = 0.55f, ReachMult = 1.00f, ExtraDamage = 0, SpecialMult = 1.00f, StaminaMult = 1.00f },
            new GearDef { Index = 1, Name = "TURKUAZ KILIC",   ShortTag = "+%20 UZUN MENZIL",           PriceGold = 350,   Accent = NeonCyan,    Stat1 = 0.48f, Stat2 = 0.64f, Stat3 = 0.58f, ReachMult = 1.20f, ExtraDamage = 0, SpecialMult = 1.05f, StaminaMult = 1.00f },
            new GearDef { Index = 2, Name = "ALEVLI PALA",     ShortTag = "YAKICI AGIR DARBE",          PriceGold = 900,   Accent = EmberOrange, Stat1 = 0.62f, Stat2 = 0.56f, Stat3 = 0.62f, ReachMult = 1.12f, ExtraDamage = 1, SpecialMult = 1.10f, StaminaMult = 1.00f },
            new GearDef { Index = 3, Name = "ZULFIKAR",        ShortTag = "+%35 HIZLI OZEL GUC",        PriceGold = 1800,  Accent = NeonPink,    Stat1 = 0.68f, Stat2 = 0.65f, Stat3 = 0.85f, ReachMult = 1.18f, ExtraDamage = 1, SpecialMult = 1.35f, StaminaMult = 1.05f },
            new GearDef { Index = 4, Name = "SELCUKLU KILICI", ShortTag = "GENIS HILAL TARAMA",         PriceGold = 3500,  Accent = NeonGold,    Stat1 = 0.72f, Stat2 = 0.82f, Stat3 = 0.74f, ReachMult = 1.32f, ExtraDamage = 1, SpecialMult = 1.25f, StaminaMult = 1.08f },
            new GearDef { Index = 5, Name = "DEMIR YENICERI",  ShortTag = "ZIRH KIRAN +2 HASAR",        PriceGold = 6500,  Accent = BloodRed,    Stat1 = 0.86f, Stat2 = 0.72f, Stat3 = 0.72f, ReachMult = 1.24f, ExtraDamage = 2, SpecialMult = 1.25f, StaminaMult = 1.05f },
            new GearDef { Index = 6, Name = "BOZKURT DISI",    ShortTag = "SERI KESIS & AZ STAMINA",    PriceGold = 11000, Accent = AcidGreen,   Stat1 = 0.82f, Stat2 = 0.78f, Stat3 = 0.96f, ReachMult = 1.28f, ExtraDamage = 2, SpecialMult = 1.38f, StaminaMult = 1.25f },
            new GearDef { Index = 7, Name = "KIZIL HILAL",     ShortTag = "DEV MENZIL & INFAZ",         PriceGold = 18000, Accent = CyberPurple, Stat1 = 0.92f, Stat2 = 0.94f, Stat3 = 0.88f, ReachMult = 1.42f, ExtraDamage = 2, SpecialMult = 1.45f, StaminaMult = 1.18f },
            new GearDef { Index = 8, Name = "SULTAN KIYAMETI", ShortTag = "EFSANEVI: MAX GUC & MENZIL", PriceGold = 30000, Accent = NeonGold,    Stat1 = 1.00f, Stat2 = 1.00f, Stat3 = 1.00f, ReachMult = 1.50f, ExtraDamage = 3, SpecialMult = 1.60f, StaminaMult = 1.30f }
        };

        public static readonly GearDef[] Guns =
        {
            new GearDef { Index = 0, Name = "ALEV TOPU",       ShortTag = "DELICI ALEV KURESI",         PriceGold = 0,     Accent = NeonGold,    Stat1 = 0.42f, Stat2 = 0.45f, Stat3 = 0.45f, ExtraDamage = 0, ExtraAmmo = 0, FireSpread = 1, FireStyle = 0 },
            new GearDef { Index = 1, Name = "MAVI PLAZMA",     ShortTag = "3'LU MAVI ALEV YELPAZESI",   PriceGold = 400,   Accent = NeonCyan,    Stat1 = 0.56f, Stat2 = 0.58f, Stat3 = 0.52f, ExtraDamage = 0, ExtraAmmo = 0, FireSpread = 3, FireStyle = 1 },
            new GearDef { Index = 2, Name = "MOR KIYAMET",     ShortTag = "5 MERMI SERI MOR ALEV",      PriceGold = 950,   Accent = CyberPurple, Stat1 = 0.58f, Stat2 = 0.62f, Stat3 = 0.76f, ExtraDamage = 0, ExtraAmmo = 2, FireSpread = 1, FireStyle = 2 },
            new GearDef { Index = 3, Name = "KOR YAGMURU",     ShortTag = "HIZLI 4 MERMI KIVILCIM",     PriceGold = 2000,  Accent = EmberOrange, Stat1 = 0.68f, Stat2 = 0.68f, Stat3 = 0.82f, ExtraDamage = 1, ExtraAmmo = 1, FireSpread = 1, FireStyle = 0 },
            new GearDef { Index = 4, Name = "EJDER NEFESI",    ShortTag = "AGIR DELICI +2 HASAR",       PriceGold = 3800,  Accent = BloodRed,    Stat1 = 0.82f, Stat2 = 0.74f, Stat3 = 0.68f, ExtraDamage = 2, ExtraAmmo = 1, FireSpread = 1, FireStyle = 0 },
            new GearDef { Index = 5, Name = "BUZUL ALEV",      ShortTag = "3'LU GENIS PLAZMA ATISI",    PriceGold = 7000,  Accent = NeonCyan,    Stat1 = 0.80f, Stat2 = 0.86f, Stat3 = 0.78f, ExtraDamage = 1, ExtraAmmo = 1, FireSpread = 3, FireStyle = 1 },
            new GearDef { Index = 6, Name = "GUNES PATLAMASI", ShortTag = "3'LU DEV KOR & +2 HASAR",    PriceGold = 12000, Accent = NeonGold,    Stat1 = 0.90f, Stat2 = 0.88f, Stat3 = 0.84f, ExtraDamage = 2, ExtraAmmo = 2, FireSpread = 3, FireStyle = 0 },
            new GearDef { Index = 7, Name = "KARANLIK BURC",   ShortTag = "5'LI MOR KIYAMET YELPAZESI", PriceGold = 19500, Accent = CyberPurple, Stat1 = 0.94f, Stat2 = 0.95f, Stat3 = 0.92f, ExtraDamage = 2, ExtraAmmo = 2, FireSpread = 5, FireStyle = 2 },
            new GearDef { Index = 8, Name = "CEHENNEM TOPU",   ShortTag = "EFSANEVI: 5'LI & +3 HASAR",  PriceGold = 32000, Accent = NeonPink,    Stat1 = 1.00f, Stat2 = 1.00f, Stat3 = 1.00f, ExtraDamage = 3, ExtraAmmo = 3, FireSpread = 5, FireStyle = 0 }
        };

        public static readonly GearDef[] Chips =
        {
            new GearDef { Index = 0, Name = "NAZAR KALKANI",   ShortTag = "25 KILL'DE +1 KALKAN",       PriceGold = 0,     Accent = NeonCyan,    Stat1 = 0.45f, Stat2 = 0.40f, Stat3 = 0.45f, StaminaMult = 1.00f, GoldMult = 1.00f, SpecialMult = 1.00f },
            new GearDef { Index = 1, Name = "REFLEKS TILSIMI", ShortTag = "GENIS [E] BLOK & YAVASLAT",  PriceGold = 380,   Accent = NeonGold,    Stat1 = 0.52f, Stat2 = 0.65f, Stat3 = 0.60f, StaminaMult = 1.08f, GoldMult = 1.00f, SpecialMult = 1.05f, WideParry = true },
            new GearDef { Index = 2, Name = "BOZKURT OFKESI",  ShortTag = "+%35 HIZLI STAMINA",         PriceGold = 920,   Accent = NeonPink,    Stat1 = 0.60f, Stat2 = 0.58f, Stat3 = 0.78f, StaminaMult = 1.35f, GoldMult = 1.00f, SpecialMult = 1.10f },
            new GearDef { Index = 3, Name = "ALTIN MIKNATISI", ShortTag = "+%35 ALTIN & UZAKTAN CEK",   PriceGold = 1900,  Accent = NeonGold,    Stat1 = 0.62f, Stat2 = 0.85f, Stat3 = 0.68f, StaminaMult = 1.12f, GoldMult = 1.35f, SpecialMult = 1.12f },
            new GearDef { Index = 4, Name = "OSMANLI ZIRHI",   ShortTag = "BASLANGICTA +1 KALKAN CAN",  PriceGold = 3600,  Accent = SteelSilver, Stat1 = 0.84f, Stat2 = 0.72f, Stat3 = 0.65f, StaminaMult = 1.15f, GoldMult = 1.10f, SpecialMult = 1.15f, StartBonusShield = true },
            new GearDef { Index = 5, Name = "GOLGE ADIMI",     ShortTag = "SERI DASH & GENIS BLOK",     PriceGold = 6800,  Accent = CyberPurple, Stat1 = 0.76f, Stat2 = 0.82f, Stat3 = 0.88f, StaminaMult = 1.45f, GoldMult = 1.15f, SpecialMult = 1.22f, WideParry = true },
            new GearDef { Index = 6, Name = "SULTAN MUHRU",    ShortTag = "+%55 ALTIN & HIZLI OZEL",    PriceGold = 11500, Accent = AcidGreen,   Stat1 = 0.85f, Stat2 = 0.92f, Stat3 = 0.86f, StaminaMult = 1.30f, GoldMult = 1.55f, SpecialMult = 1.35f },
            new GearDef { Index = 7, Name = "KAN BAGI",        ShortTag = "+1 KALKAN & DEV STAMINA",    PriceGold = 18500, Accent = BloodRed,    Stat1 = 0.94f, Stat2 = 0.88f, Stat3 = 0.95f, StaminaMult = 1.60f, GoldMult = 1.30f, SpecialMult = 1.45f, StartBonusShield = true },
            new GearDef { Index = 8, Name = "ANKA TILSIMI",    ShortTag = "EFSANEVI: KALKAN+%75 ALTIN", PriceGold = 31000, Accent = EmberOrange, Stat1 = 1.00f, Stat2 = 1.00f, Stat3 = 1.00f, StaminaMult = 1.75f, GoldMult = 1.75f, SpecialMult = 1.60f, StartBonusShield = true, WideParry = true }
        };

        // Escalating Upgrade Cost (Lv.1 -> Lv.5) for long-term Gold Sink!
        public static int GetUpgradeCost(GearDef def, int currentLevel)
        {
            if (currentLevel >= MaxItemLevel) return 0;
            int baseCost = Mathf.Max(250, def.PriceGold / 2);
            return Mathf.RoundToInt(baseCost * Mathf.Pow(1.85f, currentLevel - 1) / 10f) * 10;
        }

        // Balanced App Store & Google Play Gold Packs (Localized via Loc.PackTitle — ANY pack removes forced ads forever!)
        public static readonly IapPackDef[] GoldPacks =
        {
            new IapPackDef { ProductId = "karakilic_gold_250",  Title = "STREET POUCH",    Badge = "NO ADS",     GoldAmount = 250,  PriceLabel = "19,99 TL",  RemovesAds = true, Accent = SteelSilver },
            new IapPackDef { ProductId = "karakilic_gold_750",  Title = "MERCENARY CHEST", Badge = "POPULAR",    GoldAmount = 750,  PriceLabel = "49,99 TL",  RemovesAds = true, Accent = NeonGold },
            new IapPackDef { ProductId = "karakilic_gold_2000", Title = "SYNDICATE VAULT", Badge = "+35% BONUS", GoldAmount = 2000, PriceLabel = "119,99 TL", RemovesAds = true, Accent = CyberPurple },
            new IapPackDef { ProductId = "karakilic_gold_6000", Title = "PARIS IMPERIAL",  Badge = "BEST VALUE", GoldAmount = 6000, PriceLabel = "299,99 TL", RemovesAds = true, Accent = NeonPink }
        };

        public static Color Hex(string h) => ColorUtility.TryParseHtmlString(h, out Color c) ? c : Color.white;
    }
}
