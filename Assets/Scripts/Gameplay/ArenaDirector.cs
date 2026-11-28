using System.Collections.Generic;
using UnityEngine;

namespace NocturneBlade
{
    public class ArenaDirector : MonoBehaviour
    {
        public static ArenaDirector Instance { get; private set; }

        // Classic 2.5D Beat-'em-Up Left & Right Paris Boulevard Entrances (expanded 56-unit boulevard!)
        public static readonly Vector2[] StreetEntrances =
        {
            new Vector2(-30.2f,  2.8f), // West Upper Lane
            new Vector2(-30.2f, -2.8f), // West Lower Lane
            new Vector2( 30.2f,  2.8f), // East Upper Lane
            new Vector2( 30.2f, -2.8f)  // East Lower Lane
        };

        private readonly List<YakuzaEnemy> _enemies = new List<YakuzaEnemy>(32);
        public IReadOnlyList<YakuzaEnemy> ActiveEnemies => _enemies;
        public bool IsBossDuelActive => _bossActive;

        private struct PendingSpawn
        {
            public EnemyArchetype Type;
            public Vector2 Pos;
            public int Tier;
            public float Delay;
        }
        private readonly List<PendingSpawn> _pending = new List<PendingSpawn>(12);

        // Dodgeable Boss Special Attack Hazard Zones!
        private struct HazardZone
        {
            public Vector2 Pos;
            public float Radius;
            public float Timer;
            public int Style;
        }
        private readonly List<HazardZone> _hazards = new List<HazardZone>(16);

        private struct FireballProj
        {
            public SpriteRenderer Sr;
            public Transform Tf;
            public Vector2 Pos;
            public Vector2 Vel;
            public int Dmg;
            public int Pierce;
            public int Style; // 0=Orange, 1=Blue, 2=Purple, 3=Enemy Crimson, 4=Ricochet Cyan-Gold
            public float Life;
            public float AnimAge;
            public bool FromPlayer;
            public HashSet<int> HitIds;
        }
        private readonly List<FireballProj> _bullets = new List<FireballProj>(96);
        private readonly Stack<SpriteRenderer> _bulletPool = new Stack<SpriteRenderer>(96);
        private readonly Stack<HashSet<int>> _hitSetPool = new Stack<HashSet<int>>(48);

        // Rare collectible bouncing Gold Coins (Altin Sikke) dropped by NPCs & Bosses!
        private struct GoldDrop
        {
            public SpriteRenderer Sr;
            public Transform Tf;
            public Vector2 Pos;
            public Vector2 Vel;
            public float Height;
            public float Vz;
            public int Value;
            public float Age;
        }
        private readonly List<GoldDrop> _coins = new List<GoldDrop>(48);
        private readonly Stack<SpriteRenderer> _coinPool = new Stack<SpriteRenderer>(48);

        private float _spawnTimer;
        private int _bossCount;
        private bool _bossActive;

        // Progressive Wave / Level Difficulty System (Wave 1 = gentle warmup -> ramps up -> Boss every 5th level!)
        public int CurrentWave { get; private set; } = 1;
        private int _waveTotal;
        private int _waveSpawned;
        private int _waveKilled;
        private float _waveBreakTimer;
        private bool _waveActive;

        public void Initialize()
        {
            Instance = this;
            // Pre-warm fireball pool & HashSet pool for zero-GC shooting!
            for (int i = 0; i < 40; i++)
            {
                var go = new GameObject("FireballProj");
                go.transform.SetParent(transform, false);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sortingOrder = 220;
                go.SetActive(false);
                _bulletPool.Push(sr);
            }
            for (int i = 0; i < 24; i++) _hitSetPool.Push(new HashSet<int>());
        }

        private HashSet<int> RentHitSet()
        {
            if (_hitSetPool.Count > 0) { var hs = _hitSetPool.Pop(); hs.Clear(); return hs; }
            return new HashSet<int>();
        }

