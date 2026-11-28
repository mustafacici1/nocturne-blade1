using UnityEngine;

namespace NocturneBlade
{
    // Atmospheric Dim-Amber Rainy Istanbul 2121 Crossroads:
    // Ornate Wrought-Iron Amber Streetlamps, Striped Bazaar Awnings with Fairy Lights,
    // Cast-Iron Sidewalk Bollards, Steaming Storm Grates, Cozy Warm-Lit Buildings & ZERO harsh white lights!
    public class ArenaBackdropRig : MonoBehaviour
    {
        public static ArenaBackdropRig Instance { get; private set; }

        private static readonly int PropArenaHalfW = Shader.PropertyToID("_ArenaHalfW");
        private static readonly int PropArenaHalfH = Shader.PropertyToID("_ArenaHalfH");
        private static readonly int PropDragonMode = Shader.PropertyToID("_DragonMode");
        private static readonly int PropBossDarkness = Shader.PropertyToID("_BossDarkness");
        private static readonly int PropAtmosphere = Shader.PropertyToID("_Atmosphere");
        private static readonly int PropLightning = Shader.PropertyToID("_Lightning");
        private static readonly int PropPlayerPos = Shader.PropertyToID("_PlayerPos");

        private static readonly Color NeonPurple = new Color(0.66f, 0.20f, 0.96f, 1f);
        private static readonly Color NeonGreen = new Color(0.06f, 0.90f, 0.45f, 1f);
        private static readonly Color WarmSodium = new Color(0.66f, 0.20f, 0.96f, 1f);
        private static readonly Color WarmLantern = new Color(0.06f, 0.90f, 0.45f, 1f);
        private static readonly Color DimAmber = new Color(0.58f, 0.16f, 0.92f, 1f);
        private static readonly Color StormCrimson = new Color(0.86f, 0.14f, 0.34f, 1f);

        private Material _arenaMat;
        private float _dragonSilhouette;
        private float _targetDragon;
        private float _bossDarkness;
        private float _targetBossDark;
        private float _atmosphere;
        private float _targetAtmosphere;
        private float _lastDragonSent = -1f;
        private float _lastBossSent = -1f;
        private float _lastAtmosSent = -1f;
        private Vector2 _lastPlayerPos;
        private float _crowdCheerCd;
        private float _stormEmberTimer;

        private struct RainItem { public Transform Tf; public Vector2 Vel; }
        private RainItem[] _rain;
        private float _rippleTimer;

        private struct Spectator { public Transform Tf; public Vector3 BasePos; public float Phase; public float CheerTimer; }
        private Spectator[] _spectators;

        private struct LampGlow { public SpriteRenderer HaloSr; public SpriteRenderer PoolSr; public float Phase; }
        private LampGlow[] _lampGlows;

        // Animated Midnight Paris World Elements: Passing Cyber-Cars, Patrol Hover-Drones, Flickering Neon Signs & Hazard Beacons!
        private struct CyberCarItem
        {
            public Transform Tf;
            public SpriteRenderer BodySr;
            public SpriteRenderer HeadlightSr;
            public SpriteRenderer TaillightSr;
            public float BaseY;
            public float Speed;
            public float WaitTimer;
            public bool MovingRight;
            public bool Active;
            public bool SoundPlayed;
        }
        private CyberCarItem[] _cars;

        private struct HoverDroneItem
        {
            public Transform Tf;
            public SpriteRenderer BeamSr;
            public SpriteRenderer BeaconSr;
            public float BaseY;
            public float Speed;
            public float Phase;
            public bool MovingRight;
        }
        private HoverDroneItem[] _drones;

        private struct FlickerSign { public SpriteRenderer SignSr; public SpriteRenderer GlowSr; public Color BaseCol; public float Phase; }
        private FlickerSign[] _neonSigns;

        private struct HazardBeaconFx { public SpriteRenderer GlowSr; public float Phase; }
        private HazardBeaconFx[] _hazardBeacons;

        private Vector2[] _steamGrates;
        private float _steamTimer;

        public void Initialize()
        {
            Instance = this;

            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "NeoIstanbulStreetQuad";
            Destroy(quad.GetComponent<Collider>());
            quad.transform.SetParent(transform, false);
            quad.transform.position = new Vector3(0, 0, 5f);
            quad.transform.localScale = new Vector3(96f, 54f, 1f);

            var sh = Shader.Find("Nocturne/CyberRainArena") ?? Shader.Find("Sprites/Default");
            _arenaMat = new Material(sh);
            _arenaMat.SetFloat(PropArenaHalfW, NocturneConfig.ArenaHalfW);
            _arenaMat.SetFloat(PropArenaHalfH, NocturneConfig.ArenaHalfH);
            _arenaMat.SetFloat(PropLightning, 0f);

            var mr = quad.GetComponent<MeshRenderer>();
            mr.sharedMaterial = _arenaMat;
            mr.sortingOrder = -100;

            BuildProceduralParisCity();
            BuildStreetDetailsAndAwnings();
            BuildScatteredStreetShops();
            BuildPixelSpectatorCrowd();
            BuildDimAmberStreetLamps();
            BuildLivingMidnightTraffic();
            BuildRichRainSystem();
        }

