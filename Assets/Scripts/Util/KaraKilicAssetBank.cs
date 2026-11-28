using UnityEngine;

namespace NocturneBlade
{
    public struct SpriteAnimSet
    {
        public Sprite[] Idle;
        public Sprite[] Run;
        public Sprite[] Dash;
        public Sprite[] Attack1;
        public Sprite[] Attack2;
        public Sprite[] Attack3;
        public Sprite[] Lunge;
        public Sprite[] Block;
        public Sprite[] Cast;
        public Sprite[] Hit;
        public Sprite[] Death;

        public bool IsValid => Idle != null && Idle.Length > 0;
    }

    public static class KaraKilicAssetBank
    {
        public static KaraKilicAssets Manifest { get; private set; }

        public static Sprite KeyArtSprite { get; private set; }
        public static Sprite HeroPortrait { get; private set; }
        public static Sprite Boss1Portrait { get; private set; }
        public static Sprite Boss2Portrait { get; private set; }
        public static Sprite ScoutPortrait { get; private set; }

        public static SpriteAnimSet Hero { get; private set; }
        public static SpriteAnimSet Npc1 { get; private set; }
        public static SpriteAnimSet Npc2 { get; private set; }
        public static SpriteAnimSet Npc3 { get; private set; }

        public static Sprite[] FireBall { get; private set; }
        public static Sprite[] FireBreath { get; private set; }

        public static Sprite[] VfxSlashRed { get; private set; }
        public static Sprite[] VfxSlashBlue { get; private set; }
        public static Sprite[] VfxClashRed { get; private set; }
        public static Sprite[] VfxClashBlue { get; private set; }
        public static Sprite[] VfxBurstRed { get; private set; }
        public static Sprite[] VfxBurstBlue { get; private set; }
        public static Sprite[] VfxBurstPurple { get; private set; }

        public static Font PixelFont { get; private set; }
        public static bool PixelFontHasFullTurkish { get; private set; }

        private static bool _loaded;

