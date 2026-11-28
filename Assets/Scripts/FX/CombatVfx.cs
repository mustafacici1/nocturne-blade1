using System.Collections.Generic;
using UnityEngine;

namespace NocturneBlade
{
    // Optimized Zero-GC Nocturne VFX: pre-warmed sprite/beam/decal pools, cached Transforms,
    // 2.5D bouncing dismemberment gibs, arterial blood sprays & wet street ripples!
    public class CombatVfx : MonoBehaviour
    {
        public static CombatVfx Instance { get; private set; }

        private const int MaxFloorDecals = 200;
        private readonly Queue<SpriteRenderer> _bloodDecals = new Queue<SpriteRenderer>(MaxFloorDecals);
        private readonly Stack<SpriteRenderer> _decalPool = new Stack<SpriteRenderer>(MaxFloorDecals);
        private Transform _decalParent;

        private const int MaxFloorGibs = 44;
        private readonly Queue<SpriteRenderer> _settledGibs = new Queue<SpriteRenderer>(MaxFloorGibs);

        private struct PhysicsGib
        {
            public SpriteRenderer Sr;
            public Transform Tf;
            public Vector2 GroundPos;
            public Vector2 GroundVel;
            public float Height;
            public float Vz;
            public float Angle;
            public float AngVel;
            public int BouncesLeft;
            public bool IsBloodDrop;
            public float Age;
            public float MaxAirTime;
        }
        private readonly List<PhysicsGib> _gibs = new List<PhysicsGib>(96);

        private struct FxSprite
        {
            public SpriteRenderer Sr;
            public Transform Tf;
            public Vector2 Pos;
            public Vector2 Vel;
            public float Age;
            public float Life;
            public Vector3 StartScale;
            public Vector3 EndScale;
            public float Drag;
            public float AngVel;
            public float Angle;
            public bool AlignVel;
            public Color Color;
        }
        private readonly List<FxSprite> _fx = new List<FxSprite>(320);

        private struct AnimFx
        {
            public SpriteRenderer Sr;
            public Sprite[] Frames;
            public float Age;
            public float Fps;
            public float HoldFade;
            public Color Color;
        }
        private readonly List<AnimFx> _animFx = new List<AnimFx>(72);

        private readonly Stack<SpriteRenderer> _pool = new Stack<SpriteRenderer>(360);

        private struct BeamFx { public LineRenderer Lr; public float Age; public float Dur; public float Width; public Color Col; }
        private readonly List<BeamFx> _beams = new List<BeamFx>(24);
        private readonly Stack<LineRenderer> _beamPool = new Stack<LineRenderer>(24);

        public void Initialize()
        {
            Instance = this;
            _decalParent = new GameObject("FloorBloodDecals").transform;
            _decalParent.SetParent(transform, false);
            PrewarmPools(110, 8, 40);
        }

        private void PrewarmPools(int fxCount, int beamCount, int decalCount)
        {
            for (int i = 0; i < fxCount; i++)
            {
                var go = new GameObject("CyberFx");
                go.transform.SetParent(transform, false);
                var sr = go.AddComponent<SpriteRenderer>();
                go.SetActive(false);
                _pool.Push(sr);
            }
            for (int i = 0; i < beamCount; i++)
            {
                var go = new GameObject("DragonBeam");
                go.transform.SetParent(transform, false);
                var lr = go.AddComponent<LineRenderer>();
                lr.useWorldSpace = true;
                lr.positionCount = 2;
                lr.material = CyberArt.AdditiveMat;
                lr.sortingOrder = 235;
                go.SetActive(false);
                _beamPool.Push(lr);
            }
            for (int i = 0; i < decalCount; i++)
            {
                var go = new GameObject("BloodSplat");
                go.transform.SetParent(_decalParent, false);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = CyberArt.BloodSplat;
                sr.material = CyberArt.DefaultMat;
                sr.sortingOrder = 1;
                go.SetActive(false);
                _decalPool.Push(sr);
            }
        }

        // Zero-GC recycling on arena reset (NO Destroy calls!)
        public void ClearFloorDecals()
        {
            while (_bloodDecals.Count > 0)
            {
                var sr = _bloodDecals.Dequeue();
                if (sr != null)
                {
                    sr.gameObject.SetActive(false);
                    _decalPool.Push(sr);
                }
            }
            while (_settledGibs.Count > 0)
            {
                var sr = _settledGibs.Dequeue();
                if (sr != null)
                {
                    sr.gameObject.SetActive(false);
                    _pool.Push(sr);
                }
            }
            for (int i = _gibs.Count - 1; i >= 0; i--)
            {
                _gibs[i].Sr.gameObject.SetActive(false);
                _pool.Push(_gibs[i].Sr);
            }
            _gibs.Clear();
        }