        // 100% Original Midnight Paris Haussmann Skyline, Neon Storefronts, Morris Columns & Cyber Totems!
        private void BuildProceduralParisCity()
        {
            float hh = NocturneConfig.ArenaHalfH;

            Vector2[] bldSlots =
            {
                new Vector2(-26.6f, hh + 2.1f), new Vector2(-20.4f, hh + 2.2f), new Vector2(-14.2f, hh + 2.1f), new Vector2( -8.2f, hh + 2.1f),
                new Vector2(  8.2f, hh + 2.1f), new Vector2( 14.2f, hh + 2.2f), new Vector2( 20.4f, hh + 2.1f), new Vector2( 26.6f, hh + 2.2f)
            };
            Color midnightFacade = new Color(0.58f, 0.56f, 0.70f, 1f);
            for (int i = 0; i < bldSlots.Length; i++)
            {
                var go = new GameObject($"ParisHaussmann_{i}");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(bldSlots[i].x, bldSlots[i].y, 0f);
                MakeSprite("Facade", go.transform, CyberArt.GetParisBuildingSprite(i), midnightFacade, -20, Vector3.zero, new Vector3(1.24f, 1.20f, 1f), false);
            }

            // 6 Flickering Midnight Neon Storefront Signs mounted onto the Parisian Haussmann buildings!
            float[] signXs = { -24.0f, -15.6f, -9.2f, 9.2f, 15.6f, 24.0f };
            _neonSigns = new FlickerSign[signXs.Length];
            for (int i = 0; i < signXs.Length; i++)
            {
                Color sc = i % 2 == 0 ? NeonPurple : NeonGreen;
                var go = new GameObject($"NeonSign_{i}");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(signXs[i], hh + 3.05f, 0f);
                var sr = MakeSprite("Sign", go.transform, CyberArt.GetNeonSignSprite(i), Color.white, -16, Vector3.zero, new Vector3(1.18f, 1.18f, 1f), false);
                var gl = MakeSprite("Glow", go.transform, CyberArt.CircleSoft, new Color(sc.r, sc.g, sc.b, 0.16f), -17, Vector3.zero, new Vector3(4.6f, 2.2f, 1f), true);
                _neonSigns[i] = new FlickerSign { SignSr = sr, GlowSr = gl, BaseCol = sc, Phase = Random.Range(0f, 20f) };
            }

            // 4 Illuminated Parisian Morris Columns + 8 Futuristic Purple/Green Cyber Totems!
            Vector2[] morrisSlots =
            {
                new Vector2(-18.2f, hh + 0.55f), new Vector2( -6.8f, hh + 0.55f),
                new Vector2(  6.8f, hh + 0.55f), new Vector2( 18.2f, hh + 0.55f)
            };
            for (int i = 0; i < morrisSlots.Length; i++)
            {
                Color mc = i % 2 == 0 ? NeonPurple : NeonGreen;
                var go = new GameObject($"MorrisColumn_{i}");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(morrisSlots[i].x, morrisSlots[i].y, 0f);
                int order = 100 - Mathf.RoundToInt(morrisSlots[i].y * 6f);
                MakeSprite("Shadow", go.transform, CyberArt.ShadowOval, Color.white, 2, Vector3.zero, new Vector3(1.1f, 0.45f, 1f), false);
                MakeSprite("Column", go.transform, CyberArt.PropParisMorrisColumn, new Color(0.76f, 0.74f, 0.84f, 1f), order, Vector3.zero, Vector3.one * 1.15f, false);
                MakeSprite("NeonGlow", go.transform, CyberArt.CircleSoft, new Color(mc.r, mc.g, mc.b, 0.14f), 1, new Vector3(0f, 0.35f, 0f), new Vector3(4.4f, 2.2f, 1f), true);
            }

            Vector2[] totemSlots =
            {
                new Vector2(-25.5f, hh + 0.5f), new Vector2(-12.0f, hh + 0.5f), new Vector2( 12.0f, hh + 0.5f), new Vector2( 25.5f, hh + 0.5f),
                new Vector2(-23.0f, -hh - 0.5f), new Vector2(-8.0f, -hh - 0.5f), new Vector2( 8.0f, -hh - 0.5f), new Vector2( 23.0f, -hh - 0.5f)
            };
            for (int i = 0; i < totemSlots.Length; i++)
            {
                Color tc = i % 2 == 0 ? NeonGreen : NeonPurple;
                var go = new GameObject($"CyberTotem_{i}");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(totemSlots[i].x, totemSlots[i].y, 0f);
                int order = 100 - Mathf.RoundToInt(totemSlots[i].y * 6f);
                MakeSprite("Shadow", go.transform, CyberArt.ShadowOval, Color.white, 2, Vector3.zero, new Vector3(0.95f, 0.38f, 1f), false);
                MakeSprite("Totem", go.transform, CyberArt.PropCyberTotem, new Color(0.84f, 0.84f, 0.92f, 1f), order, Vector3.zero, Vector3.one * 1.15f, false);
                MakeSprite("TotemSpill", go.transform, CyberArt.CircleSoft, new Color(tc.r, tc.g, tc.b, 0.14f), 1, Vector3.zero, new Vector3(4.0f, 2.0f, 1f), true);
            }

            // Parisian Boulevard Benches along the north sidewalk!
            float[] benchXs = { -21.5f, -10.4f, 10.4f, 21.5f };
            for (int i = 0; i < benchXs.Length; i++)
            {
                var go = new GameObject($"ParisBench_{i}");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(benchXs[i], hh + 0.32f, 0f);
                int order = 100 - Mathf.RoundToInt((hh + 0.32f) * 6f);
                MakeSprite("Shadow", go.transform, CyberArt.ShadowOval, Color.white, 2, new Vector3(0f, -0.05f, 0f), new Vector3(1.75f, 0.55f, 1f), false);
                MakeSprite("Bench", go.transform, CyberArt.PropParisBench, new Color(0.74f, 0.72f, 0.82f, 1f), order, Vector3.zero, Vector3.one * 1.12f, false);
            }

            // 6 Blinking Cyber Roadwork Hazard Beacons along boulevard edges!
            Vector2[] hazardSpots =
            {
                new Vector2(-26.8f,  3.5f), new Vector2(-26.8f, -3.5f),
                new Vector2( 26.8f,  3.5f), new Vector2( 26.8f, -3.5f),
                new Vector2( -4.2f, -hh + 0.25f), new Vector2(  4.2f, -hh + 0.25f)
            };
            _hazardBeacons = new HazardBeaconFx[hazardSpots.Length];
            for (int i = 0; i < hazardSpots.Length; i++)
            {
                var go = new GameObject($"HazardBeacon_{i}");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(hazardSpots[i].x, hazardSpots[i].y, 0f);
                int order = 100 - Mathf.RoundToInt(hazardSpots[i].y * 6f);
                MakeSprite("Shadow", go.transform, CyberArt.ShadowOval, Color.white, 2, Vector3.zero, new Vector3(0.65f, 0.26f, 1f), false);
                MakeSprite("Post", go.transform, CyberArt.PropHazardBeacon, new Color(0.84f, 0.82f, 0.88f, 1f), order, Vector3.zero, Vector3.one * 1.05f, false);
                var gl = MakeSprite("Strobe", go.transform, CyberArt.CircleSoft, new Color(0.95f, 0.16f, 0.28f, 0.24f), order + 1, new Vector3(0f, 0.95f, 0f), new Vector3(1.8f, 1.8f, 1f), true);
                _hazardBeacons[i] = new HazardBeaconFx { GlowSr = gl, Phase = i * 1.1f };
            }

            // 8 Subtle Inlaid Midnight Purple & Emerald Floor Neon Strips along the 56-unit boulevard!
            Vector2[] floorBeacons =
            {
                new Vector2(-20.0f,  3.2f), new Vector2( -7.5f,  3.2f), new Vector2(  7.5f,  3.2f), new Vector2( 20.0f,  3.2f),
                new Vector2(-20.0f, -3.2f), new Vector2( -7.5f, -3.2f), new Vector2(  7.5f, -3.2f), new Vector2( 20.0f, -3.2f)
            };
            for (int i = 0; i < floorBeacons.Length; i++)
            {
                Color fc = i % 2 == 0 ? NeonPurple : NeonGreen;
                var go = new GameObject($"FloorNeon_{i}");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(floorBeacons[i].x, floorBeacons[i].y, 0f);
                MakeSprite("Strip", go.transform, CyberArt.RectSolid, new Color(fc.r, fc.g, fc.b, 0.48f), 1, Vector3.zero, new Vector3(1.25f, 0.12f, 1f), true);
                MakeSprite("Pool", go.transform, CyberArt.CircleSoft, new Color(fc.r, fc.g, fc.b, 0.10f), 1, Vector3.zero, new Vector3(3.6f, 1.8f, 1f), true);
            }
        }

