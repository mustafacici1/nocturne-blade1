using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace NocturneBlade
{
    // Distinct non-clumping AI per archetype + multi-direction fireball casters with ground telegraph traces
    // + Sekiro-style 1v1 Boss Duels: Boss leaps acrobatically around the neon Paris arena, then collapses EXHAUSTED!
    //   ONLY attack while Boss is exhausted — greedy strikes against a Guarded Boss trigger an unavoidable Counter-Parry Execution!
    public class YakuzaEnemy : MonoBehaviour
    {
        public EnemyArchetype Archetype { get; private set; }
        public bool IsAlive { get; private set; }
        public bool IsBoss => Archetype == EnemyArchetype.BossDemirYeniceri || Archetype == EnemyArchetype.BossGolgeAga;
        public bool IsBossExhausted => IsBoss && _bossExhaustedTimer > 0f;
        public Vector2 Position => transform.position;
        public Vector2 ChestCenter => Position + new Vector2(0f, IsBoss ? 0.78f : 0.56f);
        public float Radius { get; private set; }
        public int Hp { get; private set; }
        public int MaxHp { get; private set; }

        private ArticulatedCharacter _rig;
        private LineRenderer[] _aimLines;

        private Vector2 _vel;
        private float _moveSpeed;
        private float _stateTimer;
        private float _staggerTimer;
        private float _attackCd;
        private int _phase;
        private Vector2 _lockedDir;
        private Vector2[] _lockedVolleyDirs;
        private int _bossTier;
        private string _bossTitle;
        private int _bossActionCount;

        // Sekiro-style Boss Leap -> Exhaustion -> Counter-Parry Execution state!
        private float _bossExhaustedTimer;
        private bool _isLeaping;
        private Vector2 _leapStart;
        private Vector2 _leapTarget;
        private float _leapAge;
        private float _leapDur;
        private int _bossLeapsDone;
        private bool _executingPlayer;

        // Per-enemy tactical personality (prevents clumping!)
        private float _flankSign;
        private float _orbitDist;
        private float _flankPhaseTimer;
        private bool _enteredPlaza;

        public void Initialize(EnemyArchetype type, Vector2 spawnPos, int difficultyTier)
        {
            KaraKilicAssetBank.EnsureLoaded();
            Archetype = type;
            IsAlive = true;
            _phase = 0;
            _staggerTimer = 0f;
            _bossTier = Mathf.Max(0, difficultyTier);
            _bossActionCount = 0;
            _bossExhaustedTimer = 0f;
            _isLeaping = false;
            _bossLeapsDone = 0;
            _executingPlayer = false;
            _attackCd = Random.Range(0.65f, 1.35f);
            _flankSign = Random.value < 0.5f ? -1f : 1f;
            _orbitDist = Random.Range(3.2f, 5.4f);
            _flankPhaseTimer = Random.Range(0.8f, 2.4f);
            _enteredPlaza = Mathf.Abs(spawnPos.x) < NocturneConfig.ArenaHalfW - 0.8f && Mathf.Abs(spawnPos.y) < NocturneConfig.ArenaHalfH - 0.8f;
            transform.position = new Vector3(spawnPos.x, spawnPos.y, 0f);

            _rig = gameObject.AddComponent<ArticulatedCharacter>();
            float targetScale = 0.98f;

            switch (type)
            {
                case EnemyArchetype.Thug:
                    MaxHp = 1;
                    _moveSpeed = 4.95f + Mathf.Min(2.2f, difficultyTier * 0.22f);
                    Radius = 0.46f;
                    targetScale = 1.00f;
                    // Natural crisp evening-lit pixel warrior (NO HDR bloom, NO cheesy aura!)
                    _rig.BuildSpriteRig(KaraKilicAssetBank.Npc1, new Color(0.92f, 0.86f, 0.80f, 1f), targetScale, Color.clear, 40);
                    break;

                case EnemyArchetype.Shooter:
                    // Agile Multi-Direction Fireball Cultist (clean dark ember tint!)
                    MaxHp = 1;
                    _moveSpeed = 3.95f + Mathf.Min(1.3f, difficultyTier * 0.14f);
                    Radius = 0.46f;
                    targetScale = 1.02f;
                    _rig.BuildSpriteRig(KaraKilicAssetBank.Npc2, new Color(0.90f, 0.78f, 0.68f, 1f), targetScale, Color.clear, 40);
                    BuildFireAimLines(3);
                    break;

                case EnemyArchetype.Tank:
                    // Heavy Dark-Iron Armored Janissary with crisp overhead HP bar!
                    MaxHp = 3 + (difficultyTier >= 2 ? 1 : 0) + (difficultyTier >= 5 ? 1 : 0);
                    _moveSpeed = 3.25f + Mathf.Min(1.1f, difficultyTier * 0.12f);
                    Radius = 0.58f;
                    targetScale = 1.20f;
                    _rig.BuildSpriteRig(KaraKilicAssetBank.Npc3, new Color(0.84f, 0.84f, 0.86f, 1f), targetScale, Color.clear, 42);
                    break;

                case EnemyArchetype.Ninja:
                    // Shadow Ambush Assassin (crisp dark smoky steel tint!)
                    MaxHp = 1;
                    _moveSpeed = 6.20f + Mathf.Min(1.9f, difficultyTier * 0.20f);
                    Radius = 0.44f;
                    targetScale = 0.98f;
                    _rig.BuildSpriteRig(KaraKilicAssetBank.Npc2, new Color(0.68f, 0.70f, 0.78f, 1f), targetScale, Color.clear, 42);
                    break;

                case EnemyArchetype.BossDemirYeniceri:
                {
                    int cycle = _bossTier / 2;
                    string rank = cycle > 0 ? $" {ToRoman(cycle + 1)}" : "";
                    _bossTitle = $"{Loc.Get("boss1_name")}{rank}";
                    MaxHp = 28 + _bossTier * 12;
                    _moveSpeed = 5.8f + Mathf.Min(2.6f, _bossTier * 0.34f);
                    Radius = 0.72f;
                    targetScale = 1.50f;
                    _rig.BuildSpriteRig(KaraKilicAssetBank.Npc1, new Color(0.95f, 0.80f, 0.66f, 1f), targetScale, NocturneConfig.CyberPurple, 50);
                    NocturneEvents.RaiseBossHp(1f, $"{_bossTitle} — {Loc.Get("boss_guard")}");
                    NocturneAudio.Instance?.PlayBossIntro();
                    break;
                }

                case EnemyArchetype.BossGolgeAga:
                {
                    int cycle = _bossTier / 2;
                    string rank = cycle > 0 ? $" {ToRoman(cycle + 1)}" : "";
                    _bossTitle = $"{Loc.Get("boss2_name")}{rank}";
                    MaxHp = 25 + _bossTier * 12;
                    _moveSpeed = 6.7f + Mathf.Min(2.8f, _bossTier * 0.34f);
                    Radius = 0.66f;
                    targetScale = 1.44f;
                    _rig.BuildSpriteRig(KaraKilicAssetBank.Npc3, new Color(0.76f, 0.80f, 0.88f, 1f), targetScale, NocturneConfig.AcidGreen, 50);
                    NocturneEvents.RaiseBossHp(1f, $"{_bossTitle} — {Loc.Get("boss_guard")}");
                    NocturneAudio.Instance?.PlayBossIntro();
                    break;
                }
            }

            Hp = MaxHp;
            _rig.RootRig.localScale = Vector3.zero;
            _rig.RootRig.DOScale(Vector3.one * targetScale, 0.24f).SetEase(Ease.OutBack);
        }

        private static string ToRoman(int n)
        {
            return n switch { 2 => "II", 3 => "III", 4 => "IV", 5 => "V", 6 => "VI", _ => $"MK.{n}" };
        }

        // Multiple glowing ground/air trajectory warning traces for multi-direction Fireball casters!
        private void BuildFireAimLines(int count)
        {
            _aimLines = new LineRenderer[count];
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject($"FireTrace_{i}");
                go.transform.SetParent(transform, false);
                var lr = go.AddComponent<LineRenderer>();
                lr.useWorldSpace = true;
                lr.positionCount = 2;
                lr.startWidth = 0.14f;
                lr.endWidth = 0.04f;
                lr.material = CyberArt.AdditiveMat;
                lr.startColor = new Color(1.0f, 0.32f, 0.10f, 0.78f);
                lr.endColor = new Color(1.0f, 0.14f, 0.18f, 0.14f);
                lr.sortingOrder = 15;
                lr.enabled = false;
                _aimLines[i] = lr;
            }
        }

        private void HideAimLines()
        {
            if (_aimLines == null) return;
            for (int i = 0; i < _aimLines.Length; i++)
                if (_aimLines[i] != null) _aimLines[i].enabled = false;
        }

        public void Stagger(float dur, Vector2 knockback = default)
        {
            _staggerTimer = Mathf.Max(_staggerTimer, dur);
            _phase = 0;
            _attackCd = Mathf.Max(_attackCd, 0.65f);
            if (knockback.sqrMagnitude > 0.01f) _vel = knockback;
            _rig?.SetTelegraph(false);
            HideAimLines();
            _rig?.FlashWhite(0.18f);
        }

        public void Tick(float dt, Vector2 playerPos)
        {
            if (!IsAlive) return;
            if (_executingPlayer) return;
            if (_attackCd > 0f) _attackCd -= dt;

            Vector2 toPlayer = playerPos - Position;
            float dist = toPlayer.magnitude;
            Vector2 dir = dist > 0.01f ? toPlayer / dist : Vector2.right;

            // Boss acrobatic parabolic leap across the neon Paris arena!
            if (IsBoss && _isLeaping)
            {
                _leapAge += dt;
                float p = Mathf.Clamp01(_leapAge / _leapDur);
                Vector2 cur = Vector2.Lerp(_leapStart, _leapTarget, p);
                transform.position = new Vector3(cur.x, cur.y, 0f);
                _rig?.SetJumpHeight(Mathf.Sin(p * Mathf.PI) * 5.2f);
                _rig?.UpdateAnimation(Vector2.zero, dir, dt);

                if (p >= 1f)
                {
                    _isLeaping = false;
                    _rig?.SetJumpHeight(0f);
                    OnBossLeapLanded(playerPos);
                }
                return;
            }

            // Boss EXHAUSTED vulnerable window — player's chance to rush in and deal heavy damage!
            if (IsBoss && _bossExhaustedTimer > 0f)
            {
                _bossExhaustedTimer -= dt;
                _vel = Vector2.zero;
                _rig?.SetTelegraph(false);
                _rig?.SetExhausted(true);
                _rig?.UpdateAnimation(Vector2.zero, dir, dt);
                if (_bossExhaustedTimer <= 0f)
                {
                    _bossExhaustedTimer = 0f;
                    _bossLeapsDone = 0;
                    _attackCd = 0.50f;
                    _rig?.SetExhausted(false);
                    NocturneEvents.RaiseBossHp(Mathf.Clamp01((float)Hp / MaxHp), $"{_bossTitle} — {Loc.Get("boss_guard")}");
                    NocturneEvents.RaiseCallout(ChestCenter + Vector2.up * 0.95f, Loc.Get("boss_guard"), NocturneConfig.NeonPink);
                }
                return;
            }

            if (_staggerTimer > 0f)
            {
                _staggerTimer -= dt;
                _rig?.SetStaggered(_staggerTimer > 0f);
                _vel *= Mathf.Exp(-9.5f * dt);
                ApplyMove(dt, dir, false);
                return;
            }
            _rig?.SetStaggered(false);

            switch (Archetype)
            {
                case EnemyArchetype.Thug:
                    TickFlankerThug(dt, dir, dist);
                    break;
                case EnemyArchetype.Tank:
                    TickArmoredTank(dt, dir, dist);
                    break;
                case EnemyArchetype.Shooter:
                    TickMultiFireCaster(dt, playerPos, dir, dist);
                    break;
                case EnemyArchetype.Ninja:
                    TickProwlerNinja(dt, playerPos, dir, dist);
                    break;
                case EnemyArchetype.BossDemirYeniceri:
                    TickDemirYeniceriBoss(dt, playerPos, dir, dist);
                    break;
                case EnemyArchetype.BossGolgeAga:
                    TickGolgeAgaBoss(dt, playerPos, dir, dist);
                    break;
            }

            bool applySep = (_phase == 0 && !IsBoss);
            ApplyMove(dt, _phase == 1 ? _lockedDir : dir, applySep);
        }

        // AI 1: THUG — Circles flanks & takes turns striking instead of clumping straight at player!
        private void TickFlankerThug(float dt, Vector2 dir, float dist)
        {
            if (_phase == 0)
            {
                _flankPhaseTimer -= dt;
                Vector2 tangent = new Vector2(-dir.y, dir.x) * _flankSign;
                if (_flankPhaseTimer > 0f && dist < _orbitDist + 2.5f)
                {
                    // Circle around player's flank smoothly
                    float radial = dist > _orbitDist ? 0.55f : (dist < _orbitDist - 0.8f ? -0.45f : 0f);
                    _vel = (tangent * 0.85f + dir * radial).normalized * _moveSpeed;
                }
                else
                {
                    // Strike window: aggressive duel lunge!
                    _vel = dir * (_moveSpeed * 1.18f);
                    if (dist < 2.45f && _attackCd <= 0f)
                    {
                        _phase = 1;
                        _stateTimer = 0.30f;
                        _lockedDir = dir;
                        _vel = Vector2.zero;
                        _rig.SetTelegraph(true);
                    }
                }
            }
            else if (_phase == 1)
            {
                _vel = Vector2.zero;
                _stateTimer -= dt;
                if (_stateTimer <= 0f)
                {
                    _phase = 2;
                    _stateTimer = 0.19f;
                    _vel = _lockedDir * 15.8f;
                    _rig.SetTelegraph(false);
                    _rig.TriggerLungeAnim();
                    CombatVfx.Instance?.SpawnKatanaSlash(ChestCenter + _lockedDir * 0.45f, Mathf.Atan2(_lockedDir.y, _lockedDir.x) * Mathf.Rad2Deg, false, 0.90f, NocturneConfig.NeonPink);
                }
            }
            else
            {
                _stateTimer -= dt;
                var player = NocturnePlayer.Instance;
                if (player != null && Vector2.Distance(ChestCenter, player.ChestCenter) < Radius + 0.66f)
                {
                    player.TakeDamage(_lockedDir, this);
                    _phase = 0; _attackCd = 0.78f; _flankPhaseTimer = Random.Range(0.55f, 1.35f);
                    return;
                }
                if (_stateTimer <= 0f) { _phase = 0; _attackCd = 0.72f; _flankPhaseTimer = Random.Range(0.50f, 1.25f); }
            }
        }

        // AI 2: TANK — Relentless armored powerhouse!
        private void TickArmoredTank(float dt, Vector2 dir, float dist)
        {
            if (_phase == 0)
            {
                _vel = dir * _moveSpeed;
                if (dist < 2.25f && _attackCd <= 0f)
                {
                    _phase = 1;
                    _stateTimer = 0.38f;
                    _lockedDir = dir;
                    _vel = Vector2.zero;
                    _rig.SetTelegraph(true);
                }
            }
            else if (_phase == 1)
            {
                _vel = Vector2.zero;
                _stateTimer -= dt;
                if (_stateTimer <= 0f)
                {
                    _phase = 2;
                    _stateTimer = 0.20f;
                    _vel = _lockedDir * 12.6f;
                    _rig.SetTelegraph(false);
                    _rig.TriggerLungeAnim();
                    CombatVfx.Instance?.SpawnKatanaSlash(ChestCenter + _lockedDir * 0.5f, Mathf.Atan2(_lockedDir.y, _lockedDir.x) * Mathf.Rad2Deg, false, 1.12f, NocturneConfig.NeonGold);
                }
            }
            else
            {
                _stateTimer -= dt;
                var player = NocturnePlayer.Instance;
                if (player != null && Vector2.Distance(ChestCenter, player.ChestCenter) < Radius + 0.68f)
                {
                    player.TakeDamage(_lockedDir, this);
                    _phase = 0; _attackCd = 0.90f;
                    return;
                }
                if (_stateTimer <= 0f) { _phase = 0; _attackCd = 0.85f; }
            }
        }

        // AI 3: MULTI-DIRECTION FIREBALL CASTER — Tighter fan volleys & faster fireballs!
        private void TickMultiFireCaster(float dt, Vector2 playerPos, Vector2 dir, float dist)
        {
            Vector2 playerChest = NocturnePlayer.Instance != null ? NocturnePlayer.Instance.ChestCenter : (playerPos + Vector2.up * 0.58f);
            Vector2 aimToChest = (playerChest - ChestCenter).normalized;

            if (_phase == 0)
            {
                Vector2 tangent = new Vector2(-dir.y, dir.x) * _flankSign;
                if (dist > 10.5f) _vel = (dir * 0.85f + tangent * 0.35f).normalized * _moveSpeed;
                else if (dist < 5.8f) _vel = (-dir * 0.75f + tangent * 0.55f).normalized * _moveSpeed;
                else _vel = tangent * (_moveSpeed * 0.65f);

                if (dist < 15.0f && _attackCd <= 0f)
                {
                    _phase = 1;
                    _stateTimer = 0.66f;
                    _lockedDir = aimToChest;
                    _vel = Vector2.zero;
                    _rig.SetTelegraph(true);

                    bool threeWay = Random.value < 0.76f;
                    if (threeWay)
                    {
                        _lockedVolleyDirs = new[]
                        {
                            (Vector2)(Quaternion.Euler(0, 0, -21f) * aimToChest),
                            aimToChest,
                            (Vector2)(Quaternion.Euler(0, 0,  21f) * aimToChest)
                        };
                    }
                    else
                    {
                        _lockedVolleyDirs = new[]
                        {
                            (Vector2)(Quaternion.Euler(0, 0, -13f) * aimToChest),
                            (Vector2)(Quaternion.Euler(0, 0,  13f) * aimToChest)
                        };
                    }
                    ShowAimTraces();
                }
            }
            else if (_phase == 1)
            {
                _vel = Vector2.zero;
                _stateTimer -= dt;
                ShowAimTraces();

                if (_stateTimer <= 0f)
                {
                    _rig.SetTelegraph(false);
                    HideAimLines();
                    _rig.TriggerFireballCast();

                    if (_lockedVolleyDirs != null)
                    {
                        for (int i = 0; i < _lockedVolleyDirs.Length; i++)
                        {
                            Vector2 d = _lockedVolleyDirs[i];
                            Vector2 muzzle = ChestCenter + d * 0.55f;
                            ArenaDirector.Instance?.SpawnEnemyFireball(muzzle, d * 15.6f);
                            CombatVfx.Instance?.SpawnMuzzleFlash(muzzle, d, NocturneConfig.NeonGold);
                        }
                    }
                    NocturneAudio.Instance?.PlayEnemyShot();
                    _phase = 0;
                    _attackCd = 1.55f;
                }
            }
        }

        private void ShowAimTraces()
        {
            if (_aimLines == null || _lockedVolleyDirs == null) return;
            Vector3 start = new Vector3(ChestCenter.x, ChestCenter.y, 0f);
            for (int i = 0; i < _aimLines.Length; i++)
            {
                bool active = i < _lockedVolleyDirs.Length;
                _aimLines[i].enabled = active;
                if (active)
                {
                    _aimLines[i].SetPosition(0, start);
                    _aimLines[i].SetPosition(1, start + new Vector3(_lockedVolleyDirs[i].x, _lockedVolleyDirs[i].y, 0f) * 14f);
                }
            }
        }

        // AI 4: NINJA — Stalks outer rim, blinks into ambush flank, strikes, then leaps back!
        private void TickProwlerNinja(float dt, Vector2 playerPos, Vector2 dir, float dist)
        {
            if (_phase == 0)
            {
                Vector2 tangent = new Vector2(-dir.y, dir.x) * _flankSign;
                _vel = (dist > 7.5f ? (dir * 0.7f + tangent * 0.6f) : tangent).normalized * _moveSpeed;

                if (dist < 9.5f && _attackCd <= 0f)
                {
                    CombatVfx.Instance?.SpawnSmokePuff(Position, NocturneConfig.CyberPurple);
                    Vector2 blinkPos = playerPos + Random.insideUnitCircle.normalized * 3.1f;
                    blinkPos.x = Mathf.Clamp(blinkPos.x, -NocturneConfig.ArenaHalfW + 1.0f, NocturneConfig.ArenaHalfW - 1.0f);
                    blinkPos.y = Mathf.Clamp(blinkPos.y, -NocturneConfig.ArenaHalfH + 1.0f, NocturneConfig.ArenaHalfH - 1.0f);
                    blinkPos = NocturneConfig.ResolveObstacles(blinkPos, Radius);
                    transform.position = new Vector3(blinkPos.x, blinkPos.y, 0f);
                    CombatVfx.Instance?.SpawnSmokePuff(blinkPos, NocturneConfig.CyberPurple);

                    _lockedDir = (playerPos - blinkPos).normalized;
                    _phase = 1;
                    _stateTimer = 0.40f;
                    _vel = Vector2.zero;
                    _rig.SetTelegraph(true);
                }
            }
            else if (_phase == 1)
            {
                _vel = Vector2.zero;
                _stateTimer -= dt;
                if (_stateTimer <= 0f)
                {
                    _phase = 2;
                    _stateTimer = 0.17f;
                    _vel = _lockedDir * 16.5f;
                    _rig.SetTelegraph(false);
                    _rig.TriggerKatanaSwing();
                }
            }
            else
            {
                _stateTimer -= dt;
                var player = NocturnePlayer.Instance;
                if (player != null && Vector2.Distance(ChestCenter, player.ChestCenter) < Radius + 0.62f)
                {
                    player.TakeDamage(_lockedDir, this);
                    _phase = 0; _attackCd = 2.15f;
                    return;
                }
                if (_stateTimer <= 0f) { _phase = 0; _attackCd = 2.15f; }
            }
        }

        // =========================================================================
        // SEKIRO-STYLE BOSS LEAP, EXHAUSTION WINDOW & INSTANT COUNTER-PARRY EXECUTION
        // =========================================================================
        private void StartBossLeap(Vector2 targetPos, float dur = 0.72f)
        {
            targetPos.x = Mathf.Clamp(targetPos.x, -NocturneConfig.ArenaHalfW + 1.6f, NocturneConfig.ArenaHalfW - 1.6f);
            targetPos.y = Mathf.Clamp(targetPos.y, -NocturneConfig.ArenaHalfH + 1.4f, NocturneConfig.ArenaHalfH - 1.4f);
            targetPos = NocturneConfig.ResolveObstacles(targetPos, Radius);

            _isLeaping = true;
            _leapStart = Position;
            _leapTarget = targetPos;
            _leapAge = 0f;
            _leapDur = dur;
            _phase = 0;
            _vel = Vector2.zero;
            _rig?.SetTelegraph(false);
            _rig?.TriggerDashSquash();

            // Show clear landing danger hazard so player can dodge the shockwave slam!
            ArenaDirector.Instance?.SpawnBossHazard(targetPos, 2.35f, dur + 0.05f, Archetype == EnemyArchetype.BossGolgeAga ? 2 : 0);
            CombatVfx.Instance?.SpawnSmokePuff(Position, Archetype == EnemyArchetype.BossGolgeAga ? NocturneConfig.AcidGreen : NocturneConfig.CyberPurple);
            NocturneAudio.Instance?.PlayDash();
        }

        private void OnBossLeapLanded(Vector2 playerPos)
        {
            _bossLeapsDone++;
            NocturneCamera.Instance?.AddShake(0.45f);
            CombatVfx.Instance?.SpawnFireballExplosion(Position, Archetype == EnemyArchetype.BossGolgeAga ? 2 : 0, 1.35f);
            NocturneAudio.Instance?.PlayFireballCast();

            // Spray ring of fireballs on slam!
            int fan = 5 + Mathf.Min(3, _bossTier);
            Vector2 aim = (playerPos - Position).sqrMagnitude > 0.01f ? (playerPos - Position).normalized : Vector2.right;
            float bSpd = 13.8f + Mathf.Min(3.5f, _bossTier * 0.6f);
            for (int i = 0; i < fan; i++)
            {
                float ang = (i - (fan - 1) * 0.5f) * 24f;
                Vector2 bd = Quaternion.Euler(0, 0, ang) * aim;
                ArenaDirector.Instance?.SpawnEnemyFireball(ChestCenter + bd * 0.65f, bd * bSpd);
            }

            // After 2 acrobatic leaps (3 at high tiers), Boss pants & collapses EXHAUSTED — NOW you can strike!
            int leapsNeeded = _bossTier >= 3 ? 3 : 2;
            if (_bossLeapsDone >= leapsNeeded)
            {
                EnterBossExhausted(3.8f);
            }
            else
            {
                _attackCd = Mathf.Max(0.55f, 0.95f - _bossTier * 0.06f);
            }
        }

        public void EnterBossExhausted(float dur)
        {
            if (!IsBoss || !IsAlive) return;
            _bossExhaustedTimer = Mathf.Max(_bossExhaustedTimer, dur);
            _phase = 0;
            _vel = Vector2.zero;
            _rig?.SetTelegraph(false);
            _rig?.SetExhausted(true);
            NocturneEvents.RaiseBossHp(Mathf.Clamp01((float)Hp / MaxHp), $"{_bossTitle} — {Loc.Get("boss_tired")}");
            NocturneEvents.RaiseCallout(ChestCenter + Vector2.up * 1.1f, Loc.Get("boss_tired"), NocturneConfig.AcidGreen);
        }

        public void OnBossParriedByPlayer()
        {
            // Skillful [E] block against Boss rush also breaks Boss posture into Exhausted state!
            EnterBossExhausted(2.8f);
        }

        private IEnumerator BossCounterParryExecution()
        {
            _executingPlayer = true;
            _phase = 0;
            _vel = Vector2.zero;
            _rig?.SetTelegraph(false);

            var player = NocturnePlayer.Instance;
            if (player == null || player.IsDead)
            {
                _executingPlayer = false;
                yield break;
            }

            // Lock player completely — unavoidable Sekiro-style counter-parry execution!
            player.BeginBossExecutionLock();

            NocturneAudio.Instance?.PlaySwordBlock();
            CombatVfx.Instance?.SpawnSwordClash(ChestCenter);
            NocturneCamera.Instance?.AddShake(0.45f);
            NocturneCamera.Instance?.ZoomPunch(0.48f);
            NocturneCamera.Instance?.Flash(NocturneConfig.NeonPink, 0.30f, 0.22f);
            NocturneEvents.RaiseCallout(ChestCenter + Vector2.up * 1.15f, Loc.Get("boss_parry"), NocturneConfig.NeonPink);
            NocturneEvents.RaiseBanner(Loc.Get("boss_parry"), Loc.Get("boss_guard"), NocturneConfig.NeonPink);

            Time.timeScale = 0.22f;
            yield return new WaitForSecondsRealtime(0.26f);

            if (player != null && !player.IsDead && IsAlive)
            {
                // Boss dashes right through the frozen player with a lethal crimson-purple execution cross-slash!
                Vector2 dirToPlayer = (player.Position - Position).sqrMagnitude > 0.01f
                    ? (player.Position - Position).normalized : Vector2.right;
                Vector2 startPos = Position;
                Vector2 endPos = player.Position + dirToPlayer * 1.85f;
                endPos.x = Mathf.Clamp(endPos.x, -NocturneConfig.ArenaHalfW + 0.9f, NocturneConfig.ArenaHalfW - 0.9f);
                endPos.y = Mathf.Clamp(endPos.y, -NocturneConfig.ArenaHalfH + 0.9f, NocturneConfig.ArenaHalfH - 0.9f);
                endPos = NocturneConfig.ResolveObstacles(endPos, Radius);

                transform.position = new Vector3(endPos.x, endPos.y, 0f);
                _rig?.TriggerKatanaSwing();
                float ang = Mathf.Atan2(dirToPlayer.y, dirToPlayer.x) * Mathf.Rad2Deg;
                CombatVfx.Instance?.SpawnDragonBeam(startPos + Vector2.up * 0.6f, endPos + Vector2.up * 0.6f, NocturneConfig.NeonPink);
                CombatVfx.Instance?.SpawnKatanaSlash(player.ChestCenter, ang, false, 1.95f, NocturneConfig.NeonPink);
                CombatVfx.Instance?.SpawnCutLine(player.ChestCenter, ang + 25f, NocturneConfig.CyberPurple, 1.8f, true);
                CombatVfx.Instance?.SpawnCutLine(player.ChestCenter, ang - 25f, NocturneConfig.NeonPink, 1.8f, true);
                NocturneAudio.Instance?.PlayDragonSlash();
                yield return new WaitForSecondsRealtime(0.18f);
            }

            Time.timeScale = 1f;
            if (player != null && !player.IsDead)
                player.FinishBossExecutionDeath(this);

            _executingPlayer = false;
        }

        // BOSS 1 (1v1 SEKIRO DUEL): IRON VANGUARD — Acrobatic Leaps + Blazing Rush -> Exhausted Window!
        private void TickDemirYeniceriBoss(float dt, Vector2 playerPos, Vector2 dir, float dist)
        {
            float cdBase = Mathf.Max(0.62f, 1.15f - _bossTier * 0.08f);
            float telegraphDur = Mathf.Max(0.28f, 0.42f - _bossTier * 0.025f);
            Vector2 playerChest = NocturnePlayer.Instance != null ? NocturnePlayer.Instance.ChestCenter : (playerPos + Vector2.up * 0.58f);

            if (_phase == 0)
            {
                _vel = dir * _moveSpeed;
                if (_attackCd <= 0f)
                {
                    _lockedDir = (playerChest - ChestCenter).normalized;
                    _phase = 1;
                    _stateTimer = telegraphDur;
                    _vel = Vector2.zero;
                    _rig.SetTelegraph(true);
                }
            }
            else if (_phase == 1)
            {
                _vel = Vector2.zero;
                _stateTimer -= dt;
                if (_stateTimer <= 0f)
                {
                    _rig.SetTelegraph(false);
                    _bossActionCount++;
                    int pattern = _bossActionCount % 3;

                    if (pattern == 1 || pattern == 0)
                    {
                        // Pattern 1 & 3: ACROBATIC ARENA LEAP! (Jumps high to flanking/target point, then slams!)
                        Vector2 jumpTarget = pattern == 1
                            ? playerPos + Random.insideUnitCircle.normalized * 2.2f
                            : new Vector2(Random.Range(-7.5f, 7.5f), Random.Range(-3.5f, 3.5f));
                        StartBossLeap(jumpTarget, 0.72f);
                    }
                    else
                    {
                        // Pattern 2: Heavy Rush Lunge (Blockable with [E] to instantly exhaust Boss!)
                        _phase = 2;
                        _stateTimer = 0.25f;
                        _vel = _lockedDir * (20.5f + Mathf.Min(5f, _bossTier * 1.0f));
                        _rig.TriggerKatanaSwing();
                        CombatVfx.Instance?.SpawnKatanaSlash(ChestCenter + _lockedDir * 0.8f, Mathf.Atan2(_lockedDir.y, _lockedDir.x) * Mathf.Rad2Deg, false, 1.55f, NocturneConfig.CyberPurple);
                        NocturneAudio.Instance?.PlayDash();
                    }
                }
            }
            else
            {
                _stateTimer -= dt;
                CombatVfx.Instance?.SpawnAfterimage(Position, NocturneConfig.CyberPurple);
                var player = NocturnePlayer.Instance;
                if (player != null && Vector2.Distance(ChestCenter, player.ChestCenter) < Radius + 0.68f)
                {
                    player.TakeDamage(_lockedDir, this);
                    _phase = 0; _attackCd = cdBase;
                    return;
                }
                if (_stateTimer <= 0f) { _phase = 0; _attackCd = cdBase * 0.85f; }
            }
        }

        // BOSS 2 (1v1 SEKIRO DUEL): PHANTOM WARDEN — Shadow Leaps + Blink Slash -> Exhausted Window!
        private void TickGolgeAgaBoss(float dt, Vector2 playerPos, Vector2 dir, float dist)
        {
            float cdBase = Mathf.Max(0.55f, 1.05f - _bossTier * 0.08f);
            float telegraphDur = Mathf.Max(0.26f, 0.38f - _bossTier * 0.025f);
            Vector2 playerChest = NocturnePlayer.Instance != null ? NocturnePlayer.Instance.ChestCenter : (playerPos + Vector2.up * 0.58f);

            if (_phase == 0)
            {
                _vel = dir * _moveSpeed;
                if (_attackCd <= 0f)
                {
                    _lockedDir = (playerChest - ChestCenter).normalized;
                    _phase = 1;
                    _stateTimer = telegraphDur;
                    _vel = Vector2.zero;
                    _rig.SetTelegraph(true);
                }
            }
            else if (_phase == 1)
            {
                _vel = Vector2.zero;
                _stateTimer -= dt;
                if (_stateTimer <= 0f)
                {
                    _rig.SetTelegraph(false);
                    _bossActionCount++;
                    int pattern = _bossActionCount % 3;

                    if (pattern == 1 || pattern == 0)
                    {
                        // Fast Acrobatic Shadow Leap across the neon street!
                        Vector2 jumpTarget = pattern == 1
                            ? playerPos + Random.insideUnitCircle.normalized * 1.8f
                            : new Vector2(Random.Range(-8.0f, 8.0f), Random.Range(-3.8f, 3.8f));
                        StartBossLeap(jumpTarget, 0.62f);
                    }
                    else
                    {
                        // Shadow Blink Ambush Strike (Blockable with [E]!)
                        _phase = 2;
                        _stateTimer = 0.22f;
                        _vel = _lockedDir * (22.0f + Mathf.Min(5f, _bossTier * 1.0f));
                        _rig.TriggerKatanaSwing();
                        CombatVfx.Instance?.SpawnKatanaSlash(ChestCenter + _lockedDir * 0.75f, Mathf.Atan2(_lockedDir.y, _lockedDir.x) * Mathf.Rad2Deg, true, 1.50f, NocturneConfig.AcidGreen);
                        NocturneAudio.Instance?.PlayDash();
                    }
                }
            }
            else
            {
                _stateTimer -= dt;
                CombatVfx.Instance?.SpawnAfterimage(Position, NocturneConfig.AcidGreen);
                var player = NocturnePlayer.Instance;
                if (player != null && Vector2.Distance(ChestCenter, player.ChestCenter) < Radius + 0.64f)
                {
                    player.TakeDamage(_lockedDir, this);
                    _phase = 0; _attackCd = cdBase;
                    return;
                }
                if (_stateTimer <= 0f) { _phase = 0; _attackCd = cdBase * 0.80f; }
            }
        }

        private void ApplyMove(float dt, Vector2 aimDir, bool useSeparation)
        {
            Vector2 moveVel = _vel;
            if (useSeparation && ArenaDirector.Instance != null)
                moveVel += ArenaDirector.Instance.GetSeparationForce(this);

            // 2.5D Beat-'em-Up Depth Physics: all NPCs & Bosses step naturally in Y depth (~70% of horizontal speed!)
            moveVel.y *= 0.70f;

            Vector2 next = Position + moveVel * dt;
            if (!_enteredPlaza)
            {
                // Jog cleanly in from the open side-alley onto the Neo-Istanbul plaza!
                if (Mathf.Abs(next.x) < NocturneConfig.ArenaHalfW - 0.8f && Mathf.Abs(next.y) < NocturneConfig.ArenaHalfH - 0.8f)
                    _enteredPlaza = true;
            }
            else
            {
                next.x = Mathf.Clamp(next.x, -NocturneConfig.ArenaHalfW + 0.6f, NocturneConfig.ArenaHalfW - 0.6f);
                next.y = Mathf.Clamp(next.y, -NocturneConfig.ArenaHalfH + 0.6f, NocturneConfig.ArenaHalfH - 0.6f);
            }
            next = NocturneConfig.ResolveObstacles(next, Radius * 0.85f);
            transform.position = new Vector3(next.x, next.y, 0f);
            _rig?.UpdateAnimation(moveVel, aimDir, dt);
        }

        public bool TakeHit(int dmg, Vector2 hitDir, bool bypassShield, bool isSpecial)
        {
            if (!IsAlive) return false;

            // SEKIRO-STYLE BOSS COUNTER-PARRY EXECUTION!
            // If Boss is NOT exhausted: hitting Boss deals ZERO damage and triggers instant lethal counter-parry!
            if (IsBoss && _bossExhaustedTimer <= 0f)
            {
                if (_isLeaping)
                {
                    // Mid-air Boss cannot be hit!
                    CombatVfx.Instance?.SpawnSwordClash(ChestCenter);
                    return false;
                }
                if (!_executingPlayer && NocturnePlayer.Instance != null && !NocturnePlayer.Instance.IsDead)
                    StartCoroutine(BossCounterParryExecution());
                return false;
            }

            if (Archetype == EnemyArchetype.Tank && !bypassShield && Hp > 1)
            {
                Hp -= 1;
                _rig.SetOverheadHp((float)Hp / MaxHp);
                _rig.FlashWhite(0.16f);
                _vel = hitDir * 8.5f;
                _staggerTimer = 0.25f;
                CombatVfx.Instance?.SpawnSwordClash(ChestCenter - hitDir * 0.35f);
                CombatVfx.Instance?.SpawnBloodHitSpray(Position, hitDir, 4);
                NocturneAudio.Instance?.PlaySwordBlock();
                return false;
            }

            Hp -= dmg;
            if (IsBoss)
            {
                string st = _bossExhaustedTimer > 0f ? Loc.Get("boss_tired") : Loc.Get("boss_guard");
                NocturneEvents.RaiseBossHp(Mathf.Clamp01((float)Hp / MaxHp), $"{_bossTitle} — {st}");
            }
            else if (MaxHp > 1) _rig.SetOverheadHp((float)Hp / MaxHp);

            if (Hp <= 0)
            {
                Die(hitDir, isSpecial);
                return true;
            }

            _rig.FlashWhite(0.15f);
            _vel = hitDir * (IsBoss ? 4.4f : 7.5f);
            _staggerTimer = IsBoss ? 0.10f : 0.18f;
            CombatVfx.Instance?.SpawnBloodHitSpray(Position, hitDir, 8);
            CombatVfx.Instance?.SpawnBloodExplosion(Position, hitDir, 0.80f);
            return false;
        }

        private void Die(Vector2 hitDir, bool isSpecial)
        {
            IsAlive = false;
            HideAimLines();

            if (IsBoss) NocturneAudio.Instance?.PlayBossDeath();
            else NocturneAudio.Instance?.PlayEnemyDeath();

            if (_rig != null && _rig.AnimSet.Death != null)
                CombatVfx.Instance?.SpawnDeathAnim(_rig.AnimSet.Death, Position, _rig.FacingLeft, _rig.BaseScale, _rig.BaseTint);

            // Visceral Nocturne dismemberment: flying severed head + sliced torso + bouncing arterial blood spray!
            CombatVfx.Instance?.SpawnDismemberment(Position, hitDir, IsBoss);
            CombatVfx.Instance?.SpawnBloodExplosion(Position, hitDir, IsBoss ? 2.1f : (isSpecial ? 1.40f : 1.12f));
            CombatVfx.Instance?.StampFloorBlood(Position, hitDir, IsBoss ? 2.0f : 1.15f);

            if (IsBoss)
            {
                NocturneEvents.RaiseBossHp(-1f, "");
                NocturneEvents.RaiseBanner($"{_bossTitle} {Loc.Get("boss_down")}", Loc.Get("duel_win"), NocturneConfig.NeonGold);
                NocturneCamera.Instance?.Flash(NocturneConfig.NeonGold, 0.32f, 0.30f);
                NocturneCamera.Instance?.AddShake(0.75f);
            }

            ArenaDirector.Instance?.TrySpawnGoldDrop(Position, Archetype, _bossTier);
            ArenaDirector.Instance?.OnEnemyDied(this);
            Destroy(gameObject);
        }
    }
}