        public void StampFloorBlood(Vector2 pos, Vector2 slashDir, float scale = 1f)
        {
            SpriteRenderer sr;
            if (_bloodDecals.Count >= MaxFloorDecals)
            {
                sr = _bloodDecals.Dequeue();
            }
            else if (_decalPool.Count > 0)
            {
                sr = _decalPool.Pop();
                sr.gameObject.SetActive(true);
            }
            else
            {
                var go = new GameObject("BloodSplat");
                go.transform.SetParent(_decalParent, false);
                sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = CyberArt.BloodSplat;
                sr.material = CyberArt.DefaultMat;
                sr.sortingOrder = 1;
            }

            Vector2 offset = slashDir.sqrMagnitude > 0.01f ? slashDir.normalized * Random.Range(0.22f, 0.95f) : Random.insideUnitCircle * 0.4f;
            Transform tf = sr.transform;
            tf.position = new Vector3(pos.x + offset.x, pos.y + offset.y, 0f);
            tf.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(slashDir.y, slashDir.x) * Mathf.Rad2Deg + Random.Range(-25f, 25f));
            tf.localScale = new Vector3(Random.Range(0.95f, 1.55f) * scale, Random.Range(0.65f, 1.05f) * scale, 1f);
            sr.color = new Color(Random.Range(0.55f, 0.80f), 0.02f, Random.Range(0.06f, 0.14f), 0.88f);
            _bloodDecals.Enqueue(sr);
        }

        public void SpawnDismemberment(Vector2 pos, Vector2 slashDir, bool isBoss)
        {
            Vector2 dir = slashDir.sqrMagnitude > 0.01f ? slashDir.normalized : Vector2.right;
            float baseAng = Mathf.Atan2(dir.y, dir.x);
            float scale = isBoss ? 1.40f : 1.0f;

            SpawnSingleGib(CyberArt.GoreHead, pos + new Vector2(0, 0.10f),
                dir * Random.Range(6.5f, 11.5f) + Random.insideUnitCircle * 2.2f,
                0.85f, Random.Range(6.5f, 9.5f), Random.Range(-720f, 720f), scale, false);

            Vector2 sideDir = Quaternion.Euler(0, 0, Random.value < 0.5f ? 38f : -38f) * dir;
            SpawnSingleGib(CyberArt.GoreTorso, pos,
                sideDir * Random.Range(4.5f, 8.0f),
                0.55f, Random.Range(4.8f, 7.2f), Random.Range(-520f, 520f), scale, false);

            int dropCount = isBoss ? 18 : 10;
            for (int i = 0; i < dropCount; i++)
            {
                float a = baseAng + Random.Range(-0.85f, 0.85f);
                Vector2 v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Random.Range(4.5f, 14.5f);
                SpawnSingleGib(CyberArt.BloodDrop, pos, v,
                    Random.Range(0.35f, 0.85f), Random.Range(4.2f, 8.8f), 0f, Random.Range(0.55f, 1.05f) * scale, true);
            }
        }

        public void SpawnBloodHitSpray(Vector2 pos, Vector2 hitDir, int count = 7)
        {
            Vector2 dir = hitDir.sqrMagnitude > 0.01f ? hitDir.normalized : Vector2.right;
            float baseAng = Mathf.Atan2(dir.y, dir.x);
            for (int i = 0; i < count; i++)
            {
                float a = baseAng + Random.Range(-0.65f, 0.65f);
                Vector2 v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Random.Range(5.5f, 13.0f);
                SpawnSingleGib(CyberArt.BloodDrop, pos, v,
                    Random.Range(0.35f, 0.72f), Random.Range(3.5f, 6.8f), 0f, Random.Range(0.55f, 0.90f), true);
            }
        }