        // Authentic Rainy Paris Street Craft: Misty Eiffel Tower Skyline, Art-Nouveau MÉTRO Arch, Bistro Awnings & Café Tables!
        private void BuildStreetDetailsAndAwnings()
        {
            float hh = NocturneConfig.ArenaHalfH;
            float hw = NocturneConfig.ArenaHalfW;

            // Iconic Misty Eiffel Tower Silhouette rising softly behind the north Haussmann rooftops!
            var eiffelGo = new GameObject("EiffelTowerSkyline");
            eiffelGo.transform.SetParent(transform, false);
            eiffelGo.transform.position = new Vector3(0.0f, hh + 1.8f, 4.1f);
            MakeSprite("EiffelBody", eiffelGo.transform, CyberArt.PropEiffelSilhouette, new Color(0.85f, 0.78f, 0.72f, 0.78f), -40, Vector3.zero, new Vector3(1.65f, 1.55f, 1f), false);
            MakeSprite("EiffelGlow", eiffelGo.transform, CyberArt.CircleSoft, new Color(WarmSodium.r, WarmSodium.g, WarmSodium.b, 0.14f), -41, new Vector3(0f, 6.2f, 0f), new Vector3(7.5f, 9.5f, 1f), true);

            // Parisian Art-Nouveau MÉTRO Entrance Arch on the NW avenue corner!
            var metroGo = new GameObject("ParisMetroArch");
            metroGo.transform.SetParent(transform, false);
            metroGo.transform.position = new Vector3(-6.2f, hh + 0.55f, 0f);
            int metroOrder = 100 - Mathf.RoundToInt((hh + 0.55f) * 4f) + 2;
            MakeSprite("MetroSign", metroGo.transform, CyberArt.PropParisMetroArch, Color.white, metroOrder, Vector3.zero, new Vector3(1.22f, 1.22f, 1f), false);
            MakeSprite("MetroGlow", metroGo.transform, CyberArt.CircleSoft, new Color(WarmLantern.r, WarmLantern.g, WarmLantern.b, 0.16f), 1, new Vector3(0f, -0.4f, 0f), new Vector3(5.6f, 2.8f, 1f), true);

            // 4 Classic Parisian Bistro / Boulangerie Striped Storefront Awnings + Cozy Sidewalk Café Tables!
            float[] awningXs = { -16.2f, -10.8f, 8.8f, 16.2f };
            for (int i = 0; i < awningXs.Length; i++)
            {
                var go = new GameObject($"ParisBistroAwning_{i}");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(awningXs[i], hh + 1.05f, 0f);
                int order = 100 - Mathf.RoundToInt((hh + 0.5f) * 4f);
                MakeSprite("Awning", go.transform, CyberArt.PropShopAwning, new Color(0.92f, 0.88f, 0.82f, 1f), order, Vector3.zero, new Vector3(1.28f, 1.28f, 1f), false);
                MakeSprite("WarmUnderGlow", go.transform, CyberArt.CircleSoft, new Color(WarmLantern.r, WarmLantern.g, WarmLantern.b, 0.14f), 1, new Vector3(0f, -1.25f, 0f), new Vector3(5.2f, 2.4f, 1f), true);
                MakeSprite("CafeTable", go.transform, CyberArt.PropCafeTable, new Color(0.88f, 0.84f, 0.80f, 1f), order + 1, new Vector3(0f, -0.68f, 0f), Vector3.one * 1.02f, false);
            }

            // Cast-iron sidewalk bollards neatly framing the 4 crosswalk entrances
            Vector2[] bollards =
            {
                new Vector2(-4.4f,  hh - 0.1f), new Vector2( 4.4f,  hh - 0.1f),
                new Vector2(-4.4f, -hh + 0.1f), new Vector2( 4.4f, -hh + 0.1f),
                new Vector2(-hw + 0.1f,  3.5f), new Vector2(-hw + 0.1f, -3.5f),
                new Vector2( hw - 0.1f,  3.5f), new Vector2( hw - 0.1f, -3.5f)
            };
            for (int i = 0; i < bollards.Length; i++)
            {
                var go = new GameObject($"Bollard_{i}");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(bollards[i].x, bollards[i].y, 0f);
                int order = 100 - Mathf.RoundToInt(bollards[i].y * 4f);
                MakeSprite("Shadow", go.transform, CyberArt.ShadowOval, Color.white, 2, Vector3.zero, new Vector3(0.55f, 0.24f, 1f), false);
                MakeSprite("Post", go.transform, CyberArt.PropBollard, new Color(0.90f, 0.86f, 0.80f, 1f), order, Vector3.zero, Vector3.one * 0.95f, false);
            }

            // Cast-iron storm grates on the wet street (gently venting warm evening street mist)
            _steamGrates = new[]
            {
                new Vector2(-9.5f,  4.2f),
                new Vector2( 9.5f, -4.4f),
                new Vector2(-11.2f, -3.6f),
                new Vector2( 11.4f,  4.5f)
            };
            for (int i = 0; i < _steamGrates.Length; i++)
            {
                var go = new GameObject($"StormGrate_{i}");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(_steamGrates[i].x, _steamGrates[i].y, 0f);
                MakeSprite("Grate", go.transform, CyberArt.PropSteamGrate, Color.white, 1, Vector3.zero, new Vector3(1.15f, 1.0f, 1f), false);
            }
        }