        public static void EnsureLoaded()
        {
            if (_loaded) return;
            _loaded = true;

            Manifest = Resources.Load<KaraKilicAssets>("KaraKilicAssets");
            if (Manifest == null)
            {
                Debug.LogWarning("[KaraKilic] KaraKilicAssets.asset bulunamadi; KaraKilic > 1. Sahneyi Hazirla calistirin.");
                return;
            }

            if (Manifest.pixelFont != null)
            {
                PixelFont = Manifest.pixelFont;
                PixelFont.RequestCharactersInTexture("ŞİığçöüABC0123", 32, FontStyle.Normal);
                PixelFontHasFullTurkish = PixelFont.HasCharacter('Ş') && PixelFont.HasCharacter('İ') && PixelFont.HasCharacter('ı');
            }

            // Static Key Art removed — loading screen uses live in-game rainy Istanbul cinematography!
            KeyArtSprite = null;
            HeroPortrait = MakeFullSprite(Manifest.heroPortrait, FilterMode.Point);
            Boss1Portrait = CropBustPortrait(Manifest.npc1Idle, 6, 0.503f, 0.56f, 0.34f, 0.50f);
            Boss2Portrait = CropBustPortrait(Manifest.npc3Idle, 10, 0.493f, 0.53f, 0.24f, 0.28f);
            ScoutPortrait = CropBustPortrait(Manifest.npc2Idle, 8, 0.497f, 0.54f, 0.24f, 0.28f);

            if (Manifest.heroFireSwordSheet != null)
            {
                var t = Manifest.heroFireSwordSheet;
                t.filterMode = FilterMode.Point;
                const int cols = 16;
                const int rows = 25;
                float ch = (float)t.height / rows;
                float ppu = (ch / 80f) * 29f;
                var piv = new Vector2(0.378f, 0.20f);

                Hero = new SpriteAnimSet
                {
                    Idle = SliceRow(t, cols, rows, 0, 8, piv, ppu),
                    Run = SliceRow(t, cols, rows, 1, 8, piv, ppu),
                    Dash = SliceRow(t, cols, rows, 4, 7, piv, ppu),
                    Attack1 = SliceRow(t, cols, rows, 9, 5, piv, ppu),
                    Attack2 = SliceRow(t, cols, rows, 10, 4, piv, ppu),
                    Attack3 = SliceRow(t, cols, rows, 11, 4, piv, ppu),
                    Lunge = SliceRow(t, cols, rows, 12, 5, piv, ppu),
                    Block = SliceRow(t, cols, rows, 13, 6, piv, ppu),
                    Cast = SliceRow(t, cols, rows, 18, 8, piv, ppu),
                    Hit = SliceRow(t, cols, rows, 23, 4, piv, ppu),
                    Death = SliceRow(t, cols, rows, 24, 10, piv, ppu)
                };
            }

            FireBall = SliceStrip(Manifest.fireBallSheet, 9, new Vector2(0.5f, 0.5f), 22f);
            FireBreath = SliceStrip(Manifest.fireBreathSheet, 13, new Vector2(0.15f, 0.5f), 42f);

            Npc1 = new SpriteAnimSet
            {
                Idle = SliceStrip(Manifest.npc1Idle, 6, new Vector2(0.503f, 0.088f), 49f),
                Run = SliceStrip(Manifest.npc1Run, 8, new Vector2(0.503f, 0.088f), 49f),
                Attack1 = SliceStrip(Manifest.npc1Attack1, 4, new Vector2(0.503f, 0.088f), 49f),
                Attack2 = SliceStrip(Manifest.npc1Attack2, 4, new Vector2(0.503f, 0.088f), 49f),
                Hit = SliceStrip(Manifest.npc1Hit, 3, new Vector2(0.503f, 0.088f), 49f),
                Death = SliceStrip(Manifest.npc1Death, 9, new Vector2(0.503f, 0.088f), 49f)
            };

            Npc2 = new SpriteAnimSet
            {
                Idle = SliceStrip(Manifest.npc2Idle, 8, new Vector2(0.497f, 0.367f), 25f),
                Run = SliceStrip(Manifest.npc2Run, 8, new Vector2(0.497f, 0.367f), 25f),
                Attack1 = SliceStrip(Manifest.npc2Attack1, 4, new Vector2(0.497f, 0.367f), 25f),
                Attack2 = SliceStrip(Manifest.npc2Attack2, 4, new Vector2(0.497f, 0.367f), 25f),
                Hit = SliceStrip(Manifest.npc2Hit, 4, new Vector2(0.497f, 0.367f), 25f),
                Death = SliceStrip(Manifest.npc2Death, 6, new Vector2(0.497f, 0.367f), 25f)
            };

            Npc3 = new SpriteAnimSet
            {
                Idle = SliceStrip(Manifest.npc3Idle, 10, new Vector2(0.493f, 0.363f), 23f),
                Run = SliceStrip(Manifest.npc3Run, 6, new Vector2(0.493f, 0.363f), 23f),
                Attack1 = SliceStrip(Manifest.npc3Attack1, 4, new Vector2(0.493f, 0.363f), 23f),
                Attack2 = SliceStrip(Manifest.npc3Attack2, 4, new Vector2(0.493f, 0.363f), 23f),
                Attack3 = SliceStrip(Manifest.npc3Attack3, 5, new Vector2(0.493f, 0.363f), 23f),
                Hit = SliceStrip(Manifest.npc3Hit, 3, new Vector2(0.493f, 0.363f), 23f),
                Death = SliceStrip(Manifest.npc3Death, 9, new Vector2(0.493f, 0.363f), 23f)
            };

            // 100% Original Procedural 7-Frame Pixel-Art VFX Sheets (zero external copyright risk!)
            VfxSlashRed = CyberArt.GetProcSlashVfx("vfx_slash_red", NocturneConfig.NeonPink, NocturneConfig.NeonGold);
            VfxSlashBlue = CyberArt.GetProcSlashVfx("vfx_slash_blue", NocturneConfig.NeonCyan, Color.white);
            VfxClashRed = CyberArt.GetProcClashVfx("vfx_clash_red", NocturneConfig.NeonGold, Color.white);
            VfxClashBlue = CyberArt.GetProcClashVfx("vfx_clash_blue", NocturneConfig.NeonCyan, NocturneConfig.NeonGold);
            VfxBurstRed = CyberArt.GetProcBurstVfx("vfx_burst_red", NocturneConfig.EmberOrange, NocturneConfig.NeonGold);
            VfxBurstBlue = CyberArt.GetProcBurstVfx("vfx_burst_blue", NocturneConfig.NeonCyan, Color.white);
            VfxBurstPurple = CyberArt.GetProcBurstVfx("vfx_burst_purple", NocturneConfig.CyberPurple, NocturneConfig.NeonPink);
        }