        private void SpawnSingleGib(Sprite sp, Vector2 groundPos, Vector2 vel, float startH, float vz, float angVel, float scale, bool isBloodDrop)
        {
            if (_gibs.Count >= 84) return;
            var sr = Rent(false, 226);
            Transform tf = sr.transform;
            sr.sprite = sp;
            sr.flipX = false; sr.flipY = false;
            sr.color = Color.white;
            tf.localScale = Vector3.one * scale;
            tf.position = new Vector3(groundPos.x, groundPos.y + startH, 0f);

            _gibs.Add(new PhysicsGib
            {
                Sr = sr,
                Tf = tf,
                GroundPos = groundPos,
                GroundVel = vel,
                Height = startH,
                Vz = vz,
                Angle = Random.Range(0f, 360f),
                AngVel = angVel,
                BouncesLeft = isBloodDrop ? 0 : 1,
                IsBloodDrop = isBloodDrop,
                Age = 0f,
                MaxAirTime = 1.6f
            });
        }

        private void SettleGibOnFloor(SpriteRenderer sr)
        {
            sr.sortingOrder = 4;
            sr.color = new Color(0.82f, 0.78f, 0.80f, 0.94f);
            if (_settledGibs.Count >= MaxFloorGibs)
            {
                var old = _settledGibs.Dequeue();
                if (old != null)
                {
                    old.gameObject.SetActive(false);
                    _pool.Push(old);
                }
            }
            _settledGibs.Enqueue(sr);
        }

        public void SpawnFootSplash(Vector2 pos)
        {
            if (_fx.Count >= 280) return;
            var sr = Rent(true, 16);
            Transform tf = sr.transform;
            sr.sprite = CyberArt.FootSplash;
            sr.flipX = Random.value < 0.5f; sr.flipY = false;
            tf.position = new Vector3(pos.x, pos.y - 0.04f, 0f);
            tf.rotation = Quaternion.identity;
            Color c = new Color(0.68f, 0.54f, 0.34f, 0.34f);
            sr.color = c;
            _fx.Add(new FxSprite
            {
                Sr = sr, Tf = tf, Pos = pos + new Vector2(0, -0.04f), Vel = new Vector2(0, 0.45f), Age = 0f, Life = 0.22f,
                StartScale = new Vector3(0.45f, 0.35f, 1f),
                EndScale = new Vector3(1.05f, 0.85f, 1f),
                Drag = 4f, AngVel = 0f, Angle = 0f, AlignVel = false, Color = c
            });
        }

        // Gentle warm evening mist rising from street storm grates
        public void SpawnStreetMist(Vector2 pos)
        {
            if (_fx.Count >= 260) return;
            var sr = Rent(true, 6);
            Transform tf = sr.transform;
            sr.sprite = CyberArt.CircleSoft;
            sr.flipX = false; sr.flipY = false;
            Vector2 p = pos + new Vector2(Random.Range(-0.35f, 0.35f), Random.Range(-0.1f, 0.1f));
            tf.position = new Vector3(p.x, p.y, 0f);
            tf.rotation = Quaternion.identity;
            Color c = new Color(0.68f, 0.48f, 0.26f, 0.10f);
            sr.color = c;
            _fx.Add(new FxSprite
            {
                Sr = sr, Tf = tf, Pos = p, Vel = new Vector2(Random.Range(-0.25f, 0.15f), Random.Range(0.45f, 0.85f)),
                Age = 0f, Life = 1.45f,
                StartScale = new Vector3(0.55f, 0.38f, 1f),
                EndScale = new Vector3(1.85f, 1.35f, 1f),
                Drag = 0.6f, AngVel = 0f, Angle = 0f, AlignVel = false, Color = c
            });
        }

        // Ambient warm ember sparks rising off the Fire Warrior's flame yatagan!
        public void SpawnHeroEmber(Vector2 pos)
        {
            if (_fx.Count >= 270) return;
            var sr = Rent(true, 210);
            Transform tf = sr.transform;
            sr.sprite = CyberArt.CircleSharp;
            sr.flipX = false; sr.flipY = false;
            tf.position = new Vector3(pos.x, pos.y, 0f);
            tf.rotation = Quaternion.identity;
            Color c = Random.value < 0.5f ? new Color(0.95f, 0.56f, 0.14f, 0.72f) : new Color(0.92f, 0.32f, 0.08f, 0.68f);
            sr.color = c;
            _fx.Add(new FxSprite
            {
                Sr = sr, Tf = tf, Pos = pos,
                Vel = new Vector2(Random.Range(-0.7f, 0.7f), Random.Range(1.2f, 2.4f)),
                Age = 0f, Life = Random.Range(0.32f, 0.58f),
                StartScale = Vector3.one * Random.Range(0.08f, 0.15f),
                EndScale = Vector3.one * 0.02f,
                Drag = 1.5f, AngVel = 0f, Angle = 0f, AlignVel = false, Color = c
            });
        }

