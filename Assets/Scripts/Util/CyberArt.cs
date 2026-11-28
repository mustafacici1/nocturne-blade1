using System.Collections.Generic;
using UnityEngine;

namespace NocturneBlade
{
    // Crisp Pixel-Art sprite kit (FilterMode.Point) including fine-scaled NPC weapons, Nocturne cut lines,
    // off-screen arrows, and 64x64 hand-crafted upgrade showcase illustrations!
    public static class CyberArt
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();
        private static Material _defaultMat;
        private static Material _additiveMat;

        public static Material DefaultMat
        {
            get
            {
                if (_defaultMat == null)
                {
                    var s = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
                    _defaultMat = new Material(s);
                }
                return _defaultMat;
            }
        }

        public static Material AdditiveMat
        {
            get
            {
                if (_additiveMat == null)
                {
                    var s = Shader.Find("Sarkac/NeonAdditive") ?? Shader.Find("Sprites/Default");
                    _additiveMat = new Material(s);
                }
                return _additiveMat;
            }
        }

        // Combat & World Pixel Sprites (fine pixel density matching Medieval Warrior / Fire Warrior!)
        public static Sprite RectSolid => Get("px_rect", () => MakePixelBox(16, 16, false));
        public static Sprite RectOutlined => Get("px_rect_out", () => MakePixelBox(16, 16, true));
        public static Sprite CircleSoft => Get("px_soft", () => MakePixelGlow(48));
        public static Sprite CircleSharp => Get("px_circle", () => MakePixelCircle(24));
        public static Sprite ShadowOval => Get("px_shadow", () => MakePixelShadow(32, 14));
        public static Sprite KatanaBlade => Get("px_yatagan", () => MakePixelYatagan(48, 16));
        public static Sprite SlashSmear => Get("px_slash", () => MakePixelSlash(64));
        public static Sprite CutLine => Get("px_cutline", () => MakeCutLine(64, 10));
        public static Sprite GuardArc => Get("px_guard", () => MakePixelGuardArc(56));
        public static Sprite CyberPistol => Get("px_pistov_hd", () => MakeFinePistov(36, 20));
        public static Sprite RiotShield => Get("px_shield_hd", () => MakeFineShield(26, 44));
        public static Sprite BulletStreak => Get("px_bullet", () => MakePixelBullet(32, 8));
        public static Sprite ShellCasing => Get("px_shell", () => MakePixelShell(10, 5));
        public static Sprite BloodSplat => Get("px_blood", () => MakePixelBlood(40));
        public static Sprite StarBurst => Get("px_star", () => MakePixelSparkBurst(40));
        public static Sprite ShockRing => Get("px_ring", () => MakePixelRing(56));
        public static Sprite SpawnGateRing => Get("px_gate", () => MakeSpawnGateRing(64));
        public static Sprite RainDrop => Get("px_rain", () => MakePixelRain(4, 24));
        public static Sprite Crosshair => Get("px_cross", () => MakePixelCrosshair(28));
        public static Sprite OffscreenArrow => Get("px_arrow", () => MakeOffscreenArrow(28));
        public static Sprite RainRipple => Get("px_ripple", () => MakeRainRipple(32, 18));
        public static Sprite DangerZone => Get("px_danger", () => MakeDangerZone(48));
        public static Sprite FootSplash => Get("px_footsplash", () => MakeFootSplash(20, 10));
        public static Sprite BloodDrop => Get("px_blooddrop", () => MakeBloodDrop(10));
        public static Sprite GoreHead => Get("px_gorehead", () => MakeGoreHead(20));
        public static Sprite GoreTorso => Get("px_goretorso", () => MakeGoreTorso(26, 20));
        public static Sprite GoldCoin => Get("px_goldcoin", () => MakeGoldCoin(20));

        // Living Neo-Istanbul Street Props & Hand-Crafted Pixel Spectators!
        public static Sprite PropSimitCart => Get("prop_simit", () => MakeSimitCart(64, 64));
        public static Sprite PropVendingMachine => Get("prop_otomat", () => MakeVendingMachine(44, 64));
        public static Sprite PropCayKiosk => Get("prop_cay", () => MakeCayKiosk(72, 64));
        public static Sprite PropBarrier => Get("prop_barrier", () => MakeStreetBarrier(56, 32));
        public static Sprite PropStreetLamp => Get("prop_lamp_ist", () => MakeOrnateStreetLamp(28, 68));
        public static Sprite PropShopAwning => Get("prop_awning_ist", () => MakeShopAwning(72, 36));
        public static Sprite PropSteamGrate => Get("prop_grate", () => MakeSteamGrate(32, 18));
        public static Sprite PropBollard => Get("prop_bollard", () => MakeBollard(16, 28));
        public static Sprite PropParisMetroArch => Get("prop_paris_metro", () => MakeParisMetroArch(76, 52));
        public static Sprite PropEiffelSilhouette => Get("prop_eiffel", () => MakeEiffelSilhouette(72, 136));
        public static Sprite PropCafeTable => Get("prop_bistro_tbl", () => MakeCafeTable(32, 28));
        public static Sprite PropParisMorrisColumn => Get("prop_morris", () => MakeParisMorrisColumn(32, 64));
        public static Sprite PropCyberTotem => Get("prop_cybertotem", () => MakeCyberNeonTotem(26, 62));
        public static Sprite PropCyberCar => Get("prop_cybercar", () => MakeCyberCar(84, 34));
        public static Sprite PropHoverDrone => Get("prop_hoverdrone", () => MakeHoverDrone(34, 22));
        public static Sprite PropParisBench => Get("prop_parisbench", () => MakeParisBench(44, 24));
        public static Sprite PropHazardBeacon => Get("prop_hazardbeacon", () => MakeHazardBeacon(18, 28));
        public static Sprite GetNeonSignSprite(int variant) => Get($"prop_neonsign_{variant % 2}", () => MakeNeonSign(48, 22, variant % 2));
        public static Sprite GetParisBuildingSprite(int variant) => Get($"prop_paris_bld_{variant % 3}", () => MakeParisHaussmannBuilding(72, 96, variant % 3));

        // 100% Original Procedural 7-Frame Pixel-Art Impact & Slash VFX Sheets (replaces slash_effect!)
        private static readonly Dictionary<string, Sprite[]> AnimCache = new Dictionary<string, Sprite[]>();
        public static Sprite[] GetProcSlashVfx(string key, Color primary, Color core) => GetAnim(key, () => MakeProcSlashFrames(48, primary, core));
        public static Sprite[] GetProcClashVfx(string key, Color primary, Color core) => GetAnim(key, () => MakeProcClashFrames(48, primary, core));
        public static Sprite[] GetProcBurstVfx(string key, Color primary, Color core) => GetAnim(key, () => MakeProcBurstFrames(48, primary, core));

        private static Sprite[] GetAnim(string k, System.Func<Sprite[]> fn)
        {
            if (AnimCache.TryGetValue(k, out var a) && a != null) return a;
            a = fn();
            AnimCache[k] = a;
            return a;
        }
        public static Sprite PropSpectator => Get("prop_spec_0", () => MakePixelCitizen(32, 48, 0));
        public static Sprite GetSpectatorSprite(int variant) => Get($"prop_spec_{variant % 4}", () => MakePixelCitizen(32, 48, variant % 4));

        // HUD Icons
        public static Sprite IconHeart => Get("ico_heart", () => MakePixelHeart());
        public static Sprite IconBolt => Get("ico_bolt", () => MakePixelBolt());
        public static Sprite IconAmmo => Get("ico_ammo", () => MakePixelAmmoIcon());
        public static Sprite IconShield => Get("ico_shield", () => MakePixelShieldIcon());
        public static Sprite IconSkull => Get("ico_skull", () => MakePixelSkull());
        public static Sprite IconCrescent => Get("ico_hilal", () => MakePixelCrescent(28));
        public static Sprite IconCrown => Get("ico_crown", () => MakePixelCrown());
        public static Sprite IconExclaim => Get("ico_excl", () => MakePixelExclaim());
        public static Sprite IconNazar => Get("ico_nazar", () => MakePixelNazar(28));

        // 64x64 Detailed Pixel-Art Upgrade Showcase Illustrations (for the rotating pedestal!)
        public static Sprite ArtYatagan => Get("art_yatagan", () => MakeShowcaseSword(64, 0));
        public static Sprite ArtTurkuaz => Get("art_turkuaz", () => MakeShowcaseSword(64, 1));
        public static Sprite ArtZulfikar => Get("art_zulfikar", () => MakeShowcaseSword(64, 2));
        public static Sprite ArtPistov => Get("art_pistov", () => MakeShowcaseGun(64, 0));
        public static Sprite ArtBalyoz => Get("art_balyoz", () => MakeShowcaseGun(64, 1));
        public static Sprite ArtAtmaca => Get("art_atmaca", () => MakeShowcaseGun(64, 2));
        public static Sprite ArtNazar => Get("art_nazar", () => MakeShowcaseTalisman(64, 0));
        public static Sprite ArtRefleks => Get("art_refleks", () => MakeShowcaseTalisman(64, 1));
        public static Sprite ArtBozkurt => Get("art_bozkurt", () => MakeShowcaseTalisman(64, 2));

        // Sharp UI Bars
        public static Sprite SlantFill => Get("ui_slant_fill", () => MakeSlantedBar(64, 24, 8, false));
        public static Sprite SlantBorder => Get("ui_slant_border", () => MakeSlantedBar(64, 24, 8, true));
        public static Sprite SharpBorder => Get("ui_sharp_border", () => MakeSharpBoxBorder(32, 2));

        public static Sprite GetUpgradeArtwork(int category, int index)
        {
            int style = index % 3;
            int tier = index / 3;
            Color accent = category == 0
                ? NocturneConfig.Katanas[Mathf.Clamp(index, 0, NocturneConfig.Katanas.Length - 1)].Accent
                : (category == 1
                    ? NocturneConfig.Guns[Mathf.Clamp(index, 0, NocturneConfig.Guns.Length - 1)].Accent
                    : NocturneConfig.Chips[Mathf.Clamp(index, 0, NocturneConfig.Chips.Length - 1)].Accent);
            return Get($"art_v2_{category}_{index}", () => MakeTieredItemArt(category, style, tier, accent));
        }

        private static Sprite Get(string k, System.Func<Sprite> fn)
        {
            if (Cache.TryGetValue(k, out Sprite s) && s != null) return s;
            s = fn();
            Cache[k] = s;
            return s;
        }

        private static Sprite Build(Texture2D t, float ppu, Vector2 pivot, Vector4 border = default)
        {
            t.Apply(false, false);
            t.filterMode = FilterMode.Point;
            t.wrapMode = TextureWrapMode.Clamp;
            return Sprite.Create(t, new Rect(0, 0, t.width, t.height), pivot, ppu, 0, SpriteMeshType.FullRect, border);
        }