        private void BuildScatteredStreetShops()
        {
            for (int i = 0; i < NocturneConfig.Obstacles.Length; i++)
            {
                var o = NocturneConfig.Obstacles[i];
                var go = new GameObject($"StreetProp_{o.Kind}_{i}");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(o.Center.x, o.Center.y, 0f);

                int order = 100 - Mathf.RoundToInt(o.Center.y * 4f);
                Sprite sp = o.Kind == 0 ? CyberArt.PropSimitCart
                    : (o.Kind == 1 ? CyberArt.PropVendingMachine
                    : (o.Kind == 2 ? CyberArt.PropCayKiosk : CyberArt.PropBarrier));
                Vector3 scale = o.Kind == 0 ? new Vector3(1.50f, 1.50f, 1f)
                    : (o.Kind == 1 ? new Vector3(1.42f, 1.42f, 1f)
                    : (o.Kind == 2 ? new Vector3(1.60f, 1.60f, 1f) : new Vector3(1.42f, 1.42f, 1f)));

                MakeSprite("Shadow", go.transform, CyberArt.ShadowOval, Color.white, 2, new Vector3(0f, -0.42f, 0f), new Vector3(o.HalfSize.x * 2.0f, o.HalfSize.y * 1.35f, 1f), false);
                // Midnight-lit street props so they sit naturally in the dark neon night!
                MakeSprite("Visual", go.transform, sp, new Color(0.66f, 0.64f, 0.76f, 1f), order, new Vector3(0f, 0.20f, 0f), scale, false);
                MakeSprite("WarmSpill", go.transform, CyberArt.CircleSoft, new Color(o.GlowColor.r, o.GlowColor.g, o.GlowColor.b, 0.11f), 1, new Vector3(0f, -0.35f, 0f), new Vector3(4.2f, 2.2f, 1f), true);
            }
        }