        // Grounded boot dust puff on sharp turns, dashes, and lunges!
        public void SpawnFootDust(Vector2 pos, Vector2 moveDir)
        {
            if (_fx.Count >= 275) return;
            Vector2 back = moveDir.sqrMagnitude > 0.01f ? -moveDir.normalized : Vector2.down;
            for (int i = 0; i < 3; i++)
            {
                var sr = Rent(false, 12);
                Transform tf = sr.transform;
                sr.sprite = CyberArt.CircleSoft;
                sr.flipX = false; sr.flipY = false;
                Vector2 p = pos + new Vector2(Random.Range(-0.18f, 0.18f), Random.Range(-0.08f, 0.08f));
                tf.position = new Vector3(p.x, p.y, 0f);
                tf.rotation = Quaternion.identity;
                Color c = new Color(0.38f, 0.32f, 0.28f, 0.42f);
                sr.color = c;
                _fx.Add(new FxSprite
                {
                    Sr = sr, Tf = tf, Pos = p,
                    Vel = back * Random.Range(1.0f, 2.6f) + new Vector2(Random.Range(-0.6f, 0.6f), Random.Range(0.2f, 0.8f)),
                    Age = 0f, Life = Random.Range(0.22f, 0.36f),
                    StartScale = Vector3.one * Random.Range(0.24f, 0.36f),
                    EndScale = Vector3.one * Random.Range(0.62f, 0.88f),
                    Drag = 5.5f, AngVel = 0f, Angle = 0f, AlignVel = false, Color = c
                });
            }
        }

        // Crisp warm amber-crimson blade glint on enemy telegraph wind-up (clear parry cue, no white glare!)
        public void SpawnAmberGlint(Vector2 pos)
        {
            if (_fx.Count >= 280) return;
            var sr = Rent(true, 236);
            Transform tf = sr.transform;
            sr.sprite = CyberArt.StarBurst;
            sr.flipX = false; sr.flipY = false;
            tf.position = new Vector3(pos.x, pos.y, 0f);
            tf.rotation = Quaternion.Euler(0, 0, Random.Range(0f, 45f));
            Color c = new Color(0.95f, 0.56f, 0.14f, 0.85f);
            sr.color = c;
            _fx.Add(new FxSprite
            {
                Sr = sr, Tf = tf, Pos = pos, Vel = Vector2.zero, Age = 0f, Life = 0.22f,
                StartScale = Vector3.one * 0.16f, EndScale = Vector3.one * 0.85f,
                Drag = 0f, AngVel = 180f, Angle = 0f, AlignVel = false, Color = c
            });
        }

        public void SpawnSheetFx(Sprite[] frames, Vector2 pos, float angleDeg, float scale, float fps, Color col, bool additive, int order, bool flipX = false, float holdFade = 0f)
        {
            if (frames == null || frames.Length == 0 || _animFx.Count >= 68) return;
            var sr = Rent(additive, order);
            Transform tf = sr.transform;
            sr.sprite = frames[0];
            sr.flipX = flipX;
            sr.flipY = false;
            tf.position = new Vector3(pos.x, pos.y, 0f);
            tf.rotation = Quaternion.Euler(0, 0, angleDeg);
            tf.localScale = Vector3.one * scale;
            sr.color = col;

            _animFx.Add(new AnimFx
            {
                Sr = sr,
                Frames = frames,
                Age = 0f,
                Fps = fps,
                HoldFade = holdFade,
                Color = col
            });
        }

        public void SpawnDeathAnim(Sprite[] deathFrames, Vector2 pos, bool flipX, float scale, Color tint)
        {
            if (deathFrames == null || deathFrames.Length == 0) return;
            SpawnSheetFx(deathFrames, pos, 0f, scale, 15f, tint, false, 14, flipX, 0.50f);
        }

        public void SpawnRainRipple(Vector2 pos)
        {
            if (_fx.Count >= 260) return;
            var sr = Rent(true, 2);
            Transform tf = sr.transform;
            sr.sprite = CyberArt.RainRipple;
            sr.flipX = false; sr.flipY = false;
            tf.position = new Vector3(pos.x, pos.y, 0f);
            tf.rotation = Quaternion.identity;
            Color c = new Color(0.72f, 0.52f, 0.26f, 0.22f);
            sr.color = c;
            _fx.Add(new FxSprite
            {
                Sr = sr, Tf = tf, Pos = pos, Vel = Vector2.zero, Age = 0f, Life = 0.42f,
                StartScale = new Vector3(0.18f, 0.14f, 1f),
                EndScale = new Vector3(0.95f, 0.72f, 1f),
                Drag = 0f, AngVel = 0f, Angle = 0f, AlignVel = false, Color = c
            });
        }