        private void ReturnBullet(in FireballProj b)
        {
            if (b.HitIds != null) { b.HitIds.Clear(); _hitSetPool.Push(b.HitIds); }
            if (b.Sr != null) { b.Sr.gameObject.SetActive(false); _bulletPool.Push(b.Sr); }
        }

        public void ResetArena()
        {
            for (int i = _enemies.Count - 1; i >= 0; i--)
                if (_enemies[i] != null) Destroy(_enemies[i].gameObject);
            _enemies.Clear();
            _pending.Clear();
            _hazards.Clear();

            ClearAllBullets();
            ClearAllCoins();
            _spawnTimer = 0.65f;
            _bossCount = 0;
            _bossActive = false;
            CurrentWave = 0;
            _waveTotal = 6;
            _waveSpawned = 0;
            _waveKilled = 0;
            _waveActive = false;
            _waveBreakTimer = 0.35f;
            ArenaBackdropRig.Instance?.SetBossDarkness(0f);
            NocturneEvents.RaiseBossHp(-1f, "");
            NocturneEvents.RaiseWave(1, 0, 6);
        }

        public void ClearAllEnemyBullets()
        {
            for (int i = _bullets.Count - 1; i >= 0; i--)
            {
                if (_bullets[i].FromPlayer) continue;
                CombatVfx.Instance?.SpawnSwordClash(_bullets[i].Pos);
                ReturnBullet(_bullets[i]);
                _bullets.RemoveAt(i);
            }
        }

        private void ClearAllBullets()
        {
            for (int i = _bullets.Count - 1; i >= 0; i--) ReturnBullet(_bullets[i]);
            _bullets.Clear();
        }

        private void ClearAllCoins()
        {
            for (int i = _coins.Count - 1; i >= 0; i--)
            {
                if (_coins[i].Sr != null)
                {
                    _coins[i].Sr.gameObject.SetActive(false);
                    _coinPool.Push(_coins[i].Sr);
                }
            }
            _coins.Clear();
        }

        // Rare Gold Coin Drop on NPC Kill (16% normal, 36% Tank, 100% Boss 7-coin fountain!)
        public void TrySpawnGoldDrop(Vector2 pos, EnemyArchetype type, int tier)
        {
            bool isBoss = type == EnemyArchetype.BossDemirYeniceri || type == EnemyArchetype.BossGolgeAga;
            if (isBoss)
            {
                int coins = 7;
                int valEach = 15 + tier * 5;
                for (int i = 0; i < coins; i++) SpawnSingleCoin(pos, valEach);
                return;
            }

            float dropChance = type == EnemyArchetype.Tank ? 0.36f : 0.16f;
            if (Random.value > dropChance) return;

            int val = type == EnemyArchetype.Tank ? (16 + tier * 3) : Random.Range(6, 13) + tier * 2;
            SpawnSingleCoin(pos, val);
        }

        private void SpawnSingleCoin(Vector2 pos, int value)
        {
            if (_coins.Count >= 44) return;
            SpriteRenderer sr;
            if (_coinPool.Count > 0) { sr = _coinPool.Pop(); sr.gameObject.SetActive(true); }
            else
            {
                var go = new GameObject("GoldCoin");
                go.transform.SetParent(transform, false);
                sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = CyberArt.GoldCoin;
                sr.material = CyberArt.DefaultMat;
                sr.sortingOrder = 190;
            }
            sr.color = Color.white;
            Transform tf = sr.transform;
            tf.localScale = Vector3.one * 0.78f;
            tf.position = new Vector3(pos.x, pos.y + 0.4f, 0f);

            float ang = Random.Range(0f, Mathf.PI * 2f);
            _coins.Add(new GoldDrop
            {
                Sr = sr, Tf = tf, Pos = pos,
                Vel = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * Random.Range(2.4f, 5.2f),
                Height = 0.45f, Vz = Random.Range(4.8f, 7.6f),
                Value = value, Age = 0f
            });
        }