        private void BuildPixelSpectatorCrowd()
        {
            float hh = NocturneConfig.ArenaHalfH;
            Vector2[] spots =
            {
                new Vector2(-18.2f, hh + 0.45f), new Vector2(-14.2f, hh + 0.50f),
                new Vector2( -9.5f, hh + 0.48f), new Vector2( -4.8f, hh + 0.48f),
                new Vector2(  4.8f, hh + 0.48f), new Vector2(  9.5f, hh + 0.50f),
                new Vector2( 13.8f, hh + 0.52f), new Vector2( 18.0f, hh + 0.45f)
            };

            _spectators = new Spectator[spots.Length];
            for (int i = 0; i < spots.Length; i++)
            {
                var go = new GameObject($"PixelCitizen_{i}");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(spots[i].x, spots[i].y, 0f);
                int order = 100 - Mathf.RoundToInt(spots[i].y * 4f);

                MakeSprite("Shadow", go.transform, CyberArt.ShadowOval, Color.white, 2, new Vector3(0, -0.04f, 0), new Vector3(0.84f, 0.34f, 1f), false);
                // Dim warm evening silhouette shading so bystanders blend naturally with the rainy street!
                var sr = MakeSprite("Citizen", go.transform, CyberArt.GetSpectatorSprite(i), new Color(0.72f, 0.66f, 0.60f, 1f), order, Vector3.zero, new Vector3(1.05f, 1.05f, 1f), false);
                sr.flipX = spots[i].x > 0f;

                _spectators[i] = new Spectator
                {
                    Tf = go.transform,
                    BasePos = go.transform.position,
                    Phase = Random.Range(0f, Mathf.PI * 2f),
                    CheerTimer = 0f
                };
            }
        }

        public void CheerSpectators(float dur = 0.85f)
        {
            if (_spectators == null) return;
            for (int i = 0; i < _spectators.Length; i++)
                _spectators[i].CheerTimer = Mathf.Max(_spectators[i].CheerTimer, dur + Random.Range(0f, 0.3f));
        }

        // 12 Ornate Wrought-Iron Istanbul Streetlamps casting DIM WARM YELLOW/AMBER LIGHT ("Los Sari Isik")!
        private void BuildDimAmberStreetLamps()
        {
            float hh = NocturneConfig.ArenaHalfH;

            (Vector2 pos, bool north, Color col)[] lamps =
            {
                (new Vector2(-17.8f,  hh + 0.25f), true,  WarmSodium),
                (new Vector2( -5.4f,  hh + 0.25f), true,  DimAmber),
                (new Vector2(  5.4f,  hh + 0.25f), true,  WarmLantern),
                (new Vector2( 17.8f,  hh + 0.25f), true,  WarmSodium),

                (new Vector2(-17.5f, -hh - 0.55f), false, DimAmber),
                (new Vector2( -5.4f, -hh - 0.55f), false, WarmSodium),
                (new Vector2(  5.4f, -hh - 0.55f), false, WarmLantern),
                (new Vector2( 17.5f, -hh - 0.55f), false, DimAmber)
            };

            _lampGlows = new LampGlow[lamps.Length];
            for (int i = 0; i < lamps.Length; i++)
            {
                var l = lamps[i];
                var go = new GameObject($"IstanbulLamp_{i}");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(l.pos.x, l.pos.y, 0f);

                int baseOrder = 100 - Mathf.RoundToInt(l.pos.y * 4f);
                MakeSprite("BaseShadow", go.transform, CyberArt.ShadowOval, Color.white, 2, Vector3.zero, new Vector3(1.05f, 0.42f, 1f), false);
                // Ornate hand-crafted pixel-art Istanbul wrought-iron lamp post!
                MakeSprite("LampPost", go.transform, CyberArt.PropStreetLamp, Color.white, baseOrder, Vector3.zero, Vector3.one * 1.15f, false);

                // Soft dim warm amber halo around lantern glass (NO HDR > 1.0, NO white blowout!)
                var halo = MakeSprite("WarmHalo", go.transform, CyberArt.CircleSoft, new Color(l.col.r, l.col.g, l.col.b, 0.20f), baseOrder + 2, new Vector3(0f, 2.55f, 0f), new Vector3(3.1f, 3.1f, 1f), true);

                // Soft dim golden-amber light pool onto wet cobblestones below
                float poolOffsetY = l.north ? -1.4f : 1.4f;
                var pool = MakeSprite("RoadPool", go.transform, CyberArt.CircleSoft, new Color(l.col.r, l.col.g, l.col.b, 0.16f), 1, new Vector3(0f, poolOffsetY, 0f), new Vector3(6.2f, 3.2f, 1f), true);

                _lampGlows[i] = new LampGlow { HaloSr = halo, PoolSr = pool, Phase = Random.Range(0f, 12f) };
            }
        }