        public void SpawnDangerZone(Vector2 pos, float radius, float dur, Color col)
        {
            var sr = Rent(true, 5);
            Transform tf = sr.transform;
            sr.sprite = CyberArt.DangerZone;
            sr.flipX = false; sr.flipY = false;
            tf.position = new Vector3(pos.x, pos.y, 0f);
            tf.rotation = Quaternion.identity;
            Color c = new Color(col.r, col.g, col.b, 0.85f);
            sr.color = c;
            float s = radius * 1.05f;
            _fx.Add(new FxSprite
            {
                Sr = sr, Tf = tf, Pos = pos, Vel = Vector2.zero, Age = 0f, Life = dur,
                StartScale = new Vector3(s * 0.4f, s * 0.30f, 1f),
                EndScale = new Vector3(s, s * 0.78f, 1f),
                Drag = 0f, AngVel = 40f, Angle = 0f, AlignVel = false, Color = c
            });
        }

        public void SpawnCutLine(Vector2 pos, float angleDeg, Color col, float scale = 1f, bool crossCut = false)
        {
            SpawnCutSingle(pos, angleDeg + Random.Range(-16f, 16f), col, scale);
            if (crossCut)
                SpawnCutSingle(pos, angleDeg + 90f + Random.Range(-14f, 14f), NocturneConfig.NeonGold, scale * 0.80f);
        }

        private void SpawnCutSingle(Vector2 pos, float angleDeg, Color col, float scale)
        {
            var sr = Rent(true, 232);
            Transform tf = sr.transform;
            sr.sprite = CyberArt.CutLine;
            sr.flipX = false; sr.flipY = false;
            tf.position = new Vector3(pos.x, pos.y, 0f);
            tf.rotation = Quaternion.Euler(0, 0, angleDeg);
            Color c = Color.Lerp(col, NocturneConfig.NeonGold, 0.25f) * 1.35f;
            sr.color = c;

            _fx.Add(new FxSprite
            {
                Sr = sr, Tf = tf, Pos = pos, Vel = Vector2.zero, Age = 0f, Life = 0.14f,
                StartScale = new Vector3(1.55f * scale, 0.95f * scale, 1f),
                EndScale = new Vector3(2.25f * scale, 0.08f * scale, 1f),
                Drag = 0f, AngVel = 0f, Angle = angleDeg, AlignVel = false, Color = c
            });
        }

        public void SpawnKatanaSlash(Vector2 pos, float angleDeg, bool flip, float scale, Color col)
        {
            var sr = Rent(true, 224);
            Transform tf = sr.transform;
            sr.sprite = CyberArt.SlashSmear;
            sr.flipX = false;
            sr.flipY = flip;
            tf.position = new Vector3(pos.x, pos.y, 0f);
            tf.rotation = Quaternion.Euler(0, 0, angleDeg);
            Color c = col * 1.25f;
            sr.color = c;

            _fx.Add(new FxSprite
            {
                Sr = sr, Tf = tf, Pos = pos, Vel = Vector2.zero, Age = 0f, Life = 0.12f,
                StartScale = Vector3.one * (scale * 0.72f), EndScale = Vector3.one * (scale * 1.02f),
                Drag = 0f, AngVel = 0f, Angle = angleDeg, AlignVel = false, Color = c
            });

            bool blueTone = col.b > col.r;
            var sheet = blueTone ? KaraKilicAssetBank.VfxSlashBlue : KaraKilicAssetBank.VfxSlashRed;
            SpawnSheetFx(sheet, pos, angleDeg - 90f, scale * 0.72f, 36f, col * 1.25f, true, 228);
        }