        private static Sprite MakePixelBox(int w, int h, bool outline)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool edge = outline && (x == 0 || y == 0 || x == w - 1 || y == h - 1);
                bool hi = outline && !edge && (y == h - 2 || x == 1);
                px[y * w + x] = edge ? new Color(0.05f, 0.05f, 0.09f, 1f) : (hi ? new Color(1.18f, 1.18f, 1.18f, 1f) : Color.white);
            }
            t.SetPixels(px);
            return Build(t, w, new Vector2(0.5f, 0.5f));
        }

        private static Sprite MakePixelCircle(int s)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float h = s * 0.5f;
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(h, h));
                px[y * s + x] = d <= h - 0.8f ? Color.white : Color.clear;
            }
            t.SetPixels(px);
            return Build(t, s, new Vector2(0.5f, 0.5f));
        }

        private static Sprite MakePixelGlow(int s)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float h = s * 0.5f;
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(h, h)) / h;
                float a = Mathf.Pow(Mathf.Clamp01(1f - d), 2.1f);
                px[y * s + x] = new Color(1, 1, 1, a);
            }
            t.SetPixels(px);
            return Build(t, s * 0.5f, new Vector2(0.5f, 0.5f));
        }

        private static Sprite MakePixelShadow(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float nx = (x + 0.5f) / w * 2f - 1f;
                float ny = (y + 0.5f) / h * 2f - 1f;
                float d = nx * nx + ny * ny;
                px[y * w + x] = d <= 0.92f ? new Color(0.01f, 0.01f, 0.04f, d < 0.55f ? 0.62f : 0.34f) : Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 26f, new Vector2(0.5f, 0.5f));
        }

        // Signature Nocturne white-hot diagonal razor cut line flashed across enemies on hit/kill!
        private static Sprite MakeCutLine(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = Mathf.Abs((x + 0.5f) / w * 2f - 1f);
                float v = Mathf.Abs((y + 0.5f) / h * 2f - 1f);
                float taper = Mathf.Clamp01(1f - u * u);
                float halfH = taper * 0.85f;
                if (v < halfH)
                {
                    float core = v < halfH * 0.45f ? 2.0f : 1.15f;
                    px[y * w + x] = new Color(core, core, core, taper);
                }
                else px[y * w + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 24f, new Vector2(0.5f, 0.5f));
        }

        private static Sprite MakePixelYatagan(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = (float)x / w;
                float v = (float)y / h - 0.5f;
                float curve = Mathf.Sin(u * Mathf.PI * 0.85f) * 0.16f;
                float dy = v - curve;

                bool pommel = x >= 1 && x <= 4 && Mathf.Abs(dy) <= 0.22f;
                bool hilt = x >= 4 && x <= 10 && Mathf.Abs(dy) <= 0.13f;
                bool guard = x >= 10 && x <= 12 && Mathf.Abs(dy) <= 0.34f;
                float widen = (u > 0.62f && u < 0.86f) ? 0.19f : 0.14f;
                float bladeHalf = u > 0.86f ? Mathf.Lerp(widen, 0.02f, (u - 0.86f) / 0.13f) : widen;
                bool blade = x > 12 && x < w - 1 && Mathf.Abs(dy) <= bladeHalf;

                if (blade)
                {
                    bool outline = Mathf.Abs(dy) >= bladeHalf - 0.055f || x == w - 2;
                    px[y * w + x] = outline ? new Color(0.08f, 0.10f, 0.16f, 1f) : (dy > 0f ? new Color(1.4f, 1.5f, 1.6f, 1f) : new Color(0.72f, 0.80f, 0.90f, 1f));
                }
                else if (guard || pommel) px[y * w + x] = new Color(1.0f, 0.75f, 0.15f, 1f);
                else if (hilt) px[y * w + x] = (x % 2 == 0) ? new Color(0.85f, 0.10f, 0.24f, 1f) : new Color(0.15f, 0.12f, 0.16f, 1f);
                else px[y * w + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 34f, new Vector2(0.22f, 0.5f));
        }

        private static Sprite MakePixelSlash(int s)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float h = s * 0.5f;
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 p = (new Vector2(x + 0.5f, y + 0.5f) - new Vector2(h, h)) / h;
                float r = p.magnitude;
                float ang = Mathf.Atan2(p.y, p.x);
                float arc = Mathf.Clamp01(1f - Mathf.Abs(ang) / 1.62f);
                float thick = arc * 0.30f;
                float dist = Mathf.Abs(r - 0.74f);
                if (dist < thick && arc > 0.06f && r < 0.98f)
                {
                    float core = dist < thick * 0.45f ? 2.0f : 1.2f;
                    px[y * s + x] = new Color(core, core, core, dist < thick * 0.68f ? 0.98f : 0.55f);
                }
                else px[y * s + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 30f, new Vector2(0.5f, 0.5f));
        }

        private static Sprite MakePixelGuardArc(int s)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float h = s * 0.5f;
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 p = (new Vector2(x + 0.5f, y + 0.5f) - new Vector2(h, h)) / h;
                float r = p.magnitude;
                float ang = Mathf.Abs(Mathf.Atan2(p.y, p.x));
                if (ang < 1.35f && r > 0.68f && r < 0.95f)
                {
                    bool core = r > 0.78f && r < 0.87f;
                    px[y * s + x] = core ? new Color(1.8f, 1.9f, 2.0f, 0.96f) : new Color(0.95f, 1.15f, 1.3f, 0.58f);
                }
                else px[y * s + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 28f, new Vector2(0.5f, 0.5f));
        }

        // High-density sleek Cyber-Pistol (matches Medieval Warrior pixel density cleanly!)
        private static Sprite MakeFinePistov(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool barrel = x >= 6 && x <= 32 && y >= 10 && y <= 16;
                bool muzzle = x >= 32 && x <= 34 && y >= 11 && y <= 15;
                bool grip = x >= 5 && x <= 12 && y >= 2 && y <= 10;
                bool triggerGuard = x >= 12 && x <= 18 && y >= 7 && y <= 10 && (y == 7 || x == 18);
                bool neonRail = x >= 9 && x <= 29 && y == 13;
                bool edge = (barrel || grip) && (x == 5 || x == 32 || y == 2 || y == 16);

                if (neonRail) px[y * w + x] = new Color(1.0f, 0.78f, 0.18f, 1f);
                else if (muzzle) px[y * w + x] = new Color(1.4f, 0.25f, 0.42f, 1f);
                else if (edge) px[y * w + x] = new Color(0.06f, 0.07f, 0.11f, 1f);
                else if (barrel) px[y * w + x] = y >= 14 ? new Color(0.38f, 0.42f, 0.52f, 1f) : new Color(0.20f, 0.23f, 0.30f, 1f);
                else if (grip) px[y * w + x] = new Color(0.42f, 0.20f, 0.13f, 1f);
                else if (triggerGuard) px[y * w + x] = new Color(0.22f, 0.24f, 0.30f, 1f);
                else px[y * w + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 58f, new Vector2(0.24f, 0.52f));
        }

        // High-density sleek curved Energy Riot Shield (matches Pack 3 Armored Knight cleanly!)
        private static Sprite MakeFineShield(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float ny = (y + 0.5f) / h * 2f - 1f;
                float curveX = (1f - ny * ny) * 3.5f;
                float lx = x - curveX;
                bool body = lx >= 4 && lx <= w - 6 && y >= 3 && y <= h - 4;
                bool rim = body && (lx < 6 || lx > w - 8 || y <= 5 || y >= h - 6);
                bool coreSlit = body && lx >= 9 && lx <= 13 && y >= 10 && y <= h - 11;
                bool outline = (lx >= 3 && lx <= w - 5 && y >= 2 && y <= h - 3) && !body;

                if (coreSlit) px[y * w + x] = new Color(0.05f, 1.45f, 1.65f, 0.96f);
                else if (rim) px[y * w + x] = new Color(0.95f, 0.72f, 0.20f, 1f);
                else if (body) px[y * w + x] = new Color(0.14f, 0.18f, 0.26f, 0.94f);
                else if (outline) px[y * w + x] = new Color(0.04f, 0.05f, 0.09f, 1f);
                else px[y * w + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 56f, new Vector2(0.45f, 0.5f));
        }

        private static Sprite MakePixelBullet(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool mid = y >= 2 && y <= h - 3;
                float fade = (float)x / (w - 1);
                px[y * w + x] = mid ? new Color(1.7f, 1.7f, 1.7f, fade) : (x > w / 2 ? new Color(1.2f, 1.2f, 1.2f, fade * 0.55f) : Color.clear);
            }
            t.SetPixels(px);
            return Build(t, 32f, new Vector2(0.8f, 0.5f));
        }

        private static Sprite MakePixelShell(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                px[y * w + x] = (x < 3) ? new Color(0.85f, 0.55f, 0.12f, 1f) : new Color(1.0f, 0.84f, 0.25f, 1f);
            t.SetPixels(px);
            return Build(t, 36f, new Vector2(0.5f, 0.5f));
        }

        private static Sprite MakePixelBlood(int s)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float h = s * 0.5f;
            var px = new Color[s * s];
            Vector3[] blobs =
            {
                new Vector3(0, 0, 0.34f), new Vector3(0.28f, 0.12f, 0.20f),
                new Vector3(-0.24f, -0.14f, 0.20f), new Vector3(0.12f, -0.32f, 0.14f),
                new Vector3(-0.36f, 0.20f, 0.11f), new Vector3(0.52f, 0.22f, 0.09f),
                new Vector3(-0.48f, -0.34f, 0.08f), new Vector3(0.40f, -0.42f, 0.07f)
            };
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 p = (new Vector2(x + 0.5f, y + 0.5f) - new Vector2(h, h)) / h;
                bool hit = false;
                for (int b = 0; b < blobs.Length; b++)
                    if (Vector2.Distance(p, new Vector2(blobs[b].x, blobs[b].y)) < blobs[b].z) { hit = true; break; }
                px[y * s + x] = hit ? Color.white : Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 28f, new Vector2(0.5f, 0.5f));
        }

        private static Sprite MakePixelSparkBurst(int s)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            int h = s / 2;
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                int dx = Mathf.Abs(x - h), dy = Mathf.Abs(y - h);
                bool cross = (dx <= 1 && dy < h - 1) || (dy <= 1 && dx < h - 1);
                bool diag = Mathf.Abs(dx - dy) <= 1 && dx < h / 2;
                bool core = dx + dy <= 5;
                px[y * s + x] = (cross || diag || core) ? new Color(1.7f, 1.7f, 1.7f, 1f) : Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 28f, new Vector2(0.5f, 0.5f));
        }

        private static Sprite MakePixelRing(int s)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float h = s * 0.5f;
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(h, h));
                px[y * s + x] = (d >= h * 0.80f && d <= h * 0.94f) ? new Color(1.4f, 1.4f, 1.4f, 1f) : Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 32f, new Vector2(0.5f, 0.5f));
        }

        // Glowing dashed Seljuk-cyber spawn gate floor ring!
        private static Sprite MakeSpawnGateRing(int s)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float h = s * 0.5f;
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 p = (new Vector2(x + 0.5f, y + 0.5f) - new Vector2(h, h)) / h;
                float r = p.magnitude;
                float ang = Mathf.Atan2(p.y, p.x);
                bool outer = r >= 0.78f && r <= 0.92f && Mathf.Sin(ang * 8f) > -0.25f;
                bool inner = r >= 0.45f && r <= 0.55f;
                bool center = r < 0.16f;
                px[y * s + x] = (outer || inner || center) ? new Color(1.4f, 1.4f, 1.4f, outer ? 0.92f : 0.65f) : Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 32f, new Vector2(0.5f, 0.5f));
        }

        private static Sprite MakePixelRain(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                px[y * w + x] = (x == 1 || x == 2) ? new Color(0.72f, 0.94f, 1f, Mathf.Sin((float)y / h * Mathf.PI)) : Color.clear;
            t.SetPixels(px);
            return Build(t, 16f, new Vector2(0.5f, 0.5f));
        }

        private static Sprite MakePixelCrosshair(int s)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            int h = s / 2;
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                int dx = Mathf.Abs(x - h), dy = Mathf.Abs(y - h);
                bool tick = (dx <= 0 && dy >= 5 && dy <= 11) || (dy <= 0 && dx >= 5 && dx <= 11);
                bool corner = (dx == 7 && dy >= 5 && dy <= 7) || (dy == 7 && dx >= 5 && dx <= 7);
                bool center = dx <= 1 && dy <= 1;
                px[y * s + x] = (tick || corner || center) ? Color.white : Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 28f, new Vector2(0.5f, 0.5f));
        }

        // Sharp directional triangle arrow pointing RIGHT (+X) for off-screen enemy tracking!
        private static Sprite MakeOffscreenArrow(int s)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            var px = new Color[s * s];
            float h = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float nx = (x + 0.5f) / s;
                float ny = Mathf.Abs((y + 0.5f - h) / h);
                bool inside = nx >= 0.14f && ny <= (1f - nx) * 0.92f && nx <= 0.94f;
                bool notch = nx < 0.34f && ny < (0.34f - nx) * 1.15f;
                bool rim = inside && !notch && (ny > (1f - nx) * 0.92f - 0.13f || nx > 0.82f);
                if (inside && !notch) px[y * s + x] = rim ? new Color(1.4f, 1.4f, 1.4f, 1f) : Color.white;
                else px[y * s + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, s, new Vector2(0.5f, 0.5f));
        }

        // --- 64x64 DETAILED PIXEL-ART UPGRADE SHOWCASE ILLUSTRATIONS ---
        private static Sprite MakeShowcaseSword(int s, int variant)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            var px = new Color[s * s];
            Color accent = variant == 0 ? NocturneConfig.NeonCyan : (variant == 1 ? NocturneConfig.NeonGold : NocturneConfig.NeonPink);
            Color bladeHi = variant == 2 ? new Color(1f, 0.45f, 0.55f, 1f) : (variant == 1 ? new Color(0.45f, 1f, 1f, 1f) : new Color(0.92f, 0.96f, 1f, 1f));
            Color bladeLo = variant == 2 ? new Color(0.55f, 0.08f, 0.18f, 1f) : (variant == 1 ? new Color(0.08f, 0.55f, 0.68f, 1f) : new Color(0.45f, 0.52f, 0.65f, 1f));

            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                // Draw sword diagonally from bottom-left (10,10) to top-right (56,56)
                float dx = x - 12f;
                float dy = y - 12f;
                float along = (dx + dy) * 0.7071f;       // 0..62
                float across = (-dx + dy) * 0.7071f;     // perpendicular
                float curve = Mathf.Sin(Mathf.Clamp01(along / 58f) * Mathf.PI * 0.9f) * (variant == 0 ? 4.5f : 3.2f);
                float d = across - curve;

                bool pommel = along >= -3f && along <= 2f && Mathf.Abs(d) <= 4.2f;
                bool hilt = along > 2f && along <= 13f && Mathf.Abs(d) <= 2.4f;
                bool guard = along > 12f && along <= 16f && Mathf.Abs(d) <= (variant == 2 ? 9.5f : 7.5f);

                float len = variant == 1 ? 60f : 55f;
                float wBlade = (along > len * 0.62f && along < len * 0.88f) ? 4.6f : 3.6f;
                if (along >= len * 0.88f) wBlade = Mathf.Lerp(wBlade, 0.4f, (along - len * 0.88f) / (len * 0.12f));

                bool zulfikarSplit = (variant == 2 && along > len * 0.72f && Mathf.Abs(d) < 1.35f);
                bool blade = along > 16f && along < len && Mathf.Abs(d) <= wBlade && !zulfikarSplit;
                bool outline = along > 15f && along < len + 1.2f && Mathf.Abs(d) <= wBlade + 1.2f && !blade && !zulfikarSplit;
                bool energyCore = blade && Mathf.Abs(d) < 1.15f && along < len * 0.85f;

                if (energyCore) px[y * s + x] = Color.Lerp(accent, Color.white, 0.45f);
                else if (blade) px[y * s + x] = d > 0f ? bladeHi : bladeLo;
                else if (guard || pommel) px[y * s + x] = new Color(1f, 0.78f, 0.20f, 1f);
                else if (hilt) px[y * s + x] = ((int)along % 2 == 0) ? accent : new Color(0.14f, 0.12f, 0.18f, 1f);
                else if (outline) px[y * s + x] = new Color(0.06f, 0.07f, 0.12f, 1f);
                else px[y * s + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, s, new Vector2(0.5f, 0.5f));
        }

        private static Sprite MakeShowcaseGun(int s, int variant)
        {
            // Detailed 64x64 pixel-art Fireball / Plasma Flame / Violet Inferno Orb showcase!
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            var px = new Color[s * s];
            float h = s * 0.5f;
            Color core = variant == 0 ? new Color(1f, 0.92f, 0.35f, 1f) : (variant == 1 ? new Color(0.55f, 1f, 1f, 1f) : new Color(1f, 0.45f, 0.95f, 1f));
            Color mid = variant == 0 ? new Color(1f, 0.42f, 0.06f, 1f) : (variant == 1 ? NocturneConfig.NeonCyan : NocturneConfig.CyberPurple);
            Color outer = variant == 0 ? new Color(0.75f, 0.08f, 0.14f, 1f) : (variant == 1 ? new Color(0.06f, 0.25f, 0.72f, 1f) : new Color(0.45f, 0.04f, 0.35f, 1f));

            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 p = (new Vector2(x + 0.5f, y + 0.5f) - new Vector2(h, h)) / h;
                float r = p.magnitude;
                float ang = Mathf.Atan2(p.y, p.x);
                float flameWobble = Mathf.Sin(ang * (variant == 1 ? 5f : 7f) + r * 6f) * 0.12f;
                float d = r + flameWobble - (p.y > 0f ? p.y * 0.18f : 0f);
                if (d < 0.28f) px[y * s + x] = core;
                else if (d < 0.54f) px[y * s + x] = mid;
                else if (d < 0.76f) px[y * s + x] = outer;
                else px[y * s + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, s, new Vector2(0.5f, 0.5f));
        }

        private static Sprite MakeRainRipple(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float nx = (x + 0.5f) / w * 2f - 1f;
                float ny = (y + 0.5f) / h * 2f - 1f;
                float r = Mathf.Sqrt(nx * nx + ny * ny);
                px[y * w + x] = (r >= 0.74f && r <= 0.94f) ? new Color(0.55f, 0.85f, 1f, 0.75f) : Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 28f, new Vector2(0.5f, 0.5f));
        }

        private static Sprite MakeDangerZone(int s)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            var px = new Color[s * s];
            float h = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 p = (new Vector2(x + 0.5f, y + 0.5f) - new Vector2(h, h)) / h;
                float r = p.magnitude;
                bool rim = r >= 0.82f && r <= 0.96f;
                bool cross = r < 0.82f && (Mathf.Abs(p.x - p.y) < 0.08f || Mathf.Abs(p.x + p.y) < 0.08f);
                if (rim) px[y * s + x] = new Color(1.0f, 0.20f, 0.15f, 0.92f);
                else if (cross) px[y * s + x] = new Color(1.0f, 0.42f, 0.12f, 0.48f);
                else if (r < 0.82f) px[y * s + x] = new Color(0.90f, 0.08f, 0.14f, 0.24f);
                else px[y * s + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 24f, new Vector2(0.5f, 0.5f));
        }

        // Iconic Neo-Istanbul Red-Gold Cyber Simitci Cart!
        private static Sprite MakeSimitCart(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool wheels = (y >= 4 && y <= 14) && ((x >= 12 && x <= 20) || (x >= 44 && x <= 52));
                bool baseCart = x >= 8 && x <= 56 && y >= 12 && y <= 28;
                bool glassCase = x >= 11 && x <= 53 && y >= 28 && y <= 46;
                bool simits = glassCase && y >= 30 && y <= 38 && ((x >= 15 && x <= 23) || (x >= 27 && x <= 35) || (x >= 39 && x <= 47));
                bool awning = x >= 4 && x <= 60 && y >= 47 && y <= 58;
                bool neonTrim = (y == 46 || y == 28) && x >= 8 && x <= 56;

                if (awning) px[y * w + x] = ((x / 6) % 2 == 0) ? new Color(0.84f, 0.10f, 0.22f, 1f) : new Color(0.95f, 0.72f, 0.16f, 1f);
                else if (neonTrim) px[y * w + x] = NocturneConfig.NeonGold;
                else if (simits) px[y * w + x] = new Color(0.88f, 0.56f, 0.14f, 1f);
                else if (glassCase) px[y * w + x] = (x <= 13 || x >= 51) ? new Color(0.20f, 0.22f, 0.30f, 1f) : new Color(0.32f, 0.24f, 0.12f, 0.82f);
                else if (baseCart) px[y * w + x] = (y <= 15 || x <= 10 || x >= 54) ? new Color(0.08f, 0.08f, 0.14f, 1f) : new Color(0.58f, 0.08f, 0.16f, 1f);
                else if (wheels) px[y * w + x] = new Color(0.14f, 0.15f, 0.20f, 1f);
                else px[y * w + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 32f, new Vector2(0.5f, 0.25f));
        }

        // Glowing Cyberpunk Vending Machine (Otomat)
        private static Sprite MakeVendingMachine(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool body = x >= 4 && x <= w - 5 && y >= 4 && y <= h - 4;
                bool edge = body && (x <= 6 || x >= w - 7 || y <= 6 || y >= h - 6);
                bool screen = x >= 9 && x <= w - 14 && y >= 24 && y <= h - 10;
                bool drinks = screen && (y % 7 == 2 || y % 7 == 3) && (x % 5 != 0);
                bool keypad = x >= w - 12 && x <= w - 8 && y >= 24 && y <= 40;
                bool slot = x >= 9 && x <= w - 10 && y >= 10 && y <= 18;

                if (edge) px[y * w + x] = new Color(0.06f, 0.07f, 0.12f, 1f);
                else if (drinks) px[y * w + x] = (y > 40) ? NocturneConfig.NeonPink : NocturneConfig.NeonCyan;
                else if (screen) px[y * w + x] = new Color(0.06f, 0.22f, 0.30f, 1f);
                else if (keypad) px[y * w + x] = (y % 3 == 0) ? NocturneConfig.NeonGold : new Color(0.16f, 0.18f, 0.26f, 1f);
                else if (slot) px[y * w + x] = new Color(0.04f, 0.04f, 0.07f, 1f);
                else if (body) px[y * w + x] = new Color(0.14f, 0.16f, 0.24f, 1f);
                else px[y * w + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 32f, new Vector2(0.5f, 0.22f));
        }

        // Neo-Istanbul Cyber Cay / Bufe Kiosk
        private static Sprite MakeCayKiosk(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool body = x >= 6 && x <= w - 7 && y >= 4 && y <= 46;
                bool window = x >= 12 && x <= w - 13 && y >= 22 && y <= 42;
                bool counter = x >= 8 && x <= w - 9 && y >= 18 && y <= 22;
                bool roof = x >= 2 && x <= w - 3 && y >= 46 && y <= 60;
                bool neonSign = x >= 16 && x <= w - 17 && y >= 51 && y <= 56;

                if (neonSign) px[y * w + x] = ((x / 3) % 2 == 0) ? NocturneConfig.NeonCyan : NocturneConfig.NeonGold;
                else if (roof) px[y * w + x] = (y == 46 || y == 60) ? NocturneConfig.NeonPink : new Color(0.10f, 0.10f, 0.18f, 1f);
                else if (counter) px[y * w + x] = new Color(0.82f, 0.56f, 0.18f, 1f);
                else if (window) px[y * w + x] = new Color(0.45f, 0.28f, 0.10f, 0.92f);
                else if (body) px[y * w + x] = (x <= 9 || x >= w - 10) ? new Color(0.07f, 0.08f, 0.14f, 1f) : new Color(0.16f, 0.18f, 0.26f, 1f);
                else px[y * w + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 34f, new Vector2(0.5f, 0.22f));
        }

        // Detailed 32x48 Hand-Crafted Pixel-Art Neo-Istanbul Street Spectators (4 distinct outfits: Umbrella, Phone Filmer, Cayci, Cyber Punk!)
        private static Sprite MakePixelCitizen(int w, int h, int variant)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color coat = variant == 0 ? new Color(0.20f, 0.24f, 0.34f, 1f)
                : (variant == 1 ? new Color(0.46f, 0.12f, 0.24f, 1f)
                : (variant == 2 ? new Color(0.16f, 0.34f, 0.38f, 1f)
                : new Color(0.28f, 0.16f, 0.38f, 1f)));
            Color accent = variant == 0 ? NocturneConfig.NeonPink
                : (variant == 1 ? NocturneConfig.NeonCyan
                : (variant == 2 ? NocturneConfig.NeonGold
                : NocturneConfig.NeonCyan));

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool boots = (y >= 2 && y <= 6) && ((x >= 10 && x <= 14) || (x >= 17 && x <= 21));
                bool pants = (y >= 6 && y <= 16) && ((x >= 11 && x <= 14) || (x >= 17 && x <= 20));
                bool torso = x >= 8 && x <= 23 && y >= 15 && y <= 31;
                bool torsoEdge = torso && (x == 8 || x == 23 || y == 15 || y == 31);
                bool scarf = x >= 10 && x <= 21 && y >= 28 && y <= 31;
                bool head = x >= 11 && x <= 20 && y >= 31 && y <= 39;
                bool hair = x >= 10 && x <= 21 && y >= 37 && y <= 40;
                bool eyes = x >= 15 && x <= 20 && y >= 34 && y <= 35;

                // Variant 0: Rain Umbrella overhead!
                bool umbrellaShaft = (variant == 0 && x == 22 && y >= 24 && y <= 44);
                bool umbrellaCanopy = (variant == 0 && y >= 41 && y <= 46 && x >= 3 && x <= 29 && ((x - 16) * (x - 16) / 140f + (y - 41) * (y - 41) / 28f <= 1f));
                // Variant 1: Holding glowing cyber-phone filming the street fight!
                bool phoneArm = (variant == 1 && x >= 22 && x <= 27 && y >= 24 && y <= 27);
                bool phoneGlow = (variant == 1 && x >= 26 && x <= 29 && y >= 26 && y <= 31);
                // Variant 2: White-amber Cayci apron!
                bool apron = (variant == 2 && x >= 11 && x <= 20 && y >= 16 && y <= 27);

                if (umbrellaCanopy) px[y * w + x] = (y == 41 || x == 4 || x == 28) ? NocturneConfig.NeonPink : new Color(0.45f, 0.08f, 0.18f, 0.92f);
                else if (umbrellaShaft) px[y * w + x] = new Color(0.55f, 0.58f, 0.68f, 1f);
                else if (phoneGlow) px[y * w + x] = NocturneConfig.NeonCyan;
                else if (phoneArm) px[y * w + x] = coat;
                else if (eyes) px[y * w + x] = accent;
                else if (hair) px[y * w + x] = new Color(0.08f, 0.08f, 0.12f, 1f);
                else if (head) px[y * w + x] = new Color(0.72f, 0.54f, 0.42f, 1f);
                else if (scarf) px[y * w + x] = accent;
                else if (apron) px[y * w + x] = new Color(0.82f, 0.78f, 0.68f, 1f);
                else if (torsoEdge) px[y * w + x] = new Color(0.05f, 0.06f, 0.10f, 1f);
                else if (torso) px[y * w + x] = (x == 15 || x == 16) ? Color.Lerp(coat, accent, 0.35f) : coat;
                else if (pants) px[y * w + x] = new Color(0.11f, 0.12f, 0.18f, 1f);
                else if (boots) px[y * w + x] = new Color(0.06f, 0.06f, 0.09f, 1f);
                else px[y * w + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 32f, new Vector2(0.5f, 0.06f));
        }

        private static Sprite MakeStreetBarrier(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool legs = (y >= 2 && y <= 14) && ((x >= 8 && x <= 13) || (x >= w - 14 && x <= w - 9));
                bool bar = x >= 4 && x <= w - 5 && y >= 14 && y <= 26;
                bool edge = bar && (x <= 5 || x >= w - 6 || y == 14 || y == 26);
                bool lamp = (y >= 26 && y <= 30) && ((x >= 8 && x <= 13) || (x >= w - 14 && x <= w - 9));
                if (lamp) px[y * w + x] = NocturneConfig.NeonGold;
                else if (edge) px[y * w + x] = new Color(0.06f, 0.06f, 0.10f, 1f);
                else if (bar) px[y * w + x] = (((x + y) / 6) % 2 == 0) ? new Color(0.88f, 0.56f, 0.08f, 1f) : new Color(0.14f, 0.15f, 0.22f, 1f);
                else if (legs) px[y * w + x] = new Color(0.18f, 0.20f, 0.26f, 1f);
                else px[y * w + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 30f, new Vector2(0.5f, 0.18f));
        }

        private static Sprite MakeFootSplash(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float nx = (x + 0.5f) / w * 2f - 1f;
                float ny = (y + 0.5f) / h;
                bool arc = Mathf.Abs(nx) > 0.25f && Mathf.Abs(nx) < 0.92f && ny < (1f - Mathf.Abs(nx)) * 1.15f && ((x + y) % 2 == 0);
                px[y * w + x] = arc ? new Color(0.52f, 0.80f, 0.95f, 0.78f) : Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 28f, new Vector2(0.5f, 0.15f));
        }

        private static Sprite MakeBloodDrop(int s)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            var px = new Color[s * s];
            float h = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(h, h)) / h;
                px[y * s + x] = d < 0.85f ? (d < 0.42f ? new Color(0.95f, 0.08f, 0.18f, 1f) : new Color(0.58f, 0.02f, 0.08f, 1f)) : Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 28f, new Vector2(0.5f, 0.5f));
        }

        // Severed pixel head/helmet gib for brutal Nocturne dismemberment kills!
        private static Sprite MakeGoreHead(int s)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            var px = new Color[s * s];
            float h = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float nx = (x + 0.5f - h) / h;
                float ny = (y + 0.5f - h) / h;
                float r = Mathf.Sqrt(nx * nx + ny * ny);
                if (r < 0.72f)
                {
                    if (ny < -0.35f) px[y * s + x] = new Color(0.75f, 0.02f, 0.10f, 1f); // crimson severed base
                    else if (ny > 0.15f) px[y * s + x] = new Color(0.14f, 0.14f, 0.20f, 1f); // dark hair/helmet
                    else px[y * s + x] = new Color(0.68f, 0.48f, 0.36f, 1f);
                }
                else if (r < 0.84f) px[y * s + x] = new Color(0.05f, 0.05f, 0.08f, 1f);
                else px[y * s + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 36f, new Vector2(0.5f, 0.5f));
        }

        // Sliced pixel upper-torso/armor gib for brutal Nocturne dismemberment kills!
        private static Sprite MakeGoreTorso(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool body = x >= 4 && x <= w - 5 && y >= 3 && y <= h - 4 && (x + y * 0.4f < w - 1);
                bool cut = body && (y <= 6 || x >= w - 8);
                bool outline = (x >= 3 && x <= w - 4 && y >= 2 && y <= h - 3) && !body && (x + y * 0.4f < w);
                if (cut) px[y * w + x] = new Color(0.78f, 0.03f, 0.11f, 1f);
                else if (body) px[y * w + x] = (x % 3 == 0) ? new Color(0.26f, 0.24f, 0.32f, 1f) : new Color(0.18f, 0.16f, 0.24f, 1f);
                else if (outline) px[y * w + x] = new Color(0.05f, 0.05f, 0.08f, 1f);
                else px[y * w + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 36f, new Vector2(0.5f, 0.5f));
        }

        private static Sprite MakeShowcaseTalisman(int s, int variant)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            var px = new Color[s * s];
            float h = s * 0.5f;

            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 p = (new Vector2(x + 0.5f, y + 0.5f) - new Vector2(h, h)) / h;
                float r = p.magnitude;
                float ang = Mathf.Atan2(p.y, p.x);

                if (variant == 0) // Ornate Nazar Shield Amulet
                {
                    bool ring = r > 0.72f && r < 0.86f;
                    if (r < 0.22f) px[y * s + x] = new Color(0.05f, 0.06f, 0.14f, 1f);
                    else if (r < 0.42f) px[y * s + x] = NocturneConfig.NeonCyan;
                    else if (r < 0.56f) px[y * s + x] = Color.white;
                    else if (r < 0.72f) px[y * s + x] = new Color(0.06f, 0.28f, 0.86f, 1f);
                    else if (ring) px[y * s + x] = NocturneConfig.NeonGold;
                    else px[y * s + x] = Color.clear;
                }
                else if (variant == 1) // Refleks Tılsımı (Golden Cyber-Hourglass & Guard Crest)
                {
                    bool frame = Mathf.Abs(p.x) < 0.68f && Mathf.Abs(p.y) < 0.76f && (Mathf.Abs(p.y) > 0.62f || Mathf.Abs(p.x) > 0.56f);
                    bool glass = Mathf.Abs(p.x) < Mathf.Abs(p.y) * 0.78f + 0.08f && Mathf.Abs(p.y) < 0.62f;
                    bool glow = r < 0.24f;
                    if (glow) px[y * s + x] = Color.white;
                    else if (frame) px[y * s + x] = NocturneConfig.NeonGold;
                    else if (glass) px[y * s + x] = NocturneConfig.NeonCyan;
                    else px[y * s + x] = Color.clear;
                }
                else // Bozkurt Öfkesi (Crimson-Cyan Seljuk Star & Fang Crest)
                {
                    float oct1 = Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.y));
                    float oct2 = (Mathf.Abs(p.x) + Mathf.Abs(p.y)) * 0.7071f;
                    bool star = Mathf.Min(oct1, oct2) < 0.72f;
                    bool inner = r < 0.42f;
                    bool fangs = inner && Mathf.Abs(p.x) < 0.24f && p.y < 0.15f && Mathf.Abs(Mathf.Abs(p.x) - 0.14f) < 0.07f;
                    if (fangs) px[y * s + x] = Color.white;
                    else if (inner) px[y * s + x] = new Color(0.10f, 0.05f, 0.14f, 1f);
                    else if (star) px[y * s + x] = (Mathf.Sin(ang * 8f) > 0f) ? NocturneConfig.NeonPink : NocturneConfig.NeonGold;
                    else px[y * s + x] = Color.clear;
                }
            }
            t.SetPixels(px);
            return Build(t, s, new Vector2(0.5f, 0.5f));
        }

        // --- HUD ICONS ---
        private static Sprite MakePixelHeart() => DrawAsciiIcon(new[]
        {
            "................",
            "..XXXX....XXXX..",
            ".XXXXXX..XXXXXX.",
            "XXXXXXXXXXXXXXXX",
            "XXXXXXXXXXXXXXXX",
            "XXXXXXXXXXXXXXXX",
            ".XXXXXXXXXXXXXX.",
            "..XXXXXXXXXXXX..",
            "...XXXXXXXXXX...",
            "....XXXXXXXX....",
            ".....XXXXXX.....",
            "......XXXX......",
            ".......XX.......",
            "................"
        });

        private static Sprite MakePixelBolt() => DrawAsciiIcon(new[]
        {
            "........XXXX....",
            ".......XXXX.....",
            "......XXXX......",
            ".....XXXX.......",
            "....XXXXXXXXXX..",
            "...XXXXXXXXXXX..",
            ".........XXXX...",
            "........XXXX....",
            ".......XXXX.....",
            "......XXXX......",
            ".....XXXX.......",
            "....XXX.........",
            "...XX...........",
            "................"
        });

        private static Sprite MakePixelAmmoIcon() => DrawAsciiIcon(new[]
        {
            "....XX....",
            "...XXXX...",
            "..XXXXXX..",
            "..XXXXXX..",
            "..XXXXXX..",
            "..XXXXXX..",
            "..XXXXXX..",
            "..XXXXXX..",
            "..XXXXXX..",
            "..XXXXXX..",
            ".XXXXXXXX.",
            ".XXXXXXXX."
        });

        private static Sprite MakePixelShieldIcon() => DrawAsciiIcon(new[]
        {
            "..XXXXXXXXXXXX..",
            ".XXXXXXXXXXXXXX.",
            ".XX..........XX.",
            ".XX..XXXXXX..XX.",
            ".XX..XXXXXX..XX.",
            ".XX..XXXXXX..XX.",
            "..XX..XXXX..XX..",
            "..XX..XXXX..XX..",
            "...XX..XX..XX...",
            "....XX....XX....",
            ".....XX..XX.....",
            "......XXXX......",
            ".......XX......."
        });

        private static Sprite MakePixelSkull() => DrawAsciiIcon(new[]
        {
            "....XXXXXXXX....",
            "..XXXXXXXXXXXX..",
            ".XXXXXXXXXXXXXX.",
            ".XXXXXXXXXXXXXX.",
            ".XXX..XXXX..XXX.",
            ".XXX..XXXX..XXX.",
            ".XXXXXXXXXXXXXX.",
            "..XXXXX..XXXXX..",
            "...XXXXXXXXXX...",
            "...XX.XXXX.XX...",
            "...XX.XXXX.XX...",
            "....XXXXXXXX...."
        });

        private static Sprite MakePixelCrown() => DrawAsciiIcon(new[]
        {
            "......XX......",
            "X.....XX.....X",
            "XX...XXXX...XX",
            "XXX..XXXX..XXX",
            "XXXX.XXXX.XXXX",
            "XXXXXXXXXXXXXX",
            "XXXXXXXXXXXXXX",
            ".XXXXXXXXXXXX.",
            ".XXXXXXXXXXXX."
        });

        private static Sprite MakePixelExclaim() => DrawAsciiIcon(new[]
        {
            "..XXXX..",
            ".XXXXXX.",
            ".XXXXXX.",
            ".XXXXXX.",
            "..XXXX..",
            "..XXXX..",
            "..XXXX..",
            "...XX...",
            "........",
            "..XXXX..",
            "..XXXX.."
        });

        // Futuristic Parisian Fleur-de-Lis / Twin-Blade Crest (replaces Turkish crescent!)
        private static Sprite MakePixelCrescent(int s)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float h = s * 0.5f;
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 p = (new Vector2(x + 0.5f, y + 0.5f) - new Vector2(h, h)) / h;
                float ax = Mathf.Abs(p.x);
                bool centerPetal = ax < (0.28f * (1f - Mathf.Abs(p.y - 0.15f) * 0.85f)) && p.y > -0.68f && p.y < 0.88f;
                bool sidePetals = Vector2.Distance(new Vector2(ax, p.y), new Vector2(0.46f, 0.08f)) < 0.30f && Vector2.Distance(new Vector2(ax, p.y), new Vector2(0.58f, 0.22f)) > 0.20f;
                bool crossBand = Mathf.Abs(p.y + 0.26f) < 0.10f && ax < 0.56f;
                px[y * s + x] = (centerPetal || sidePetals || crossBand) ? Color.white : Color.clear;
            }
            t.SetPixels(px);
            return Build(t, s, new Vector2(0.5f, 0.5f));
        }

        // Futuristic Cyber Hex-Core Emblem (replaces Turkish Nazar bead!)
        private static Sprite MakePixelNazar(int s)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float h = s * 0.5f;
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 p = (new Vector2(x + 0.5f, y + 0.5f) - new Vector2(h, h)) / h;
                float hex = Mathf.Max(Mathf.Abs(p.x) * 0.866f + Mathf.Abs(p.y) * 0.5f, Mathf.Abs(p.y));
                if (hex < 0.28f) px[y * s + x] = NocturneConfig.AcidGreen;
                else if (hex < 0.52f) px[y * s + x] = new Color(0.08f, 0.06f, 0.16f, 1f);
                else if (hex < 0.72f) px[y * s + x] = NocturneConfig.CyberPurple;
                else if (hex < 0.88f) px[y * s + x] = new Color(0.18f, 0.12f, 0.30f, 1f);
                else px[y * s + x] = Color.clear;
            }
            t.SetPixels(px);
            return Build(t, s, new Vector2(0.5f, 0.5f));
        }

        private static Sprite DrawAsciiIcon(string[] rows)
        {
            int h = rows.Length;
            int w = rows[0].Length;
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                string row = rows[h - 1 - y];
                for (int x = 0; x < w; x++)
                    px[y * w + x] = row[x] == 'X' ? Color.white : Color.clear;
            }
            t.SetPixels(px);
            return Build(t, Mathf.Max(w, h), new Vector2(0.5f, 0.5f));
        }

        private static Sprite MakeSlantedBar(int w, int h, int skewPx, bool borderOnly)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float shift = ((float)y / h) * skewPx;
                float left = shift + 1f;
                float right = w - (skewPx - shift) - 1f;
                bool inside = x >= left && x <= right && y >= 1 && y <= h - 2;
                bool edge = inside && (x < left + 2f || x > right - 2f || y < 3 || y > h - 4);
                px[y * w + x] = (borderOnly ? edge : inside) ? Color.white : Color.clear;
            }
            t.SetPixels(px);
            return Build(t, 64f, new Vector2(0.5f, 0.5f), new Vector4(skewPx + 3, 3, skewPx + 3, 3));
        }

        private static Sprite MakeSharpBoxBorder(int s, int thick)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
                px[y * s + x] = (x < thick || y < thick || x >= s - thick || y >= s - thick) ? Color.white : Color.clear;
            t.SetPixels(px);
            return Build(t, 64f, new Vector2(0.5f, 0.5f), new Vector4(thick + 1, thick + 1, thick + 1, thick + 1));
        }

        // Hand-crafted Ornate Istanbul Wrought-Iron Streetlamp with Warm Amber Lantern Glass!
        private static Sprite MakeOrnateStreetLamp(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color ironDark = new Color(0.08f, 0.07f, 0.09f, 1f);
            Color ironMid = new Color(0.16f, 0.14f, 0.17f, 1f);
            Color brass = new Color(0.46f, 0.30f, 0.12f, 1f);
            Color amberOuter = new Color(0.76f, 0.44f, 0.10f, 1f);
            Color amberCore = new Color(0.95f, 0.72f, 0.28f, 1f);

            int cx = w / 2;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = Color.clear;
                // Stone & iron pedestal base
                if (y <= 5 && Mathf.Abs(x - cx) <= 5 - y / 2)
                    c = (x == cx - 1 || x == cx) ? ironMid : ironDark;
                else if (y == 6 && Mathf.Abs(x - cx) <= 3)
                    c = brass;
                // Fluted wrought-iron pole
                else if (y > 6 && y < 48 && Mathf.Abs(x - cx) <= 1)
                    c = (x == cx) ? ironMid : ironDark;
                // Ornamental ring collar
                else if ((y == 22 || y == 44) && Mathf.Abs(x - cx) <= 2)
                    c = brass;
                // Twin scrolled bracket arms
                else if (y >= 46 && y <= 50 && Mathf.Abs(x - cx) <= 5 && Mathf.Abs(x - cx) >= 2 && (y - 46 == Mathf.Abs(x - cx) - 2 || y == 48))
                    c = ironDark;
                // Hexagonal Ottoman lantern body
                else if (y >= 50 && y <= 60 && Mathf.Abs(x - cx) <= 5)
                {
                    int dx = Mathf.Abs(x - cx);
                    if (dx == 5 || y == 50 || y == 60) c = ironDark;
                    else if (dx == 0 && y >= 53 && y <= 57) c = amberCore;
                    else if (dx <= 2 && y >= 52 && y <= 58) c = Color.Lerp(amberCore, amberOuter, 0.45f);
                    else c = amberOuter;
                }
                // Pagoda / dome lantern cap + finial
                else if (y > 60 && y <= 65)
                {
                    int half = 6 - (y - 60);
                    if (Mathf.Abs(x - cx) <= Mathf.Max(0, half))
                        c = (y == 65) ? brass : ((x == cx) ? ironMid : ironDark);
                }
                px[y * w + x] = c;
            }
            t.SetPixels(px);
            return Build(t, 24f, new Vector2(0.5f, 0.04f));
        }

        // Cozy Istanbul Bazaar / Tea-House Striped Storefront Awning with Warm Amber Fairy Bulbs!
        private static Sprite MakeShopAwning(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color darkTrim = new Color(0.10f, 0.07f, 0.07f, 1f);
            Color burgundy = new Color(0.36f, 0.10f, 0.11f, 1f);
            Color cream = new Color(0.52f, 0.40f, 0.25f, 1f);
            Color shade = new Color(0.22f, 0.16f, 0.12f, 1f);
            Color bulb = new Color(0.95f, 0.68f, 0.24f, 1f);
            Color bulbGlow = new Color(0.75f, 0.42f, 0.10f, 0.65f);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = Color.clear;
                // Sloped awning canopy
                if (y >= 10 && y <= 32)
                {
                    int inset = Mathf.Max(0, (y - 16) / 4);
                    if (x >= 2 + inset && x < w - 2 - inset)
                    {
                        bool stripe = ((x / 6) % 2 == 0);
                        Color baseC = stripe ? burgundy : cream;
                        if (y == 32 || x == 2 + inset || x == w - 3 - inset) c = darkTrim;
                        else if (y < 14) c = Color.Lerp(baseC, darkTrim, 0.32f); // scalloped front valance
                        else c = Color.Lerp(baseC, shade, (32f - y) / 36f);
                    }
                }
                // Scalloped hanging edge
                else if (y >= 7 && y < 10 && x >= 2 && x < w - 2)
                {
                    int wave = Mathf.Abs((x % 6) - 3);
                    if (y >= 7 + wave / 2) c = ((x / 6) % 2 == 0) ? burgundy : cream;
                }
                // Hanging warm amber string bulbs underneath the canopy!
                else if (y >= 2 && y <= 6 && x >= 6 && x < w - 6)
                {
                    int bx = (x - 6) % 12;
                    if (y == 5 && bx >= 1 && bx <= 3) c = darkTrim;
                    if (bx == 2 && (y == 3 || y == 4)) c = bulb;
                    else if ((bx == 1 || bx == 3) && y == 3) c = bulbGlow;
                }
                px[y * w + x] = c;
            }
            t.SetPixels(px);
            return Build(t, 24f, new Vector2(0.5f, 0.15f));
        }

        // Cast-iron street storm drain / steam grate
        private static Sprite MakeSteamGrate(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color rim = new Color(0.18f, 0.16f, 0.15f, 0.92f);
            Color hole = new Color(0.03f, 0.025f, 0.03f, 0.90f);
            Color bar = new Color(0.12f, 0.11f, 0.11f, 0.95f);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                if (x < 2 || x >= w - 2 || y < 2 || y >= h - 2) px[y * w + x] = rim;
                else if (x % 4 == 0 || y == h / 2) px[y * w + x] = bar;
                else px[y * w + x] = hole;
            }
            t.SetPixels(px);
            return Build(t, 24f, new Vector2(0.5f, 0.5f));
        }

        // Wrought-iron sidewalk bollard with warm brass finial
        private static Sprite MakeBollard(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color dark = new Color(0.08f, 0.07f, 0.08f, 1f);
            Color mid = new Color(0.17f, 0.15f, 0.16f, 1f);
            Color brass = new Color(0.52f, 0.34f, 0.12f, 1f);

            int cx = w / 2;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = Color.clear;
                if (y <= 4 && Mathf.Abs(x - cx) <= 4) c = (x == cx) ? mid : dark;
                else if (y > 4 && y <= 20 && Mathf.Abs(x - cx) <= 2) c = (x == cx) ? mid : dark;
                else if (y == 21 && Mathf.Abs(x - cx) <= 3) c = brass;
                else if (y > 21 && y <= 25 && Mathf.Abs(x - cx) <= Mathf.Max(0, 25 - y)) c = (y >= 24) ? brass : mid;
                px[y * w + x] = c;
            }
            t.SetPixels(px);
            return Build(t, 28f, new Vector2(0.5f, 0.05f));
        }

        // Gleaming Ottoman Gold Coin (Altin Sikke) dropped by defeated enemies & bosses!
        private static Sprite MakeGoldCoin(int s)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            var px = new Color[s * s];
            float h = s * 0.5f;
            Color rim = new Color(0.58f, 0.34f, 0.04f, 1f);
            Color gold = new Color(0.96f, 0.72f, 0.14f, 1f);
            Color hi = new Color(1.0f, 0.90f, 0.45f, 1f);
            Color inner = new Color(0.80f, 0.50f, 0.08f, 1f);

            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 p = (new Vector2(x + 0.5f, y + 0.5f) - new Vector2(h, h)) / h;
                float d = p.magnitude;
                if (d > 0.88f) px[y * s + x] = Color.clear;
                else if (d > 0.74f) px[y * s + x] = rim;
                else if (d > 0.58f) px[y * s + x] = (p.y > 0.1f && p.x < 0.25f) ? hi : gold;
                else
                {
                    // Futuristic Cyber Diamond / Star Credit Stamp (NO Turkish crescent!)
                    float dia = Mathf.Abs(p.x) + Mathf.Abs(p.y);
                    px[y * s + x] = (dia < 0.42f && dia > 0.16f) ? hi : inner;
                }
            }
            t.SetPixels(px);
            return Build(t, 24f, new Vector2(0.5f, 0.5f));
        }

        // Unique 64x64 pixel-art visual for all 27 items (custom tinted & aura-ornamented per tier!)
        private static Sprite MakeTieredItemArt(int cat, int style, int tier, Color accent)
        {
            Sprite baseSp = cat == 0 ? MakeShowcaseSword(64, style)
                : (cat == 1 ? MakeShowcaseGun(64, style) : MakeShowcaseTalisman(64, style));
            var src = baseSp.texture;
            int w = src.width, h = src.height;
            var srcPx = src.GetPixels();
            var dst = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var outPx = new Color[w * h];
            float hw = w * 0.5f, hh = h * 0.5f;

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = srcPx[y * w + x];
                if (c.a > 0.05f)
                {
                    float lum = c.r * 0.3f + c.g * 0.59f + c.b * 0.11f;
                    // Recolor glowing / metal highlights cleanly to the item's signature accent!
                    float tintStrength = tier == 0 ? 0.22f : (tier == 1 ? 0.55f : 0.76f);
                    Color accented = Color.Lerp(c, accent * Mathf.Clamp(lum * 1.45f, 0.35f, 1.15f), tintStrength);
                    accented.a = c.a;
                    outPx[y * w + x] = accented;
                }
                else if (tier >= 1)
                {
                    // Subtle mythic forged glow halo behind Tier 2 & Tier 3 legendary items!
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(hw, hh)) / hw;
                    float ring = Mathf.Exp(-Mathf.Abs(d - 0.72f) * 14f) * (tier == 2 ? 0.42f : 0.20f);
                    outPx[y * w + x] = ring > 0.04f ? new Color(accent.r, accent.g, accent.b, ring) : Color.clear;
                }
            }
            dst.SetPixels(outPx);
            return Build(dst, 64f, new Vector2(0.5f, 0.5f));
        }

        // Iconic Parisian Art-Nouveau Green Wrought-Iron MÉTRO Arch with Twin Warm Amber Globes!
        private static Sprite MakeParisMetroArch(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color greenDark = new Color(0.06f, 0.16f, 0.11f, 1f);
            Color greenMid = new Color(0.11f, 0.28f, 0.19f, 1f);
            Color signBg = new Color(0.10f, 0.14f, 0.12f, 1f);
            Color gold = new Color(0.86f, 0.60f, 0.18f, 1f);
            Color globe = new Color(0.95f, 0.68f, 0.24f, 1f);
            Color globeRim = new Color(0.74f, 0.36f, 0.10f, 1f);

            int cx = w / 2;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = Color.clear;
                // Left & Right ornate Art-Nouveau pillars
                bool leftP = x >= 8 && x <= 13 && y < 38;
                bool rightP = x >= w - 14 && x <= w - 9 && y < 38;
                if (leftP || rightP)
                    c = (x == 10 || x == 11 || x == w - 12 || x == w - 11) ? greenMid : greenDark;
                // Overhead arched iron crossbar & METRO nameplate
                else if (y >= 32 && y <= 44 && x >= 12 && x <= w - 13)
                {
                    if (y == 32 || y == 44 || x == 12 || x == w - 13) c = greenMid;
                    else if (y >= 35 && y <= 41 && x >= 18 && x <= w - 19)
                    {
                        // Stylized crisp pixel letters inside sign
                        bool letter = ((x - 18) % 6 < 4) && (y == 36 || y == 40 || (x - 18) % 6 == 0 || ((x - 18) % 6 == 3 && y != 38));
                        c = letter ? gold : signBg;
                    }
                    else c = greenDark;
                }
                // Twin iconic glowing amber Art-Nouveau globe lamps on top of each pillar!
                float dL = Vector2.Distance(new Vector2(x, y), new Vector2(10.5f, 43.5f));
                float dR = Vector2.Distance(new Vector2(x, y), new Vector2(w - 11.5f, 43.5f));
                float dg = Mathf.Min(dL, dR);
                if (dg < 5.2f)
                    c = dg < 2.6f ? globe : (dg < 4.3f ? globeRim : greenDark);

                px[y * w + x] = c;
            }
            t.SetPixels(px);
            return Build(t, 24f, new Vector2(0.5f, 0.05f));
        }

        // Atmospheric Misty Parisian Eiffel Tower Skyline Silhouette with Dim Golden Beacon!
        private static Sprite MakeEiffelSilhouette(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color towerDark = new Color(0.055f, 0.045f, 0.062f, 0.90f);
            Color towerEdge = new Color(0.14f, 0.10f, 0.09f, 0.85f);
            Color warmLight = new Color(0.84f, 0.54f, 0.16f, 0.92f);

            float cx = w * 0.5f;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float ny = (float)y / h; // 0 = base, 1 = spire tip
                float dx = Mathf.Abs(x - cx);
                // Exponential iconic Eiffel Tower curve
                float halfW = Mathf.Pow(1f - ny, 2.15f) * 32f + 1.4f;
                if (ny > 0.90f) halfW = 1.2f; // Spire antenna

                Color c = Color.clear;
                if (dx <= halfW)
                {
                    // Base arch cutout!
                    bool baseArch = ny < 0.21f && (dx * dx / 210f + (ny / 0.21f) * (ny / 0.21f) < 0.82f);
                    // Observation decks at ny = 0.25 and ny = 0.48
                    bool deck = Mathf.Abs(ny - 0.25f) < 0.022f || Mathf.Abs(ny - 0.48f) < 0.018f || Mathf.Abs(ny - 0.86f) < 0.014f;
                    if (!baseArch)
                    {
                        bool latticeHole = !deck && ny < 0.85f && ((x + y) % 5 == 0) && ((x - y + 200) % 5 == 0) && dx < halfW - 2.2f;
                        if (!latticeHole)
                        {
                            bool rim = dx > halfW - 1.6f;
                            c = deck ? warmLight : (rim ? towerEdge : towerDark);
                            // Subtle warm Parisian tower sparkle lights
                            if (ny > 0.26f && ny < 0.84f && ((x * 7 + y * 13) % 47 == 0))
                                c = warmLight;
                        }
                    }
                }
                // Warm golden beacon at the very tip
                if (Vector2.Distance(new Vector2(x, y), new Vector2(cx, h - 4)) < 3.2f)
                    c = warmLight;

                px[y * w + x] = c;
            }
            t.SetPixels(px);
            return Build(t, 16f, new Vector2(0.5f, 0.02f));
        }

        // Classic Parisian Sidewalk Café Round Bistro Table & Candle
        private static Sprite MakeCafeTable(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color iron = new Color(0.09f, 0.08f, 0.10f, 1f);
            Color cloth = new Color(0.54f, 0.14f, 0.16f, 1f);
            Color topRim = new Color(0.76f, 0.68f, 0.56f, 1f);
            Color flame = new Color(0.95f, 0.68f, 0.20f, 1f);

            int cx = w / 2;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = Color.clear;
                // Bistro chairs left & right
                if ((x >= 2 && x <= 7 || x >= w - 8 && x <= w - 3) && y >= 2 && y <= 14)
                    if (y == 8 || x == 3 || x == 6 || x == w - 7 || x == w - 4) c = iron;
                // Center table leg
                if (Mathf.Abs(x - cx) <= 1 && y >= 2 && y <= 12) c = iron;
                if (y == 2 && Mathf.Abs(x - cx) <= 4) c = iron;
                // Round bistro tablecloth top
                if (y >= 11 && y <= 17 && Mathf.Abs(x - cx) <= 7)
                    c = (y >= 15) ? topRim : cloth;
                // Tiny warm table candle
                if (Mathf.Abs(x - cx) <= 1 && y >= 18 && y <= 20)
                    c = (y == 20 && x == cx) ? flame : topRim;
                px[y * w + x] = c;
            }
            t.SetPixels(px);
            return Build(t, 24f, new Vector2(0.5f, 0.08f));
        }

        // =========================================================================
        // 100% ORIGINAL PROCEDURAL PARISIAN HAUSSMANN BUILDINGS & MORRIS COLUMN
        // (Replaces FreeSample 3D FBX pack — 0% copyright risk, ultra-fast mobile!)
        // =========================================================================
        private static Sprite MakeParisHaussmannBuilding(int w, int h, int variant)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];

            Color stoneDark = variant == 0 ? new Color(0.085f, 0.078f, 0.088f, 1f)
                : (variant == 1 ? new Color(0.095f, 0.082f, 0.078f, 1f) : new Color(0.078f, 0.076f, 0.092f, 1f));
            Color stoneMid = stoneDark * 1.48f; stoneMid.a = 1f;
            Color cornice = new Color(0.19f, 0.16f, 0.15f, 1f);
            Color roofSlate = new Color(0.045f, 0.050f, 0.068f, 1f);
            Color roofRib = new Color(0.10f, 0.11f, 0.14f, 1f);
            Color iron = new Color(0.03f, 0.03f, 0.04f, 1f);
            Color winDark = new Color(0.035f, 0.032f, 0.048f, 1f);
            Color winAmber = new Color(0.76f, 0.46f, 0.14f, 1f);
            Color winWarmHi = new Color(0.92f, 0.66f, 0.24f, 1f);

            int roofStart = h - 22;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = Color.clear;
                if (y < roofStart)
                {
                    // Stone Haussmann wall with horizontal rustication grooves & floor cornices
                    bool edge = x < 2 || x >= w - 2 || y < 2;
                    bool isCornice = (y == 24 || y == 48 || y == roofStart - 1 || y == roofStart - 2);
                    bool groove = (y % 6 == 0);
                    c = edge ? iron : (isCornice ? cornice : (groove ? stoneDark : stoneMid));

                    // Tall Parisian French Windows (4 columns x 3 floors) with wrought-iron Juliet balconies!
                    int floorY = y < 24 ? y : (y < 48 ? y - 24 : y - 48);
                    int floorIdx = y < 24 ? 0 : (y < 48 ? 1 : 2);
                    int colSlot = (x - 5) / 16;
                    int lx = (x - 5) % 16;
                    if (x >= 5 && x < w - 5 && colSlot >= 0 && colSlot < 4 && lx >= 2 && lx <= 12 && floorY >= 4 && floorY <= 20)
                    {
                        bool frame = lx == 2 || lx == 12 || floorY == 4 || floorY == 20 || lx == 7 || floorY == 12;
                        bool balcony = floorY <= 9 && (floorY == 9 || lx % 2 == 0);
                        int seed = (variant * 31 + floorIdx * 13 + colSlot * 7) % 11;
                        bool lit = (seed < 6);
                        if (balcony) c = iron;
                        else if (frame) c = iron;
                        else c = lit ? (floorY > 14 ? winWarmHi : winAmber) : winDark;
                    }
                }
                else
                {
                    // Iconic angled Parisian slate Mansard Roof + dormer windows + chimneys!
                    int ry = y - roofStart;
                    int inset = Mathf.Min(10, ry / 2);
                    if (x >= inset && x < w - inset)
                    {
                        bool rib = ((x - inset) % 8 == 0) || ry == 0 || ry == 21;
                        c = rib ? roofRib : roofSlate;
                        // Dormer attic windows in roof
                        if (ry >= 4 && ry <= 14)
                        {
                            int dSlot = (x - 12) / 16;
                            int dx = (x - 12) % 16;
                            if (x >= 12 && x < w - 12 && dSlot >= 0 && dSlot < 3 && dx >= 3 && dx <= 10)
                            {
                                bool dFrame = dx == 3 || dx == 10 || ry == 4 || ry == 14;
                                bool dLit = ((variant + dSlot) % 2 == 0);
                                c = dFrame ? cornice : (dLit ? winAmber : winDark);
                            }
                        }
                    }
                    // Brick chimneys rising at top corners
                    if (ry >= 14 && ((x >= 10 && x <= 15) || (x >= w - 16 && x <= w - 11)))
                        c = (ry == 21) ? cornice : stoneDark;
                }
                px[y * w + x] = c;
            }
            t.SetPixels(px);
            return Build(t, 16f, new Vector2(0.5f, 0.04f));
        }

        // Iconic Parisian Green Dome Morris Poster Column (Colonne Morris) with Warm Lit Poster!
        private static Sprite MakeParisMorrisColumn(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color greenDark = new Color(0.05f, 0.14f, 0.10f, 1f);
            Color greenMid = new Color(0.10f, 0.25f, 0.17f, 1f);
            Color posterBg = new Color(0.66f, 0.42f, 0.15f, 1f);
            Color posterHi = new Color(0.88f, 0.62f, 0.22f, 1f);
            Color posterInk = new Color(0.24f, 0.08f, 0.10f, 1f);
            Color brass = new Color(0.76f, 0.54f, 0.18f, 1f);

            int cx = w / 2;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = Color.clear;
                int dx = Mathf.Abs(x - cx);
                if (y < 10 && dx <= 10) c = dx == 10 ? greenDark : greenMid;
                else if (y >= 10 && y < 44 && dx <= 8)
                {
                    if (dx >= 7) c = greenDark;
                    else if (y >= 14 && y <= 40 && dx <= 5)
                    {
                        bool stripe = (y == 18 || y == 26 || y == 34) && dx <= 3;
                        c = stripe ? posterInk : (dx <= 2 ? posterHi : posterBg);
                    }
                    else c = greenMid;
                }
                else if (y >= 44 && y <= 48 && dx <= 11) c = (y == 46) ? brass : greenMid;
                else if (y > 48 && y < 60)
                {
                    float domeW = Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((y - 48f) / 12f, 2f))) * 9.5f;
                    if (dx <= domeW) c = (dx % 3 == 0) ? greenMid : greenDark;
                }
                else if (y >= 60 && dx <= 1) c = brass;
                px[y * w + x] = c;
            }
            t.SetPixels(px);
            return Build(t, 24f, new Vector2(0.5f, 0.04f));
        }

        // Futuristic 2121 Holographic Cyber-Neon Pillar Totem (Purple & Emerald Green!)
        private static Sprite MakeCyberNeonTotem(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color dark = new Color(0.06f, 0.05f, 0.10f, 1f);
            Color metal = new Color(0.14f, 0.12f, 0.22f, 1f);
            Color purp = new Color(0.68f, 0.26f, 0.98f, 1f);
            Color grn = new Color(0.08f, 0.92f, 0.48f, 1f);

            int cx = w / 2;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = Color.clear;
                int dx = Mathf.Abs(x - cx);
                if (y < 6 && dx <= 7) c = dx == 7 ? dark : metal;
                else if (y >= 6 && y < 56 && dx <= 5)
                {
                    if (dx >= 4) c = dark;
                    else if (dx == 3) c = metal;
                    else if (y % 8 < 5 && y > 10 && y < 52)
                        c = ((y / 8) % 2 == 0) ? purp : grn;
                    else c = dark;
                }
                else if (y >= 56 && y < 60 && dx <= 3) c = grn;
                px[y * w + x] = c;
            }
            t.SetPixels(px);
            return Build(t, 24f, new Vector2(0.5f, 0.04f));
        }

        // Sleek 2121 Midnight Paris Cyber-Noir Coupe (faces right; flipX for left!)
        private static Sprite MakeCyberCar(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color bodyDark = new Color(0.06f, 0.06f, 0.11f, 1f);
            Color bodyMid  = new Color(0.12f, 0.11f, 0.20f, 1f);
            Color bodyHi   = new Color(0.22f, 0.20f, 0.34f, 1f);
            Color glass    = new Color(0.16f, 0.24f, 0.38f, 1f);
            Color wheel    = new Color(0.04f, 0.04f, 0.06f, 1f);
            Color rim      = new Color(0.55f, 0.24f, 0.88f, 1f);
            Color headLt   = new Color(0.95f, 0.86f, 0.56f, 1f);
            Color tailLt   = new Color(0.95f, 0.12f, 0.24f, 1f);
            Color under    = new Color(0.52f, 0.16f, 0.90f, 0.85f);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = Color.clear;
                // Underglow strip beneath chassis
                if (y == 4 && x >= 10 && x <= w - 10) c = under;
                // Lower sleek wedge chassis
                else if (y >= 6 && y <= 17 && x >= 4 && x <= w - 4)
                {
                    int noseSlope = x > w - 16 ? (x - (w - 16)) / 3 : 0;
                    if (y <= 17 - noseSlope)
                    {
                        if (x <= 7 && y >= 11 && y <= 14) c = tailLt;
                        else if (x >= w - 7 && y >= 9 && y <= 12) c = headLt;
                        else if (y == 17 - noseSlope) c = bodyHi;
                        else if (y == 6 || x == 4 || x == w - 4) c = bodyDark;
                        else c = (y > 12) ? bodyMid : bodyDark;
                    }
                }
                // Angled futuristic canopy / tinted cabin
                else if (y >= 18 && y <= 26)
                {
                    int leftSlope = (y - 17) * 2;
                    int rightSlope = (y - 17) * 3;
                    if (x >= 14 + leftSlope && x <= w - 18 - rightSlope)
                    {
                        bool frame = y == 26 || x <= 16 + leftSlope || x >= w - 20 - rightSlope || x == 38 || x == 39;
                        c = frame ? bodyMid : glass;
                    }
                }

                // Glowing cyber wheels (front & rear)
                float dW1 = Vector2.Distance(new Vector2(x, y), new Vector2(20, 7));
                float dW2 = Vector2.Distance(new Vector2(x, y), new Vector2(w - 20, 7));
                if (dW1 < 6.2f || dW2 < 6.2f)
                {
                    float d = Mathf.Min(dW1, dW2);
                    c = d < 2.2f ? rim : (d < 3.4f ? bodyMid : wheel);
                }

                px[y * w + x] = c;
            }
            t.SetPixels(px);
            return Build(t, 20f, new Vector2(0.5f, 0.12f));
        }

        // Sleek Animated Paris 2121 Hover Patrol Drone
        private static Sprite MakeHoverDrone(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color dark = new Color(0.08f, 0.08f, 0.14f, 1f);
            Color metal = new Color(0.22f, 0.24f, 0.34f, 1f);
            Color eye = new Color(0.10f, 0.90f, 0.50f, 1f);
            Color purp = new Color(0.68f, 0.24f, 0.96f, 1f);
            int cx = w / 2, cy = h / 2;

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = Color.clear;
                int dx = Mathf.Abs(x - cx), dy = y - cy;
                // Wing arms + hover thrusters
                if (dy >= 2 && dy <= 4 && dx <= 14) c = dx >= 12 ? purp : dark;
                // Compact armored core pod
                if (dx <= 7 && Mathf.Abs(dy) <= 4 && dx + Mathf.Abs(dy) <= 9)
                {
                    if (dx == 7 || Mathf.Abs(dy) == 4) c = dark;
                    else if (dx <= 2 && dy == -1) c = eye;
                    else c = (dy > 0) ? metal : dark;
                }
                px[y * w + x] = c;
            }
            t.SetPixels(px);
            return Build(t, 22f, new Vector2(0.5f, 0.5f));
        }

        // Parisian Wrought-Iron & Wet Wood Boulevard Bench
        private static Sprite MakeParisBench(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color iron = new Color(0.08f, 0.09f, 0.13f, 1f);
            Color woodDark = new Color(0.18f, 0.11f, 0.08f, 1f);
            Color woodMid = new Color(0.28f, 0.18f, 0.12f, 1f);
            Color wetHi = new Color(0.42f, 0.30f, 0.48f, 1f);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = Color.clear;
                // Side wrought-iron legs & armrests
                if ((x >= 4 && x <= 7) || (x >= w - 8 && x <= w - 5))
                {
                    if (y >= 1 && y <= 14) c = iron;
                }
                // Wooden seat & backrest slats with purple rain sheen
                if (x >= 3 && x <= w - 4)
                {
                    if (y >= 8 && y <= 10) c = y == 10 ? wetHi : woodMid;
                    else if (y >= 14 && y <= 16) c = y == 16 ? woodMid : woodDark;
                    else if (y >= 18 && y <= 20) c = y == 20 ? wetHi : woodMid;
                }
                px[y * w + x] = c;
            }
            t.SetPixels(px);
            return Build(t, 22f, new Vector2(0.5f, 0.08f));
        }

        // Cyber Roadwork Hazard Beacon Post (with glowing strobe top!)
        private static Sprite MakeHazardBeacon(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color dark = new Color(0.08f, 0.08f, 0.12f, 1f);
            Color stripe = new Color(0.75f, 0.24f, 0.12f, 1f);
            Color cap = new Color(0.95f, 0.22f, 0.30f, 1f);
            int cx = w / 2;

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = Color.clear;
                int dx = Mathf.Abs(x - cx);
                if (y <= 4 && dx <= 6) c = dark;
                else if (y > 4 && y <= 21 && dx <= 3) c = ((y / 4) % 2 == 0) ? stripe : dark;
                else if (y > 21 && y <= 26 && dx <= 4) c = dx == 4 ? dark : cap;
                px[y * w + x] = c;
            }
            t.SetPixels(px);
            return Build(t, 24f, new Vector2(0.5f, 0.05f));
        }

        // Glowing Storefront Midnight Neon Signboard (Variant 0 = Purple CAFÉ, Variant 1 = Emerald NOIR)
        private static Sprite MakeNeonSign(int w, int h, int variant)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color frame = new Color(0.06f, 0.05f, 0.11f, 1f);
            Color bg = new Color(0.03f, 0.02f, 0.06f, 0.94f);
            Color tube = variant == 0 ? new Color(0.78f, 0.24f, 0.98f, 1f) : new Color(0.08f, 0.92f, 0.48f, 1f);
            Color accent = variant == 0 ? new Color(0.95f, 0.18f, 0.46f, 1f) : new Color(0.62f, 0.24f, 0.96f, 1f);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = bg;
                bool border = x <= 1 || x >= w - 2 || y <= 1 || y >= h - 2;
                bool innerRing = x == 3 || x == w - 4 || y == 3 || y == h - 4;
                if (border) c = frame;
                else if (innerRing) c = tube;
                else if (y >= 8 && y <= 14 && x >= 7 && x <= w - 8)
                {
                    // Stylized glowing pixel-neon glyph bars!
                    int gx = (x - 7) % 7;
                    bool glyph = (gx == 1 || gx == 4) || (y == 11 && gx >= 1 && gx <= 4) || (y == 14 && gx >= 1 && gx <= 4);
                    if (glyph) c = (x > w / 2) ? accent : tube;
                }
                px[y * w + x] = c;
            }
            t.SetPixels(px);
            return Build(t, 24f, new Vector2(0.5f, 0.5f));
        }

        // =========================================================================
        // 100% ORIGINAL PROCEDURAL 7-FRAME PIXEL-ART VFX SHEETS (Replaces slash_effect!)
        // =========================================================================
        private static Sprite[] MakeProcSlashFrames(int s, Color primary, Color core)
        {
            var frames = new Sprite[7];
            float h = s * 0.5f;
            for (int f = 0; f < 7; f++)
            {
                float p = f / 6f;
                var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
                var px = new Color[s * s];
                float rOuter = Mathf.Lerp(0.45f, 0.94f, Mathf.Pow(p, 0.6f));
                float thick = Mathf.Lerp(0.32f, 0.05f, p);
                float alphaFade = Mathf.Clamp01(1.15f - p * 1.05f);
                float arcSpan = Mathf.Lerp(1.6f, 2.3f, p);

                for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    Vector2 uv = (new Vector2(x + 0.5f, y + 0.5f) - new Vector2(h, h)) / h;
                    float r = uv.magnitude;
                    float ang = Mathf.Atan2(uv.y, uv.x); // 0 = right
                    float dAng = Mathf.Abs(ang);
                    if (dAng < arcSpan * 0.5f && r <= rOuter && r >= rOuter - thick)
                    {
                        float taper = 1f - (dAng / (arcSpan * 0.5f));
                        float edge = (r - (rOuter - thick)) / Mathf.Max(0.01f, thick);
                        if (edge > (1f - taper) * 0.55f)
                        {
                            Color c = edge > 0.72f ? core : primary;
                            c.a = Mathf.Clamp01(taper * 1.4f) * alphaFade;
                            px[y * s + x] = c;
                        }
                    }
                }
                t.SetPixels(px);
                frames[f] = Build(t, 28f, new Vector2(0.5f, 0.5f));
            }
            return frames;
        }

        private static Sprite[] MakeProcClashFrames(int s, Color primary, Color core)
        {
            var frames = new Sprite[7];
            float h = s * 0.5f;
            for (int f = 0; f < 7; f++)
            {
                float p = f / 6f;
                var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
                var px = new Color[s * s];
                float reach = Mathf.Lerp(0.35f, 0.96f, Mathf.Pow(p, 0.55f));
                float ringR = Mathf.Lerp(0.15f, 0.85f, p);
                float fade = Mathf.Clamp01(1.15f - p * 1.05f);

                for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    Vector2 uv = (new Vector2(x + 0.5f, y + 0.5f) - new Vector2(h, h)) / h;
                    float r = uv.magnitude;
                    float ax = Mathf.Abs(uv.x), ay = Mathf.Abs(uv.y);
                    float diag = Mathf.Min(Mathf.Abs(ax - ay), Mathf.Min(ax, ay));
                    bool ray = r < reach && diag < Mathf.Lerp(0.12f, 0.03f, p) * (1.1f - r * 0.6f);
                    bool ring = Mathf.Abs(r - ringR) < Mathf.Lerp(0.11f, 0.04f, p);
                    if (ray || ring)
                    {
                        Color c = (r < 0.28f || (ray && diag < 0.04f)) ? core : primary;
                        c.a = fade;
                        px[y * s + x] = c;
                    }
                }
                t.SetPixels(px);
                frames[f] = Build(t, 28f, new Vector2(0.5f, 0.5f));
            }
            return frames;
        }

        private static Sprite[] MakeProcBurstFrames(int s, Color primary, Color core)
        {
            var frames = new Sprite[7];
            float h = s * 0.5f;
            for (int f = 0; f < 7; f++)
            {
                float p = f / 6f;
                var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
                var px = new Color[s * s];
                float rMax = Mathf.Lerp(0.28f, 0.94f, Mathf.Pow(p, 0.65f));
                float rHole = Mathf.Max(0f, (p - 0.22f) * 0.95f);
                float fade = Mathf.Clamp01(1.12f - p * 1.02f);

                for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    Vector2 uv = (new Vector2(x + 0.5f, y + 0.5f) - new Vector2(h, h)) / h;
                    float r = uv.magnitude;
                    float ang = Mathf.Atan2(uv.y, uv.x);
                    float jagged = 1f + 0.18f * Mathf.Sin(ang * 7f + f * 1.1f);
                    if (r < rMax * jagged && r > rHole * jagged)
                    {
                        float norm = (r - rHole) / Mathf.Max(0.05f, rMax - rHole);
                        Color c = norm < 0.38f ? core : primary;
                        c.a = fade;
                        px[y * s + x] = c;
                    }
                }
                t.SetPixels(px);
                frames[f] = Build(t, 28f, new Vector2(0.5f, 0.5f));
            }
            return frames;
        }
    }
}