        private void TickCoins(float dt, NocturnePlayer player)
        {
            if (_coins.Count == 0) return;
            Vector2 pPos = player.Position;
            var chip = NocturneConfig.Chips[Mathf.Clamp(NocturneSave.Data.EquippedChip, 0, NocturneConfig.Chips.Length - 1)];
            float magnetR = chip.GoldMult > 1.2f ? 6.2f : 3.4f;
            float magnetSq = magnetR * magnetR;

            for (int i = _coins.Count - 1; i >= 0; i--)
            {
                var c = _coins[i];
                c.Age += dt;
                if (c.Age >= 18f)
                {
                    c.Sr.gameObject.SetActive(false);
                    _coinPool.Push(c.Sr);
                    _coins.RemoveAt(i);
                    continue;
                }

                // 2.5D gravity bounce
                if (c.Height > 0f || c.Vz > 0f)
                {
                    c.Vz -= 22f * dt;
                    c.Height += c.Vz * dt;
                    if (c.Height <= 0f)
                    {
                        c.Height = 0f;
                        c.Vz = Mathf.Abs(c.Vz) > 1.8f ? Mathf.Abs(c.Vz) * 0.42f : 0f;
                        c.Vel *= 0.55f;
                    }
                }
                c.Pos += c.Vel * dt;
                c.Vel *= Mathf.Exp(-3.2f * dt);

                // Smooth magnetic pull when hero walks close!
                Vector2 toP = pPos - c.Pos;
                float dSq = toP.sqrMagnitude;
                if (dSq < magnetSq && c.Age > 0.22f)
                {
                    float d = Mathf.Sqrt(dSq);
                    if (d < 0.75f)
                    {
                        int finalGold = Mathf.Max(1, Mathf.RoundToInt(c.Value * chip.GoldMult));
                        NocturneBladeManager.Instance?.AddRunGold(finalGold);
                        NocturneAudio.Instance?.PlayGoldPickup();
                        CombatVfx.Instance?.SpawnAmberGlint(c.Pos + Vector2.up * 0.3f);
                        NocturneEvents.RaiseCallout(pPos + Vector2.up * 0.9f, $"+{finalGold} {Loc.Get("gold_unit")}", NocturneConfig.NeonGold);
                        c.Sr.gameObject.SetActive(false);
                        _coinPool.Push(c.Sr);
                        _coins.RemoveAt(i);
                        continue;
                    }
                    c.Pos += (toP / d) * (13.5f * dt);
                }

                c.Pos.x = Mathf.Clamp(c.Pos.x, -NocturneConfig.ArenaHalfW + 0.6f, NocturneConfig.ArenaHalfW - 0.6f);
                c.Pos.y = Mathf.Clamp(c.Pos.y, -NocturneConfig.ArenaHalfH + 0.6f, NocturneConfig.ArenaHalfH - 0.6f);
                c.Tf.position = new Vector3(c.Pos.x, c.Pos.y + c.Height + Mathf.Sin(c.Age * 5.5f) * 0.08f, 0f);
                // Crisp spinning coin width illusion!
                float spinX = 0.25f + 0.75f * Mathf.Abs(Mathf.Cos(c.Age * 6.5f));
                c.Tf.localScale = new Vector3(0.78f * spinX, 0.78f, 1f);
                _coins[i] = c;
            }
        }

        public int KillsUntilNextBoss(int currentKills)
        {
            int stage = CurrentWave > 0 ? ((CurrentWave - 1) % 5) + 1 : 1;
            return stage == 5 ? 0 : (5 - stage);
        }