        public void SpawnFireballExplosion(Vector2 pos, int style, float scale = 1f)
        {
            Color col = style == 1 ? NocturneConfig.NeonCyan : (style == 2 ? NocturneConfig.CyberPurple : NocturneConfig.NeonGold);
            Sprite[] sheet = style == 1 ? KaraKilicAssetBank.VfxBurstBlue
                : (style == 2 ? KaraKilicAssetBank.VfxBurstPurple : KaraKilicAssetBank.VfxBurstRed);
            SpawnSheetFx(sheet, pos, Random.Range(0f, 360f), 1.30f * scale, 28f, col * 1.45f, true, 232);
            SpawnFx(CyberArt.ShockRing, pos, Vector2.zero, 0.22f, Vector3.one * (0.28f * scale), Vector3.one * (1.85f * scale), 0f, false, col * 1.35f, true, 230);

            for (int i = 0; i < 9; i++)
            {
                float a = Random.Range(0f, Mathf.PI * 2f);
                Vector2 v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Random.Range(7f, 15f) * scale;
                SpawnFx(CyberArt.BulletStreak, pos, v, Random.Range(0.14f, 0.28f),
                    new Vector3(0.55f * scale, 0.30f * scale, 1f), Vector3.one * 0.06f, 6.8f, true, col * 1.45f, true, 231);
            }
        }

        public void SpawnDragonBeam(Vector2 a, Vector2 b, Color col)
        {
            LineRenderer lr;
            if (_beamPool.Count > 0) { lr = _beamPool.Pop(); lr.gameObject.SetActive(true); }
            else
            {
                var go = new GameObject("DragonBeam");
                go.transform.SetParent(transform, false);
                lr = go.AddComponent<LineRenderer>();
                lr.useWorldSpace = true;
                lr.positionCount = 2;
                lr.material = CyberArt.AdditiveMat;
                lr.sortingOrder = 235;
            }
            lr.SetPosition(0, new Vector3(a.x, a.y, 0f));
            lr.SetPosition(1, new Vector3(b.x, b.y, 0f));
            lr.startWidth = 0.52f;
            lr.endWidth = 0.22f;
            lr.startColor = NocturneConfig.NeonGold * 1.4f;
            lr.endColor = col * 1.4f;
            _beams.Add(new BeamFx { Lr = lr, Age = 0f, Dur = 0.28f, Width = 0.52f, Col = col * 1.4f });

            Vector2 mid = (a + b) * 0.5f;
            float ang = Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg;
            SpawnSheetFx(KaraKilicAssetBank.VfxBurstRed, mid, ang, 1.45f, 28f, col * 1.35f, true, 236);
        }

        public void SpawnAfterimage(Vector2 pos, Color col)
        {
            var sr = Rent(true, 18);
            Transform tf = sr.transform;
            sr.sprite = KaraKilicAssetBank.Hero.IsValid ? KaraKilicAssetBank.Hero.Dash[2] : CyberArt.RectSolid;
            sr.flipX = NocturnePlayer.Instance != null && NocturnePlayer.Instance.Rig != null && NocturnePlayer.Instance.Rig.FacingLeft;
            sr.flipY = false;
            tf.position = new Vector3(pos.x, pos.y, 0f);
            tf.rotation = Quaternion.identity;
            Color c = new Color(col.r, col.g, col.b, 0.45f);
            sr.color = c;
            Vector3 s0 = KaraKilicAssetBank.Hero.IsValid ? Vector3.one * 1.06f : new Vector3(0.42f, 0.78f, 1f);
            _fx.Add(new FxSprite
            {
                Sr = sr, Tf = tf, Pos = pos, Vel = Vector2.zero, Age = 0f, Life = 0.19f,
                StartScale = s0, EndScale = s0 * 0.92f,
                Drag = 0f, AngVel = 0f, Angle = 0f, AlignVel = false, Color = c
            });
        }

        public void SpawnBloodExplosion(Vector2 pos, Vector2 slashDir, float scale = 1f)
        {
            Vector2 center = pos + new Vector2(0, 0.55f);
            float ang = Mathf.Atan2(slashDir.y, slashDir.x) * Mathf.Rad2Deg;
            SpawnSheetFx(KaraKilicAssetBank.VfxBurstRed, center, ang, 1.15f * scale, 30f, NocturneConfig.NeonPink * 1.40f, true, 228);

            int count = Mathf.RoundToInt(12 * scale);
            float baseAng = Mathf.Atan2(slashDir.y, slashDir.x);
            for (int i = 0; i < count; i++)
            {
                float a = baseAng + Random.Range(-0.95f, 0.95f);
                float spd = Random.Range(7f, 18f) * scale;
                Vector2 v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * spd;
                bool isSpark = i % 4 == 0;
                Color c = isSpark ? NocturneConfig.NeonGold * 1.45f : NocturneConfig.BloodRed * 1.45f;
                SpawnFx(CyberArt.BulletStreak, center, v, Random.Range(0.16f, 0.34f),
                    new Vector3(0.62f * scale, 0.34f * scale, 1f), new Vector3(0.08f, 0.06f, 1f),
                    5.8f, true, c, isSpark, 225);
            }
        }