        private static SpriteRenderer MakeSprite(string n, Transform p, Sprite s, Color c, int order, Vector3 pos, Vector3 scale, bool add)
        {
            var go = new GameObject(n);
            go.transform.SetParent(p, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = s;
            sr.material = add ? CyberArt.AdditiveMat : CyberArt.DefaultMat;
            sr.color = c;
            sr.sortingOrder = order;
            return sr;
        }

        // Living Midnight Paris 2121 Traffic: Passing Cyber-Cars (with headlight beams + Doppler SFX!) & Patrol Hover-Drones!
        private void BuildLivingMidnightTraffic()
        {
            float hh = NocturneConfig.ArenaHalfH;

            // 2 Passing Cyber-Cars: Car 0 glides along the upper background boulevard lane; Car 1 cruises along the lower foreground expressway!
            _cars = new CyberCarItem[2];
            for (int i = 0; i < 2; i++)
            {
                bool bgLane = (i == 0);
                float baseY = bgLane ? (hh + 0.85f) : (-hh - 1.55f);
                int order = bgLane ? -12 : 245;

                var go = new GameObject($"CyberCar_{i}");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(-42f, baseY, 0f);

                MakeSprite("Shadow", go.transform, CyberArt.ShadowOval, new Color(1, 1, 1, 0.85f), order - 1, new Vector3(0f, -0.22f, 0f), new Vector3(4.6f, 0.95f, 1f), false);
                var body = MakeSprite("Body", go.transform, CyberArt.PropCyberCar, bgLane ? new Color(0.76f, 0.76f, 0.88f, 1f) : new Color(0.64f, 0.62f, 0.76f, 1f), order, Vector3.zero, bgLane ? new Vector3(1.05f, 1.05f, 1f) : new Vector3(1.22f, 1.22f, 1f), false);
                var head = MakeSprite("Headlight", go.transform, CyberArt.CircleSoft, new Color(0.95f, 0.84f, 0.50f, 0.18f), order + 1, new Vector3(3.8f, 0.25f, 0f), new Vector3(5.8f, 1.35f, 1f), true);
                var tail = MakeSprite("Taillight", go.transform, CyberArt.CircleSoft, new Color(0.96f, 0.12f, 0.24f, 0.22f), order + 1, new Vector3(-2.6f, 0.30f, 0f), new Vector3(3.2f, 0.85f, 1f), true);

                go.SetActive(false);
                _cars[i] = new CyberCarItem
                {
                    Tf = go.transform,
                    BodySr = body,
                    HeadlightSr = head,
                    TaillightSr = tail,
                    BaseY = baseY,
                    Speed = bgLane ? 17.5f : 23.0f,
                    WaitTimer = i == 0 ? 3.5f : 9.5f,
                    MovingRight = bgLane,
                    Active = false,
                    SoundPlayed = false
                };
            }

            // 3 Animated Hover Patrol Drones cruising smoothly above the Parisian boulevard with sweeping neon scanner cones!
            _drones = new HoverDroneItem[3];
            for (int i = 0; i < 3; i++)
            {
                bool right = (i % 2 == 0);
                float baseY = hh + 1.4f + (i * 0.95f);
                Color bc = i % 2 == 0 ? NeonPurple : NeonGreen;

                var go = new GameObject($"HoverDrone_{i}");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(Random.Range(-24f, 24f), baseY, 0f);

                MakeSprite("DroneBody", go.transform, CyberArt.PropHoverDrone, new Color(0.84f, 0.86f, 0.96f, 1f), -14, Vector3.zero, Vector3.one * 0.95f, false);
                var beam = MakeSprite("ScanBeam", go.transform, CyberArt.CircleSoft, new Color(bc.r, bc.g, bc.b, 0.12f), -15, new Vector3(0f, -1.6f, 0f), new Vector3(2.4f, 3.8f, 1f), true);
                var beacon = MakeSprite("WingBeacon", go.transform, CyberArt.CircleSharp, new Color(0.95f, 0.16f, 0.28f, 0.85f), -13, new Vector3(0.45f, 0.18f, 0f), Vector3.one * 0.14f, true);

                _drones[i] = new HoverDroneItem
                {
                    Tf = go.transform,
                    BeamSr = beam,
                    BeaconSr = beacon,
                    BaseY = baseY,
                    Speed = Random.Range(3.2f, 5.4f),
                    Phase = i * 2.1f,
                    MovingRight = right
                };
            }
        }

        private void BuildRichRainSystem()
        {
            const int count = 46;
            _rain = new RainItem[count];
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject($"Rain_{i}");
                go.transform.SetParent(transform, false);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = CyberArt.RainDrop;
                sr.material = CyberArt.AdditiveMat;
                // Subtle dim warm amber/rain-mist streaks (NEVER stark bright white!)
                Color rc = i % 2 == 0
                    ? new Color(0.66f, 0.56f, 0.38f, Random.Range(0.08f, 0.16f))
                    : new Color(0.46f, 0.48f, 0.54f, Random.Range(0.07f, 0.14f));
                sr.color = rc;
                sr.sortingOrder = 260;

                go.transform.position = new Vector3(Random.Range(-25f, 25f), Random.Range(-16f, 16f), 0f);
                go.transform.rotation = Quaternion.Euler(0, 0, -14f);
                go.transform.localScale = new Vector3(Random.Range(0.45f, 0.70f), Random.Range(0.85f, 1.50f), 1f);

                _rain[i] = new RainItem { Tf = go.transform, Vel = new Vector2(-4.0f, -18.0f) * Random.Range(0.85f, 1.25f) };
            }
        }

        public void SetPlayerPos(Vector2 p)
        {
            _lastPlayerPos = p;
            if (_arenaMat != null) _arenaMat.SetVector(PropPlayerPos, new Vector4(p.x, p.y, 0, 0));
        }