        public void SpawnBossHazard(Vector2 pos, float radius, float delay, int style)
        {
            pos.x = Mathf.Clamp(pos.x, -NocturneConfig.ArenaHalfW + 1.2f, NocturneConfig.ArenaHalfW - 1.2f);
            pos.y = Mathf.Clamp(pos.y, -NocturneConfig.ArenaHalfH + 1.2f, NocturneConfig.ArenaHalfH - 1.2f);
            Color col = style == 1 ? NocturneConfig.NeonCyan : (style == 2 ? NocturneConfig.CyberPurple : NocturneConfig.NeonPink);
            CombatVfx.Instance?.SpawnDangerZone(pos, radius, delay, col);
            _hazards.Add(new HazardZone { Pos = pos, Radius = radius, Timer = delay, Style = style });
        }

        public void SpawnPlayerFireball(Vector2 pos, Vector2 vel, int dmg, int pierce, int style)
        {
            var sr = RentFireball(style);
            Transform tf = sr.transform;
            tf.localScale = Vector3.one * (style == 1 ? 1.05f : 1.25f);
            tf.position = new Vector3(pos.x, pos.y, 0f);
            tf.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg);

            _bullets.Add(new FireballProj
            {
                Sr = sr, Tf = tf, Pos = pos, Vel = vel, Dmg = dmg, Pierce = pierce, Style = style,
                Life = 1.75f, AnimAge = 0f, FromPlayer = true, HitIds = RentHitSet()
            });
        }

        public void SpawnRicochetFireball(Vector2 pos, Vector2 vel)
        {
            var sr = RentFireball(4);
            Transform tf = sr.transform;
            tf.localScale = Vector3.one * 1.35f;
            tf.position = new Vector3(pos.x, pos.y, 0f);
            tf.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg);