        public void SpawnSwordClash(Vector2 pos)
        {
            SpawnSheetFx(KaraKilicAssetBank.VfxClashBlue, pos, Random.Range(0f, 360f), 1.15f, 32f, NocturneConfig.NeonCyan * 1.45f, true, 234);
            SpawnFx(CyberArt.ShockRing, pos, Vector2.zero, 0.22f, Vector3.one * 0.24f, Vector3.one * 1.85f, 0f, false, NocturneConfig.NeonCyan * 1.4f, true, 232);
            for (int i = 0; i < 9; i++)
            {
                float a = Random.Range(0f, Mathf.PI * 2f);
                Vector2 v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Random.Range(9f, 17f);
                Color col = (i % 2 == 0 ? NocturneConfig.NeonGold : NocturneConfig.NeonCyan) * 1.45f;
                SpawnFx(CyberArt.BulletStreak, pos, v, Random.Range(0.13f, 0.24f),
                    new Vector3(0.50f, 0.26f, 1f), Vector3.one * 0.06f, 7.2f, true, col, true, 233);
            }
        }

        public void SpawnMuzzleFlash(Vector2 pos, Vector2 dir, Color col)
        {
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            SpawnSheetFx(KaraKilicAssetBank.VfxSlashRed, pos, ang - 90f, 0.65f, 36f, col * 1.4f, true, 226);
        }

        public void SpawnDashBurst(Vector2 pos, Vector2 dir, Color col)
        {
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            SpawnSheetFx(KaraKilicAssetBank.VfxBurstBlue, pos + new Vector2(0, 0.42f), ang, 0.90f, 30f, col * 1.35f, true, 215);
        }

        public void SpawnSmokePuff(Vector2 pos, Color col)
        {
            SpawnSheetFx(KaraKilicAssetBank.VfxBurstPurple, pos + new Vector2(0, 0.48f), Random.Range(0f, 360f), 1.05f, 26f, col * 1.35f, true, 215);
        }

        private void SpawnFx(Sprite s, Vector2 pos, Vector2 vel, float life, Vector3 s0, Vector3 s1, float drag, bool align, Color c, bool add, int order)
        {
            if (_fx.Count >= 300) return;
            var sr = Rent(add, order);
            Transform tf = sr.transform;
            sr.sprite = s;
            sr.flipX = false; sr.flipY = false;
            float ang = align && vel.sqrMagnitude > 0.01f
                ? Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg
                : Random.Range(0f, 360f);
            tf.position = new Vector3(pos.x, pos.y, 0f);
            tf.rotation = Quaternion.Euler(0, 0, ang);
            tf.localScale = s0;
            sr.color = c;
            _fx.Add(new FxSprite { Sr = sr, Tf = tf, Pos = pos, Vel = vel, Age = 0f, Life = life, StartScale = s0, EndScale = s1, Drag = drag, AngVel = 0f, Angle = ang, AlignVel = align, Color = c });
        }