        public void SetAtmosphereKills(int kills)
        {
            // Escalates smoothly from calm dim-amber dusk (0 kills) -> blazing ember dusk (35) -> crimson storm (85+)!
            _targetAtmosphere = Mathf.Clamp01(kills / 85f);
        }

        public void SetDragonSilhouette(float target) => _targetDragon = target;
        public void SetBossDarkness(float target) => _targetBossDark = target;

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            float t = Time.unscaledTime;

            _dragonSilhouette = Mathf.MoveTowards(_dragonSilhouette, _targetDragon, dt * 8f);
            _bossDarkness = Mathf.MoveTowards(_bossDarkness, _targetBossDark, dt * 1.4f);
            _atmosphere = Mathf.MoveTowards(_atmosphere, _targetAtmosphere, dt * 0.45f);

            if (_arenaMat != null)
            {
                if (Mathf.Abs(_dragonSilhouette - _lastDragonSent) > 0.001f) { _lastDragonSent = _dragonSilhouette; _arenaMat.SetFloat(PropDragonMode, _dragonSilhouette); }
                if (Mathf.Abs(_bossDarkness - _lastBossSent) > 0.001f) { _lastBossSent = _bossDarkness; _arenaMat.SetFloat(PropBossDarkness, _bossDarkness); }
                if (Mathf.Abs(_atmosphere - _lastAtmosSent) > 0.001f) { _lastAtmosSent = _atmosphere; _arenaMat.SetFloat(PropAtmosphere, _atmosphere); }
            }

            // Moody midnight neon streetlamp glow (toned down so ZERO bright white washout occurs!)
            if (_lampGlows != null)
            {
                float bossDim = 1f - _bossDarkness * 0.55f;
                for (int i = 0; i < _lampGlows.Length; i++)
                {
                    Color baseC = i % 2 == 0 ? NeonPurple : NeonGreen;
                    Color curLampCol = Color.Lerp(baseC, StormCrimson, _atmosphere * 0.45f);
                    float f = (0.90f + 0.10f * Mathf.Sin(t * (2.4f + _atmosphere * 2.2f) + _lampGlows[i].Phase)) * bossDim;
                    _lampGlows[i].HaloSr.color = new Color(curLampCol.r, curLampCol.g, curLampCol.b, 0.14f * f);
                    _lampGlows[i].PoolSr.color = new Color(curLampCol.r, curLampCol.g, curLampCol.b, 0.12f * f);
                }
            }

            // Animate Flickering Parisian Storefront Neon Signs!
            if (_neonSigns != null)
            {
                for (int i = 0; i < _neonSigns.Length; i++)
                {
                    var ns = _neonSigns[i];
                    float wave = Mathf.Sin(t * 2.2f + ns.Phase);
                    // Occasional authentic cyberpunk neon-tube micro-flicker
                    float flick = (Mathf.Sin(t * 29f + ns.Phase * 3.1f) > 0.96f) ? 0.35f : (0.86f + 0.14f * wave);
                    ns.SignSr.color = new Color(flick, flick, flick, 1f);
                    ns.GlowSr.color = new Color(ns.BaseCol.r, ns.BaseCol.g, ns.BaseCol.b, 0.14f * flick);
                }
            }