        private static Sprite MakeFullSprite(Texture2D tex, FilterMode mode)
        {
            if (tex == null) return null;
            tex.filterMode = mode;
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        private static Sprite CropBustPortrait(Texture2D strip, int frames, float cxNorm, float cyNorm, float wNorm, float hNorm)
        {
            if (strip == null || frames <= 0) return null;
            strip.filterMode = FilterMode.Point;
            float cellW = (float)strip.width / frames;
            float cellH = strip.height;
            float rw = Mathf.Clamp(cellW * wNorm, 8f, cellW);
            float rh = Mathf.Clamp(cellH * hNorm, 8f, cellH);
            float rx = Mathf.Clamp(cellW * cxNorm - rw * 0.5f, 0f, cellW - rw);
            float ry = Mathf.Clamp(cellH * cyNorm - rh * 0.5f, 0f, cellH - rh);
            return Sprite.Create(strip, new Rect(rx, ry, rw, rh), new Vector2(0.5f, 0.5f), Mathf.Max(rw, rh), 0, SpriteMeshType.FullRect);
        }

        private static Sprite[] SliceRow(Texture2D tex, int totalCols, int totalRows, int rowFromTop, int count, Vector2 pivot, float ppu)
        {
            if (tex == null) return null;
            float cw = (float)tex.width / totalCols;
            float ch = (float)tex.height / totalRows;
            float y = tex.height - (rowFromTop + 1) * ch;
            var arr = new Sprite[count];
            for (int c = 0; c < count; c++)
                arr[c] = Sprite.Create(tex, new Rect(c * cw, y, cw, ch), pivot, ppu, 0, SpriteMeshType.FullRect);
            return arr;
        }

        private static Sprite[] SliceStrip(Texture2D tex, int frames, Vector2 pivot, float ppu)
        {
            if (tex == null || frames <= 0) return null;
            tex.filterMode = FilterMode.Point;
            float cw = (float)tex.width / frames;
            float ch = tex.height;
            var arr = new Sprite[frames];
            for (int i = 0; i < frames; i++)
                arr[i] = Sprite.Create(tex, new Rect(i * cw, 0, cw, ch), pivot, ppu, 0, SpriteMeshType.FullRect);
            return arr;
        }

        private static Sprite[] SliceGrid(Texture2D tex, int cols, int rows, int takeCount, float ppu)
        {
            if (tex == null) return null;
            tex.filterMode = FilterMode.Point;
            float cw = (float)tex.width / cols;
            float ch = (float)tex.height / rows;
            var arr = new Sprite[takeCount];
            int idx = 0;
            for (int r = 0; r < rows && idx < takeCount; r++)
            {
                float y = tex.height - (r + 1) * ch;
                for (int c = 0; c < cols && idx < takeCount; c++)
                    arr[idx++] = Sprite.Create(tex, new Rect(c * cw, y, cw, ch), new Vector2(0.5f, 0.5f), ppu, 0, SpriteMeshType.FullRect);
            }
            return arr;
        }
    }
}