        private SpriteRenderer Rent(bool additive, int order)
        {
            SpriteRenderer sr;
            if (_pool.Count > 0) { sr = _pool.Pop(); sr.gameObject.SetActive(true); }
            else
            {
                var go = new GameObject("CyberFx");
                go.transform.SetParent(transform, false);
                sr = go.AddComponent<SpriteRenderer>();
            }
            sr.material = additive ? CyberArt.AdditiveMat : CyberArt.DefaultMat;
            sr.sortingOrder = order;
            return sr;
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            float gibDrag = Mathf.Exp(-2.2f * dt);

            for (int i = _gibs.Count - 1; i >= 0; i--)
            {
                var g = _gibs[i];
                g.Age += dt;
                g.Vz -= 29f * dt;
                g.Height += g.Vz * dt;
                g.GroundPos += g.GroundVel * dt;
                g.GroundVel *= gibDrag;
                g.Angle += g.AngVel * dt;

                if (g.Height <= 0f)
                {
                    g.Height = 0f;
                    if (g.BouncesLeft > 0)
                    {
                        g.BouncesLeft--;
                        g.Vz = Mathf.Abs(g.Vz) * 0.42f;
                        g.GroundVel *= 0.52f;
                        g.AngVel *= 0.45f;
                        StampFloorBlood(g.GroundPos, g.GroundVel, 0.42f);
                    }
                    else
                    {
                        g.Tf.position = new Vector3(g.GroundPos.x, g.GroundPos.y, 0f);
                        if (g.IsBloodDrop)
                        {
                            StampFloorBlood(g.GroundPos, g.GroundVel, 0.30f);
                            g.Sr.gameObject.SetActive(false);
                            _pool.Push(g.Sr);
                        }
                        else
                        {
                            StampFloorBlood(g.GroundPos, g.GroundVel, 0.55f);
                            SettleGibOnFloor(g.Sr);
                        }
                        _gibs.RemoveAt(i);
                        continue;
                    }
                }
                else if (g.Age >= g.MaxAirTime)
                {
                    g.Sr.gameObject.SetActive(false);
                    _pool.Push(g.Sr);
                    _gibs.RemoveAt(i);
                    continue;
                }

                g.Tf.position = new Vector3(g.GroundPos.x, g.GroundPos.y + g.Height, 0f);
                if (g.AngVel != 0f) g.Tf.rotation = Quaternion.Euler(0, 0, g.Angle);
                _gibs[i] = g;
            }

            for (int i = _animFx.Count - 1; i >= 0; i--)
            {
                var a = _animFx[i];
                a.Age += dt;
                float animDur = a.Frames.Length / Mathf.Max(1f, a.Fps);
                float totalDur = animDur + a.HoldFade;
                if (a.Age >= totalDur)
                {
                    a.Sr.gameObject.SetActive(false);
                    _pool.Push(a.Sr);
                    _animFx.RemoveAt(i);
                    continue;
                }
                int idx = Mathf.Clamp(Mathf.FloorToInt(a.Age * a.Fps), 0, a.Frames.Length - 1);
                Sprite targetSp = a.Frames[idx];
                if (a.Sr.sprite != targetSp) a.Sr.sprite = targetSp;
                if (a.HoldFade > 0f && a.Age > animDur)
                {
                    float fade = 1f - Mathf.Clamp01((a.Age - animDur) / a.HoldFade);
                    Color c = a.Color;
                    c.a = a.Color.a * fade;
                    a.Sr.color = c;
                }
                _animFx[i] = a;
            }

            for (int i = _fx.Count - 1; i >= 0; i--)
            {
                var f = _fx[i];
                f.Age += dt;
                if (f.Age >= f.Life)
                {
                    f.Sr.gameObject.SetActive(false);
                    _pool.Push(f.Sr);
                    _fx.RemoveAt(i);
                    continue;
                }
                if (f.Drag > 0f) f.Vel *= Mathf.Exp(-f.Drag * dt);
                if (f.Vel.sqrMagnitude > 0.0001f)
                {
                    f.Pos += f.Vel * dt;
                    f.Tf.position = new Vector3(f.Pos.x, f.Pos.y, 0f);
                }
                float t = f.Age / f.Life;
                f.Tf.localScale = Vector3.Lerp(f.StartScale, f.EndScale, 1f - (1f - t) * (1f - t));
                if (f.AlignVel && f.Vel.sqrMagnitude > 0.05f)
                    f.Tf.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(f.Vel.y, f.Vel.x) * Mathf.Rad2Deg);
                else if (Mathf.Abs(f.AngVel) > 0.1f)
                {
                    f.Angle += f.AngVel * dt;
                    f.AngVel *= Mathf.Exp(-3.5f * dt);
                    f.Tf.rotation = Quaternion.Euler(0, 0, f.Angle);
                }
                Color c = f.Color;
                c.a = f.Color.a * (1f - t);
                f.Sr.color = c;
                _fx[i] = f;
            }

            for (int i = _beams.Count - 1; i >= 0; i--)
            {
                var b = _beams[i];
                b.Age += dt;
                if (b.Age >= b.Dur)
                {
                    b.Lr.gameObject.SetActive(false);
                    _beamPool.Push(b.Lr);
                    _beams.RemoveAt(i);
                    continue;
                }
                float fade = 1f - (b.Age / b.Dur);
                b.Lr.startWidth = b.Width * fade;
                b.Lr.endWidth = b.Width * 0.45f * fade;
                b.Lr.startColor = new Color(b.Col.r, b.Col.g, b.Col.b, fade);
                b.Lr.endColor = new Color(b.Col.r, b.Col.g, b.Col.b, fade * 0.7f);
                _beams[i] = b;
            }
        }
    }
}