            _bullets.Add(new FireballProj
            {
                Sr = sr, Tf = tf, Pos = pos, Vel = vel, Dmg = 3, Pierce = 2, Style = 4,
                Life = 1.9f, AnimAge = 0f, FromPlayer = true, HitIds = RentHitSet()
            });
        }

        public void SpawnEnemyFireball(Vector2 pos, Vector2 vel)
        {
            var sr = RentFireball(3);
            Transform tf = sr.transform;
            tf.localScale = Vector3.one * 1.15f;
            tf.position = new Vector3(pos.x, pos.y, 0f);
            tf.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg);

            _bullets.Add(new FireballProj
            {
                Sr = sr, Tf = tf, Pos = pos, Vel = vel, Dmg = 1, Pierce = 1, Style = 3,
                Life = 3.8f, AnimAge = 0f, FromPlayer = false, HitIds = null
            });
        }

        public int TrySliceBulletsInArc(Vector2 origin, Vector2 aimDir, float reach, float halfAngleDeg)
        {
            int sliced = 0;
            float aimAng = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
            for (int i = _bullets.Count - 1; i >= 0; i--)
            {
                var b = _bullets[i];
                if (b.FromPlayer) continue;
                Vector2 toB = b.Pos - origin;
                float d = toB.magnitude;
                if (d > reach) continue;
                float delta = d < 0.95f ? 0f : Mathf.Abs(Mathf.DeltaAngle(aimAng, Mathf.Atan2(toB.y, toB.x) * Mathf.Rad2Deg));
                if (delta <= halfAngleDeg)
                {
                    CombatVfx.Instance?.SpawnSwordClash(b.Pos);
                    float backAng = Mathf.Atan2(-b.Vel.y, -b.Vel.x) * Mathf.Rad2Deg + Random.Range(-95f, 95f);
                    float rad = backAng * Mathf.Deg2Rad;
                    Vector2 rDir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

                    ReturnBullet(b);
                    _bullets.RemoveAt(i);

                    SpawnRicochetFireball(b.Pos, rDir * 24f);
                    sliced++;
                }
            }
            return sliced;
        }

        private SpriteRenderer RentFireball(int style)
        {
            SpriteRenderer sr;
            if (_bulletPool.Count > 0) { sr = _bulletPool.Pop(); sr.gameObject.SetActive(true); }
            else
            {
                var go = new GameObject("FireballProj");
                go.transform.SetParent(transform, false);
                sr = go.AddComponent<SpriteRenderer>();
                sr.sortingOrder = 220;
            }

            bool hasSheet = KaraKilicAssetBank.FireBall != null && KaraKilicAssetBank.FireBall.Length > 0;
            sr.sprite = hasSheet ? KaraKilicAssetBank.FireBall[0] : CyberArt.BulletStreak;
            sr.material = CyberArt.AdditiveMat;

            sr.color = style switch
            {
                1 => NocturneConfig.NeonCyan * 1.45f,
                2 => NocturneConfig.CyberPurple * 1.55f,
                3 => new Color(1.35f, 0.32f, 0.25f, 1f),
                4 => Color.Lerp(NocturneConfig.NeonCyan, NocturneConfig.NeonGold, 0.45f) * 1.65f,
                _ => new Color(1.35f, 0.85f, 0.35f, 1f)
            };
            return sr;
        }

        // Separation force keeps enemies spread naturally across the street (sqrMagnitude fast path!)
        public Vector2 GetSeparationForce(YakuzaEnemy self)
        {
            Vector2 push = Vector2.zero;
            Vector2 selfPos = self.Position;
            float selfR = self.Radius;
            for (int i = 0; i < _enemies.Count; i++)
            {
                var other = _enemies[i];
                if (other == null || other == self || !other.IsAlive) continue;
                Vector2 diff = selfPos - other.Position;
                float minSep = selfR + other.Radius + 1.35f;
                float dSq = diff.sqrMagnitude;
                if (dSq > 0.0001f && dSq < minSep * minSep)
                {
                    float d = Mathf.Sqrt(dSq);
                    push += (diff / d) * ((minSep - d) / minSep) * 5.2f;
                }
            }
            return push;
        }

        public void OnEnemyDied(YakuzaEnemy e)
        {
            Vector2 deathPos = e != null ? e.ChestCenter : Vector2.zero;
            _enemies.Remove(e);
            _waveKilled++;
            if (e.IsBoss)
            {
                _bossActive = false;
                _bossCount++;
                NocturneSave.Data.BossesDefeated++;
                NocturneSave.Save();
                ArenaBackdropRig.Instance?.SetBossDarkness(0f);
                ArenaBackdropRig.Instance?.CheerSpectators(2.0f);
            }
            else if (NocturneBladeManager.Instance != null && NocturneBladeManager.Instance.Combo >= 3)
            {
                ArenaBackdropRig.Instance?.CheerSpectators(0.75f);
            }

            NocturneEvents.RaiseWave(Mathf.Max(1, CurrentWave), Mathf.Min(_waveKilled, _waveTotal), Mathf.Max(1, _waveTotal));
            NocturneBladeManager.Instance?.RegisterKill(e.IsBoss);
            NocturnePlayer.Instance?.OnEnemyKilledReward(deathPos);

            // Wave cleared! Short breather then advance to next Level!
            if (_waveActive && _waveKilled >= _waveTotal && _enemies.Count == 0)
            {
                _waveActive = false;
                _waveBreakTimer = e.IsBoss ? 2.2f : 1.55f;
                if (!e.IsBoss && NocturnePlayer.Instance != null)
                    NocturneEvents.RaiseCallout(NocturnePlayer.Instance.ChestCenter + Vector2.up * 0.9f, Loc.Format("wave_clear", CurrentWave), NocturneConfig.HudBright);
            }
        }

        // Clear all minor NPCs when a Boss arrives so it's a pure cinematic 1v1 Boss Duel!
        private void DismissMinionsForBossDuel()
        {
            _pending.Clear();
            ClearAllEnemyBullets();
            for (int i = _enemies.Count - 1; i >= 0; i--)
            {
                var e = _enemies[i];
                if (e != null && !e.IsBoss)
                {
                    CombatVfx.Instance?.SpawnSmokePuff(e.Position, NocturneConfig.CyberPurple);
                    Destroy(e.gameObject);
                    _enemies.RemoveAt(i);
                }
            }
        }

        private void Update()
        {
            if (NocturneBladeManager.Instance == null || NocturneBladeManager.Instance.State != GameState.Playing) return;
            if (NocturneHud.Instance != null && NocturneHud.Instance.IsDialogueOpen) return;
            var player = NocturnePlayer.Instance;
            if (player == null || player.IsDead) return;

            float dt = Time.deltaTime;

            // Tick dodgeable Boss hazard zones
            for (int i = _hazards.Count - 1; i >= 0; i--)
            {
                var h = _hazards[i];
                h.Timer -= dt;
                if (h.Timer <= 0f)
                {
                    CombatVfx.Instance?.SpawnFireballExplosion(h.Pos, h.Style, h.Radius * 0.65f);
                    NocturneAudio.Instance?.PlayFireballExplode();
                    NocturneCamera.Instance?.AddShake(0.38f);
                    if (!player.IsDashing && Vector2.Distance(player.Position, h.Pos) <= h.Radius * 0.88f)
                        player.TakeDamage((player.Position - h.Pos).normalized);
                    _hazards.RemoveAt(i);
                }
                else _hazards[i] = h;
            }

            // Wave / Level Progression Controller (Starts gentle on Level 1, ramps cleanly level-by-level!)
            if (!_waveActive)
            {
                _waveBreakTimer -= dt;
                if (_waveBreakTimer <= 0f)
                    StartNextWave(player);
            }
            else if (!_bossActive)
            {
                for (int i = _pending.Count - 1; i >= 0; i--)
                {
                    var p = _pending[i];
                    p.Delay -= dt;
                    if (p.Delay <= 0f)
                    {
                        SpawnEnemyAt(p.Type, p.Pos, p.Tier);
                        _pending.RemoveAt(i);
                    }
                    else _pending[i] = p;
                }

                int cycle = (CurrentWave - 1) / 5;
                int stage = ((CurrentWave - 1) % 5) + 1;
                // Gentle start (max 3 on Level 1) ramping smoothly per level!
                int maxConcurrent = Mathf.Min(12, 2 + stage + cycle * 2);
                float spawnInterval = Mathf.Max(0.55f, 1.65f - stage * 0.16f - cycle * 0.14f);

                _spawnTimer -= dt;
                if (_spawnTimer <= 0f && _waveSpawned < _waveTotal && (_enemies.Count + _pending.Count) < maxConcurrent)
                {
                    _spawnTimer = spawnInterval;
                    _waveSpawned++;
                    int tier = Mathf.Max(0, cycle + (stage >= 4 ? 1 : 0));
                    QueueGateSpawn(PickWaveArchetype(stage, cycle), tier, player.Position);
                }
            }

            Vector2 pPos = player.Position;
            for (int i = _enemies.Count - 1; i >= 0; i--)
            {
                if (i < _enemies.Count && _enemies[i] != null && _enemies[i].IsAlive)
                    _enemies[i].Tick(dt, pPos);
            }

            TickFireballs(dt, player);
            TickCoins(dt, player);
        }

        private void StartNextWave(NocturnePlayer player)
        {
            CurrentWave++;
            int cycle = (CurrentWave - 1) / 5;
            int stage = ((CurrentWave - 1) % 5) + 1; // 1..4 = escalating waves, 5 = 1v1 BOSS DUEL!

            _waveSpawned = 0;
            _waveKilled = 0;
            _waveActive = true;
            _spawnTimer = 0.40f;

            if (stage == 5)
            {
                _waveTotal = 1;
                _bossActive = true;
                DismissMinionsForBossDuel();
                ArenaBackdropRig.Instance?.SetBossDarkness(1f);

                EnemyArchetype bossType = (_bossCount % 2 == 0)
                    ? EnemyArchetype.BossDemirYeniceri
                    : EnemyArchetype.BossGolgeAga;
                Vector2 bossPos = new Vector2(player.Position.x > 0 ? -9.5f : 9.5f, 0f);
                SpawnEnemyAt(bossType, bossPos, _bossCount);
                DarksynthMusic.Instance?.SetMode(2);
                NocturneEvents.RaiseWave(CurrentWave, 0, 1);
                NocturneEvents.RaiseBanner(Loc.Format("wave_title", CurrentWave), Loc.Get("wave_sub_boss"), NocturneConfig.NeonPink);
                NocturneHud.Instance?.ShowBossBanter(bossType, _bossCount);
                return;
            }

            // Escalating enemy counts: Level 1 = 6, Level 2 = 9, Level 3 = 12, Level 4 = 15 (+4 per cycle)
            _waveTotal = (3 + stage * 3) + cycle * 4;
            NocturneEvents.RaiseWave(CurrentWave, 0, _waveTotal);

            string subKey = cycle > 0 ? "wave_sub_hi" : $"wave_sub_{stage}";
            NocturneEvents.RaiseBanner(Loc.Format("wave_title", CurrentWave), Loc.Get(subKey), NocturneConfig.HudBright);
        }

        // Level-gated enemy roster: Level 1 is pure melee warmup, Shooters enter Level 2, Tanks Level 3, Ninjas Level 4!
        private EnemyArchetype PickWaveArchetype(int stage, int cycle)
        {
            int shooters = 0, tanks = 0;
            for (int i = 0; i < _enemies.Count; i++)
            {
                if (_enemies[i].Archetype == EnemyArchetype.Shooter) shooters++;
                if (_enemies[i].Archetype == EnemyArchetype.Tank) tanks++;
            }

            float r = Random.value;
            if (stage == 1 && cycle == 0) return EnemyArchetype.Thug;
            if (stage == 2 && cycle == 0) return (shooters < 1 && r > 0.58f) ? EnemyArchetype.Shooter : EnemyArchetype.Thug;
            if (stage == 3 && cycle == 0)
            {
                if (tanks < 1 && r < 0.24f) return EnemyArchetype.Tank;
                if (shooters < 2 && r < 0.55f) return EnemyArchetype.Shooter;
                return EnemyArchetype.Thug;
            }
            // Stage 4+ or Cycle 2+: full tactical mix scaling smoothly
            int maxShooters = 2 + cycle;
            int maxTanks = 1 + cycle;
            if (shooters < maxShooters && r < 0.28f) return EnemyArchetype.Shooter;
            if (tanks < maxTanks && r < 0.48f) return EnemyArchetype.Tank;
            if (r < 0.72f) return EnemyArchetype.Ninja;
            return EnemyArchetype.Thug;
        }

        private void QueueGateSpawn(EnemyArchetype type, int tier, Vector2 playerPos)
        {
            // Spawn naturally down one of the 4 open side-streets so enemies jog/charge straight onto the plaza!
            Vector2 street = PickBestStreet(playerPos);
            bool horiz = Mathf.Abs(street.x) > Mathf.Abs(street.y);
            Vector2 offset = horiz
                ? new Vector2(0f, Random.Range(-1.9f, 1.9f))
                : new Vector2(Random.Range(-2.4f, 2.4f), 0f);
            SpawnEnemyAt(type, street + offset, tier);
        }

        private static Vector2 PickBestStreet(Vector2 playerPos)
        {
            for (int tries = 0; tries < 6; tries++)
            {
                Vector2 g = StreetEntrances[Random.Range(0, StreetEntrances.Length)];
                if (Vector2.Distance(g, playerPos) > 10.0f) return g;
            }
            return StreetEntrances[Random.Range(0, StreetEntrances.Length)];
        }

        private void SpawnEnemyAt(EnemyArchetype type, Vector2 pos, int tier)
        {
            var go = new GameObject($"Enemy_{type}");
            go.transform.SetParent(transform, false);
            var e = go.AddComponent<YakuzaEnemy>();
            e.Initialize(type, pos, tier);
            _enemies.Add(e);
        }

        private void TickFireballs(float dt, NocturnePlayer player)
        {
            Vector2 playerChest = player.ChestCenter;
            Sprite[] fbFrames = KaraKilicAssetBank.FireBall;

            for (int i = _bullets.Count - 1; i >= 0; i--)
            {
                var b = _bullets[i];
                Vector2 prevPos = b.Pos;
                b.Life -= dt;
                b.AnimAge += dt;
                b.Pos += b.Vel * dt;
                b.Tf.position = new Vector3(b.Pos.x, b.Pos.y, 0f);

                // Animate FireBall-Sheet flying frames (0..4)!
                if (fbFrames != null && fbFrames.Length >= 5)
                {
                    int fIdx = Mathf.FloorToInt(b.AnimAge * 18f) % 5;
                    Sprite sp = fbFrames[fIdx];
                    if (b.Sr.sprite != sp) b.Sr.sprite = sp;
                }

                bool kill = b.Life <= 0f
                    || Mathf.Abs(b.Pos.x) > NocturneConfig.ArenaHalfW + 1.5f
                    || Mathf.Abs(b.Pos.y) > NocturneConfig.ArenaHalfH + 1.5f;

                // Fireballs explode cleanly against Simitci/Otomat/Cay Kiosk street cover!
                if (!kill && NocturneConfig.HitsObstacle(b.Pos, 0.05f))
                {
                    CombatVfx.Instance?.SpawnFireballExplosion(b.Pos, b.Style == 3 ? 0 : b.Style, 0.72f);
                    kill = true;
                }

                if (!kill)
                {
                    if (b.FromPlayer)
                    {
                        for (int eIdx = _enemies.Count - 1; eIdx >= 0; eIdx--)
                        {
                            var e = _enemies[eIdx];
                            if (!e.IsAlive || b.HitIds.Contains(e.GetInstanceID())) continue;
                            float d = DistToSegment(e.ChestCenter, prevPos, b.Pos);
                            if (d <= e.Radius + 0.50f)
                            {
                                b.HitIds.Add(e.GetInstanceID());
                                e.TakeHit(b.Dmg, b.Vel.normalized, true, false);
                                CombatVfx.Instance?.SpawnFireballExplosion(e.ChestCenter, b.Style == 4 ? 1 : b.Style, 1.05f);
                                NocturneAudio.Instance?.PlayFireballExplode();
                                NocturneCamera.Instance?.HitStop(0.045f);
                                NocturneCamera.Instance?.ZoomPunch(0.24f);
                                NocturneCamera.Instance?.AddShake(0.32f);
                                b.Pierce--;
                                if (b.Pierce <= 0) { kill = true; break; }
                            }
                        }
                    }
                    else
                    {
                        float dChest = DistToSegment(playerChest, prevPos, b.Pos);
                        if (player.IsBlocking && dChest < 1.38f)
                        {
                            Vector2 hitPt = b.Pos;
                            Vector2 inVel = b.Vel;
                            ReturnBullet(b);
                            _bullets.RemoveAt(i);
                            player.TryDeflectBulletRandom(hitPt, inVel);
                            continue;
                        }
                        if (!player.IsDashing && dChest < 0.52f)
                        {
                            CombatVfx.Instance?.SpawnFireballExplosion(b.Pos, 0, 0.95f);
                            NocturneAudio.Instance?.PlayFireballExplode();
                            player.TakeDamage(b.Vel.normalized);
                            kill = true;
                        }
                    }
                }

                if (kill)
                {
                    ReturnBullet(b);
                    _bullets.RemoveAt(i);
                }
                else _bullets[i] = b;
            }
        }

        private static float DistToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float lSq = ab.sqrMagnitude;
            if (lSq < 0.00001f) return Vector2.Distance(p, a);
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lSq);
            return Vector2.Distance(p, a + ab * t);
        }
    }
}