            // Animate Blinking Roadwork Hazard Beacons!
            if (_hazardBeacons != null)
            {
                for (int i = 0; i < _hazardBeacons.Length; i++)
                {
                    float blink = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(t * 4.2f + _hazardBeacons[i].Phase)), 3f);
                    _hazardBeacons[i].GlowSr.color = new Color(0.95f, 0.16f, 0.28f, 0.04f + blink * 0.24f);
                }
            }

            // Animate Passing Midnight Paris Cyber-Cars + Doppler Car Pass-By Audio!
            if (_cars != null)
            {
                float bound = NocturneConfig.ArenaHalfW + 14f;
                for (int i = 0; i < _cars.Length; i++)
                {
                    var car = _cars[i];
                    if (!car.Active)
                    {
                        car.WaitTimer -= dt;
                        if (car.WaitTimer <= 0f)
                        {
                            car.Active = true;
                            car.SoundPlayed = false;
                            car.MovingRight = Random.value > 0.5f;
                            car.Tf.gameObject.SetActive(true);
                            car.Tf.position = new Vector3(car.MovingRight ? -bound : bound, car.BaseY, 0f);
                            car.BodySr.flipX = !car.MovingRight;
                            float dirSign = car.MovingRight ? 1f : -1f;
                            car.HeadlightSr.transform.localPosition = new Vector3(3.8f * dirSign, 0.25f, 0f);
                            car.TaillightSr.transform.localPosition = new Vector3(-2.6f * dirSign, 0.30f, 0f);
                        }
                    }
                    else
                    {
                        float dirSign = car.MovingRight ? 1f : -1f;
                        Vector3 cp = car.Tf.position;
                        cp.x += dirSign * car.Speed * dt;
                        cp.y = car.BaseY + Mathf.Sin(t * 18f + i * 2f) * 0.025f;
                        car.Tf.position = cp;

                        if (!car.SoundPlayed && Mathf.Abs(cp.x - _lastPlayerPos.x) < 16f)
                        {
                            car.SoundPlayed = true;
                            NocturneAudio.Instance?.PlayCarPassBy();
                        }

                        if (Mathf.Abs(cp.x) > bound + 2f)
                        {
                            car.Active = false;
                            car.Tf.gameObject.SetActive(false);
                            car.WaitTimer = Random.Range(6.5f, 13.5f);
                        }
                    }
                    _cars[i] = car;
                }
            }

            // Animate Cruising Hover Patrol Drones above the boulevard!
            if (_drones != null)
            {
                float dBound = NocturneConfig.ArenaHalfW + 10f;
                for (int i = 0; i < _drones.Length; i++)
                {
                    var d = _drones[i];
                    Vector3 dp = d.Tf.position;
                    dp.x += (d.MovingRight ? 1f : -1f) * d.Speed * dt;
                    dp.y = d.BaseY + Mathf.Sin(t * 2.6f + d.Phase) * 0.28f;
                    if (dp.x > dBound) d.MovingRight = false;
                    else if (dp.x < -dBound) d.MovingRight = true;
                    d.Tf.position = dp;

                    // Sweeping searchlight beam & blinking wing beacon
                    d.BeamSr.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 1.9f + d.Phase) * 24f);
                    float st = Mathf.Sin(t * 7.5f + d.Phase) > 0.4f ? 0.92f : 0.12f;
                    d.BeaconSr.color = new Color(0.95f, 0.16f, 0.28f, st);
                    _drones[i] = d;
                }
            }

            // Drifting burning ash/embers across the rainy street once atmosphere heats up (20+ kills!)
            if (_atmosphere > 0.22f)
            {
                _stormEmberTimer -= dt;
                if (_stormEmberTimer <= 0f)
                {
                    _stormEmberTimer = Mathf.Lerp(0.32f, 0.09f, _atmosphere);
                    Vector2 ep = new Vector2(
                        Random.Range(-NocturneConfig.ArenaHalfW, NocturneConfig.ArenaHalfW),
                        Random.Range(-NocturneConfig.ArenaHalfH, NocturneConfig.ArenaHalfH));
                    CombatVfx.Instance?.SpawnHeroEmber(ep);
                }
            }

            // Subtle warm street steam wisps rising from storm grates
            if (_steamGrates != null)
            {
                _steamTimer -= dt;
                if (_steamTimer <= 0f)
                {
                    _steamTimer = 0.45f;
                    Vector2 g = _steamGrates[Random.Range(0, _steamGrates.Length)];
                    CombatVfx.Instance?.SpawnStreetMist(g);
                }
            }

            // Spectator proximity crowd cheer! Running near the side crowd triggers live cheers & jumping fans!
            if (_crowdCheerCd > 0f) _crowdCheerCd -= dt;
            bool playing = NocturneBladeManager.Instance != null && NocturneBladeManager.Instance.State == GameState.Playing;
            if (_spectators != null)
            {
                int closestIdx = -1;
                float closestSq = 4.4f * 4.4f;
                for (int i = 0; i < _spectators.Length; i++)
                {
                    var s = _spectators[i];
                    if (playing)
                    {
                        float dSq = ((Vector2)s.BasePos - _lastPlayerPos).sqrMagnitude;
                        if (dSq < closestSq)
                        {
                            closestSq = dSq;
                            closestIdx = i;
                            s.CheerTimer = Mathf.Max(s.CheerTimer, 0.9f);
                        }
                    }

                    float yOff = Mathf.Sin(t * 2.4f + s.Phase) * 0.04f;
                    if (s.CheerTimer > 0f)
                    {
                        s.CheerTimer -= dt;
                        yOff += Mathf.Abs(Mathf.Sin(t * 14f + s.Phase)) * 0.26f;
                    }
                    Vector3 bp = s.BasePos;
                    s.Tf.position = new Vector3(bp.x, bp.y + yOff, bp.z);
                    _spectators[i] = s;
                }

                if (closestIdx >= 0 && _crowdCheerCd <= 0f)
                {
                    _crowdCheerCd = 5.4f;
                    NocturneAudio.Instance?.PlayCrowdCheer();
                    Vector2 spPos = _spectators[closestIdx].BasePos;
                    NocturneEvents.RaiseCallout(spPos + Vector2.up * 1.1f, Loc.RandomCrowdShout(), NocturneConfig.NeonGold);
                    CheerSpectators(1.1f);
                }
            }

            _rippleTimer -= dt;
            if (_rippleTimer <= 0f)
            {
                _rippleTimer = Mathf.Lerp(0.075f, 0.045f, _atmosphere);
                Vector2 rp = new Vector2(
                    Random.Range(-NocturneConfig.ArenaHalfW + 0.5f, NocturneConfig.ArenaHalfW - 0.5f),
                    Random.Range(-NocturneConfig.ArenaHalfH + 0.5f, NocturneConfig.ArenaHalfH - 0.5f));
                CombatVfx.Instance?.SpawnRainRipple(rp);
            }

            if (_rain == null) return;
            float rainSpeedMult = 1f + _atmosphere * 0.42f;
            for (int i = 0; i < _rain.Length; i++)
            {
                Vector3 p = _rain[i].Tf.position;
                p.x += _rain[i].Vel.x * rainSpeedMult * dt;
                p.y += _rain[i].Vel.y * rainSpeedMult * dt;
                if (p.y < -16f) { p.y = 16f; p.x = Random.Range(-32f, 34f); }
                if (p.x < -33f) p.x += 66f;
                _rain[i].Tf.position = p;
            }
        }
    }
}
