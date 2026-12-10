using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace AkaneGame
{
    // 1-HP Akane Combat with Stamina anti-spam, stationary 3-hit distinct combo, stationary [E] Block,
    // stationary Right-Click Fireball Cast (upgradeable flame types!) & non-lethal invincible Dash!
    public class AkanePlayer : MonoBehaviour
    {
        public static AkanePlayer Instance { get; private set; }

        public ArticulatedCharacter Rig { get; private set; }
        public Vector2 Position => transform.position;
        public Vector2 ChestCenter => Position + new Vector2(0f, 0.58f);
        public Vector2 Velocity => _vel;
        public Vector2 AimDir { get; private set; } = Vector2.right;
        public Vector2 AimWorldPos { get; private set; }
        public bool IsDead => _hp <= 0;
        public bool IsDashing => _dashTimer > 0f;
        public bool IsBlocking => _blockActiveTimer > 0f;
        public bool IsCasting => _castLockTimer > 0f;
        public bool IsDragonSlayerActive => _dragonSlayerRunning;
        public bool IsLockedByExecution => _lockedByBossExecution;

        public int Hp => _hp;
        public int MaxHp => _maxHp;
        public float Stamina => _stamina;
        public int MaxStamina => 2;
        public int Ammo => _ammo;
        public int MaxAmmo => _maxAmmo;
        public float Special => _special;

        private Vector2 _vel;
        private int _hp;
        private int _maxHp;
        private float _stamina;
        private int _ammo;
        private int _maxAmmo;
        private float _ammoReloadTimer;
        private float _special;
        private float _specialNoKillTimer;
        private int _shieldKillCounter;

        private float _slashCd;
        private float _slashBufferTimer;
        private float _gunCd;
        private float _castLockTimer;
        private float _dashTimer;
        private float _dashGhostTimer;
        private Vector2 _dashDir;
        private float _invulnTimer;
        private float _blockActiveTimer;
        private float _blockCooldown;
        private bool _dragonSlayerRunning;
        private bool _lockedByBossExecution;

        private const float BlockCooldownDur = 0.34f;
        private const float SlashStaminaCost = 0.56f;
        private const float FireballStaminaCost = 0.65f;
        private const float DashStaminaCost = 0.85f;

        private Camera _cachedCam;
        private static readonly System.Collections.Generic.List<RaycastResult> _uiRaycastBuf = new System.Collections.Generic.List<RaycastResult>(8);
        private static PointerEventData _cachedPed;

        public void Initialize()
        {
            Instance = this;
            KaraKilicAssetBank.EnsureLoaded();
            Rig = gameObject.AddComponent<ArticulatedCharacter>();
            // Color.clear for auraColor & EmitSwordEmbers = false eliminates any blinking white/bright blob behind the walking hero!
            Rig.BuildSpriteRig(KaraKilicAssetBank.Hero, new Color(0.96f, 0.92f, 0.88f, 1f), 1.08f, Color.clear, 60);
            Rig.EmitSwordEmbers = false;
            ApplyLoadoutVisuals();
        }

        // Mini live in-game opening animation shown on launch (replaces "Made with Unity" splash!)
        public void PlayOpeningFlourish()
        {
            if (gameObject.activeInHierarchy)
                StartCoroutine(OpeningFlourishRoutine());
        }

        private IEnumerator OpeningFlourishRoutine()
        {
            if (Rig == null) yield break;
            if (Rig.BodySr != null) Rig.BodySr.enabled = true;
            AimDir = Vector2.right;
            yield return new WaitForSecondsRealtime(0.28f);

            // Flourish 1: Neon Purple slash arc!
            Rig.TriggerKatanaSwing();
            CombatVfx.Instance?.SpawnKatanaSlash(ChestCenter + new Vector2(0.75f, 0.08f), 10f, false, 1.45f, AkaneConfig.CyberPurple);
            AkaneAudio.Instance?.PlayKatanaSwing();
            yield return new WaitForSecondsRealtime(0.55f);

            // Flourish 2: Backhand Neon Green + Crimson flourish!
            AimDir = new Vector2(-1f, 0.1f).normalized;
            Rig.TriggerKatanaSwing();
            CombatVfx.Instance?.SpawnKatanaSlash(ChestCenter + new Vector2(-0.75f, 0.12f), 170f, true, 1.55f, AkaneConfig.AcidGreen);
            CombatVfx.Instance?.SpawnSwordClash(ChestCenter + new Vector2(-0.55f, 0.25f));
            AkaneAudio.Instance?.PlayKatanaSwing();
            yield return new WaitForSecondsRealtime(0.45f);

            AimDir = Vector2.right;
        }

        private GearDef CurKatana => AkaneConfig.Katanas[Mathf.Clamp(AkaneSave.Data.EquippedKatana, 0, AkaneConfig.Katanas.Length - 1)];
        private GearDef CurGun => AkaneConfig.Guns[Mathf.Clamp(AkaneSave.Data.EquippedGun, 0, AkaneConfig.Guns.Length - 1)];
        private GearDef CurChip => AkaneConfig.Chips[Mathf.Clamp(AkaneSave.Data.EquippedChip, 0, AkaneConfig.Chips.Length - 1)];
        private int KatanaLvl => Mathf.Max(1, AkaneSave.GetItemLevel(0, AkaneSave.Data.EquippedKatana));
        private int GunLvl => Mathf.Max(1, AkaneSave.GetItemLevel(1, AkaneSave.Data.EquippedGun));
        private int ChipLvl => Mathf.Max(1, AkaneSave.GetItemLevel(2, AkaneSave.Data.EquippedChip));

        public void ApplyLoadoutVisuals()
        {
            Rig?.SetBladeColor(CurKatana.Accent);
        }

        public void ReviveInPlace()
        {
            StopAllCoroutines();
            _dragonSlayerRunning = false;
            _lockedByBossExecution = false;
            _dashTimer = 0f;
            _castLockTimer = 0f;
            _blockActiveTimer = 0f;
            _blockCooldown = 0f;
            _invulnTimer = 2.6f;

            _maxHp = CurChip.StartBonusShield ? 2 : 1;
            _hp = _maxHp;
            _stamina = MaxStamina;
            _ammo = _maxAmmo;

            if (Rig?.BodySr != null) Rig.BodySr.enabled = true;
            Rig?.SetBlocking(false);
            Rig?.SetUnderfootStamina(1f);
            Rig?.SetAlpha(1f);

            // Golden shockwave pushes back & staggers nearby enemies so player revives safely!
            CombatVfx.Instance?.SpawnFireballExplosion(ChestCenter, 0, 1.85f);
            AkaneAudio.Instance?.PlayUpgradeBuy();
            AkaneCamera.Instance?.AddShake(0.45f);
            AkaneCamera.Instance?.Flash(AkaneConfig.NeonGold, 0.28f, 0.24f);

            var enemies = ArenaDirector.Instance?.ActiveEnemies;
            if (enemies != null)
            {
                for (int i = 0; i < enemies.Count; i++)
                {
                    var e = enemies[i];
                    if (e == null || !e.IsAlive) continue;
                    Vector2 away = e.Position - Position;
                    if (away.sqrMagnitude < 7.0f * 7.0f)
                        e.Stagger(1.35f, (away.sqrMagnitude > 0.01f ? away.normalized : Vector2.right) * 14f);
                }
            }

            AkaneEvents.RaiseVitality(_hp, _maxHp);
            AkaneEvents.RaiseStamina(_stamina, MaxStamina);
            AkaneEvents.RaiseAmmo(_ammo, _maxAmmo, 0f);
            AkaneEvents.RaiseSpecial(_special);
            AkaneEvents.RaiseBlock(false, 1f);
        }

        public void ResetForMenu()
        {
            StopAllCoroutines();
            _dragonSlayerRunning = false;
            _lockedByBossExecution = false;
            _blockActiveTimer = 0f;
            _blockCooldown = 0f;
            _castLockTimer = 0f;
            transform.position = new Vector3(3.2f, -0.8f, 0f);
            _vel = Vector2.zero;
            ApplyLoadoutVisuals();
            if (Rig?.BodySr != null) Rig.BodySr.enabled = true;
            Rig?.SetBlocking(false);
            Rig?.SetUnderfootStamina(1f);
            Rig?.SetAlpha(1f);
        }

        public void ResetForRun()
        {
            StopAllCoroutines();
            _dragonSlayerRunning = false;
            _lockedByBossExecution = false;
            transform.position = Vector3.zero;
            _vel = Vector2.zero;
            _dashTimer = 0f;
            _slashCd = 0f;
            _gunCd = 0f;
            _castLockTimer = 0f;
            _blockActiveTimer = 0f;
            _blockCooldown = 0f;
            _invulnTimer = 0.6f;
            _shieldKillCounter = 0;

            // 1-HP Akane base (+1 starting shield if wearing bonus shield chip!)
            _maxHp = CurChip.StartBonusShield ? 2 : 1;
            _hp = _maxHp;
            _stamina = MaxStamina;

            _maxAmmo = Mathf.Clamp(3 + CurGun.ExtraAmmo + (GunLvl >= 4 ? 1 : 0), 2, 6);
            _ammo = _maxAmmo;
            _ammoReloadTimer = 0f;
            _special = 0f;
            _specialNoKillTimer = 0f;

            ApplyLoadoutVisuals();
            if (Rig?.BodySr != null) Rig.BodySr.enabled = true;
            Rig?.SetBlocking(false);
            Rig?.SetUnderfootStamina(1f);
            Rig?.SetAlpha(1f);

            AkaneEvents.RaiseVitality(_hp, _maxHp);
            AkaneEvents.RaiseStamina(_stamina, MaxStamina);
            AkaneEvents.RaiseAmmo(_ammo, _maxAmmo, 0f);
            AkaneEvents.RaiseSpecial(_special);
            AkaneEvents.RaiseBlock(false, 1f);
        }

        public void OnEnemyKilledReward(Vector2 deadEnemyPos)
        {
            _specialNoKillTimer = 0f;
            float lvlMult = 1f + (KatanaLvl - 1) * 0.06f + (ChipLvl - 1) * 0.05f;
            // 5 kills cleanly locks in 1 full special segment! Soul orb visually flies from dead enemy into bar!
            float specGain = 0.20f * Mathf.Max(1f, CurKatana.SpecialMult) * Mathf.Max(1f, CurChip.SpecialMult) * lvlMult;
            _special = Mathf.Min(3f, _special + specGain);
            AkaneEvents.RaiseSoulOrb(deadEnemyPos, specGain);
            AkaneEvents.RaiseSpecial(_special);

            if (_ammo < _maxAmmo)
            {
                _ammo = Mathf.Min(_maxAmmo, _ammo + 1);
                _ammoReloadTimer = 0f;
                AkaneEvents.RaiseAmmo(_ammo, _maxAmmo, 0f);
            }
            float stamGain = 0.28f * Mathf.Max(1f, CurChip.StaminaMult) * (1f + (ChipLvl - 1) * 0.06f);
            _stamina = Mathf.Min(MaxStamina, _stamina + stamGain);
            Rig?.SetUnderfootStamina(_stamina / MaxStamina);
            AkaneEvents.RaiseStamina(_stamina, MaxStamina);

            // Bonus Shield Recharge (every 25 kills default, or every 15 kills at Chip Lv.3+!)
            int shieldKillsReq = ChipLvl >= 3 ? 16 : 25;
            if (_hp < 2)
            {
                _shieldKillCounter++;
                if (_shieldKillCounter >= shieldKillsReq)
                {
                    _shieldKillCounter = 0;
                    _maxHp = 2;
                    _hp = 2;
                    AkaneEvents.RaiseVitality(_hp, _maxHp);
                    CombatVfx.Instance?.SpawnSwordClash(ChestCenter);
                    AkaneAudio.Instance?.PlaySwordBlock();
                    AkaneEvents.RaiseCallout(ChestCenter + Vector2.up * 0.7f, Loc.Get("call_shield"), AkaneConfig.NeonGold);
                }
            }
        }

        private void Update()
        {
            var state = AkaneGameManager.Instance != null ? AkaneGameManager.Instance.State : GameState.Menu;
            if (state == GameState.Menu)
            {
                AimDir = new Vector2(Mathf.Cos(Time.time * 0.7f), Mathf.Sin(Time.time * 0.7f) * 0.35f).normalized;
                Rig?.UpdateAnimation(Vector2.zero, AimDir, Time.deltaTime);
                return;
            }
            if (state != GameState.Playing || IsDead || _dragonSlayerRunning) return;
            if (_lockedByBossExecution)
            {
                _vel = Vector2.zero;
                Rig?.UpdateAnimation(Vector2.zero, AimDir, Time.unscaledDeltaTime);
                return;
            }
            if (AkaneHud.Instance != null && AkaneHud.Instance.IsDialogueOpen)
            {
                Rig?.UpdateAnimation(Vector2.zero, Vector2.right, Time.deltaTime);
                return;
            }

            float dt = Time.deltaTime;
            if (_slashCd > 0f) _slashCd -= dt;
            if (_slashBufferTimer > 0f)
            {
                _slashBufferTimer -= dt;
                if (_slashCd <= 0f && !IsCasting)
                {
                    _slashBufferTimer = 0f;
                    ExecuteKatanaSlash();
                }
            }
            if (_gunCd > 0f) _gunCd -= dt;
            if (_castLockTimer > 0f) _castLockTimer -= dt;
            if (_invulnTimer > 0f) _invulnTimer -= dt;

            if (_blockActiveTimer > 0f)
            {
                _blockActiveTimer -= dt;
                if (_blockActiveTimer <= 0f)
                {
                    _blockActiveTimer = 0f;
                    Rig?.SetBlocking(false);
                    _blockCooldown = BlockCooldownDur;
                }
                AkaneEvents.RaiseBlock(_blockActiveTimer > 0f, 1f);
            }
            else if (_blockCooldown > 0f)
            {
                _blockCooldown = Mathf.Max(0f, _blockCooldown - dt);
                AkaneEvents.RaiseBlock(false, 1f - (_blockCooldown / BlockCooldownDur));
            }

            if (_stamina < MaxStamina && !IsDashing)
            {
                float regen = 0.78f * Mathf.Max(1f, CurChip.StaminaMult) * Mathf.Max(1f, CurKatana.StaminaMult) * (1f + (ChipLvl - 1) * 0.06f);
                _stamina = Mathf.Min(MaxStamina, _stamina + dt * regen);
                AkaneEvents.RaiseStamina(_stamina, MaxStamina);
            }
            Rig?.SetUnderfootStamina(_stamina / MaxStamina);

            if (_ammo < _maxAmmo)
            {
                _ammoReloadTimer += dt;
                float reloadDur = Mathf.Max(0.75f, (CurGun.ExtraAmmo >= 2 ? 1.10f : 1.70f) - (GunLvl - 1) * 0.10f);
                if (_ammoReloadTimer >= reloadDur)
                {
                    _ammoReloadTimer = 0f;
                    _ammo++;
                }
                AkaneEvents.RaiseAmmo(_ammo, _maxAmmo, _ammoReloadTimer / reloadDur);
            }

            // Segmented Floor-Locked Special Bar Decay:
            // Completed bars (1.0, 2.0, 3.0) NEVER decay; only partial progress above the locked floor drains if you stop killing!
            _specialNoKillTimer += dt;
            if (_specialNoKillTimer >= 2.5f && _special > 0.001f)
            {
                float lockedFloor = _special >= 2.995f ? 3f : (_special >= 1.995f ? 2f : (_special >= 0.995f ? 1f : 0f));
                if (_special > lockedFloor + 0.001f)
                {
                    _special = Mathf.MoveTowards(_special, lockedFloor, dt * 0.24f);
                    AkaneEvents.RaiseSpecial(_special);
                }
            }

            UpdateAimFromMouse(dt);
            ReadCombatInputs(dt);

            if (_invulnTimer > 0f && !IsDashing)
                Rig?.SetAlpha(Mathf.FloorToInt(_invulnTimer * 22f) % 2 == 0 ? 0.38f : 1f);
            else
                Rig?.SetAlpha(1f);

            Rig?.UpdateAnimation(_vel, AimDir, dt);
            ArenaBackdropRig.Instance?.SetPlayerPos(Position);
        }

        private void UpdateAimFromMouse(float dt)
        {
            // Smart Smooth Mobile Auto-Aim: softly rotates toward nearest live enemy or analog stick direction!
            if (MobileControls.IsActive)
            {
                Vector2 joy = MobileControls.Instance != null ? MobileControls.Instance.MoveInput : Vector2.zero;
                var enemies = ArenaDirector.Instance?.ActiveEnemies;
                YakuzaEnemy nearest = null;
                float bestSq = 15.5f * 15.5f;
                if (enemies != null)
                {
                    Vector2 me = ChestCenter;
                    for (int i = 0; i < enemies.Count; i++)
                    {
                        var e = enemies[i];
                        if (e == null || !e.IsAlive) continue;
                        float dSq = (e.ChestCenter - me).sqrMagnitude;
                        if (dSq < bestSq) { bestSq = dSq; nearest = e; }
                    }
                }
                Vector2 desiredAim = AimDir;
                if (nearest != null)
                {
                    AimWorldPos = nearest.ChestCenter;
                    Vector2 d = nearest.ChestCenter - ChestCenter;
                    if (d.sqrMagnitude > 0.002f) desiredAim = d.normalized;
                }
                else if (joy.sqrMagnitude > 0.04f)
                {
                    desiredAim = joy.normalized;
                    AimWorldPos = ChestCenter + desiredAim * 4f;
                }
                Vector2 blended = Vector2.Lerp(AimDir, desiredAim, 1f - Mathf.Exp(-18f * dt));
                if (blended.sqrMagnitude > 0.0001f) AimDir = blended.normalized;
                return;
            }

            if (_cachedCam == null) _cachedCam = Camera.main;
            var mouse = Mouse.current;
            if (_cachedCam == null || mouse == null) return;

            Vector2 mScr = mouse.position.ReadValue();
            Vector3 mWorld = _cachedCam.ScreenToWorldPoint(new Vector3(mScr.x, mScr.y, -_cachedCam.transform.position.z));
            AimWorldPos = new Vector2(mWorld.x, mWorld.y);
            Vector2 dir = AimWorldPos - ChestCenter;
            if (dir.sqrMagnitude > 0.002f) AimDir = dir.normalized;
        }

        public void TryMobileDash()
        {
            Vector2 joy = MobileControls.Instance != null ? MobileControls.Instance.MoveInput : Vector2.zero;
            TryDash(joy.sqrMagnitude > 0.05f ? joy : AimDir);
        }

        private void ReadCombatInputs(float dt)
        {
            Vector2 move = Vector2.zero;
            if (MobileControls.IsActive && MobileControls.Instance != null)
                move = MobileControls.Instance.MoveInput;

            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move.y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move.y -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move.x += 1f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) move.x -= 1f;
                if (move.sqrMagnitude > 1f) move.Normalize();

                if (kb.spaceKey.wasPressedThisFrame || kb.leftShiftKey.wasPressedThisFrame)
                    TryDash(move);

                if (kb.eKey.wasPressedThisFrame)
                    TryActivateBlock();

                if (kb.qKey.wasPressedThisFrame) TryDragonSlash();
                if (kb.rKey.wasPressedThisFrame) TryDragonSlayer();
            }

            var mouse = Mouse.current;
#if UNITY_EDITOR
            if (mouse != null && !IsPointerOverUi())
            {
                if (mouse.leftButton.wasPressedThisFrame) TryKatanaSlash();
                if (mouse.rightButton.wasPressedThisFrame) TryCastFireball();
                if (mouse.middleButton.wasPressedThisFrame) TryDragonSlash();
            }
#else
            if (!MobileControls.IsActive && mouse != null && !IsPointerOverUi())
            {
                if (mouse.leftButton.wasPressedThisFrame) TryKatanaSlash();
                if (mouse.rightButton.wasPressedThisFrame) TryCastFireball();
                if (mouse.middleButton.wasPressedThisFrame) TryDragonSlash();
            }
#endif

            if (_dashTimer > 0f)
            {
                _dashTimer -= dt;
                // 2.5D Beat-'em-Up Dash: crisp horizontal burst, natural depth stride!
                _vel = new Vector2(_dashDir.x * 24.5f, _dashDir.y * 16.5f);
                _dashGhostTimer -= dt;
                if (_dashGhostTimer <= 0f)
                {
                    _dashGhostTimer = 0.025f;
                    CombatVfx.Instance?.SpawnAfterimage(Position, AkaneConfig.NeonCyan);
                }
                // Dash is PURE invincible evasion — does NOT kill enemies on pass-through!
            }
            else if (IsCasting)
            {
                // Smooth quick stop only while Fireball casting — Blocking now allows full running!
                _vel = Vector2.Lerp(_vel, Vector2.zero, 1f - Mathf.Exp(-22f * dt));
            }
            else
            {
                // Classic 2.5D Beat-'em-Up Depth Movement (Streets of Rage golden ratio: Y depth speed = ~66% of X speed!)
                float speedX = IsBlocking ? 8.1f : 9.0f;
                float speedY = IsBlocking ? 5.3f : 5.9f;
                Vector2 targetVel = new Vector2(move.x * speedX, move.y * speedY);
                float rate = move.sqrMagnitude > 0.005f ? 16.5f : 13.5f;
                _vel = Vector2.Lerp(_vel, targetVel, 1f - Mathf.Exp(-rate * dt));
                if (_vel.sqrMagnitude < 0.001f && move.sqrMagnitude < 0.001f) _vel = Vector2.zero;
            }

            Vector2 nextPos = Position + _vel * dt;
            nextPos.x = Mathf.Clamp(nextPos.x, -AkaneConfig.ArenaHalfW + 0.65f, AkaneConfig.ArenaHalfW - 0.65f);
            nextPos.y = Mathf.Clamp(nextPos.y, -AkaneConfig.ArenaHalfH + 0.65f, AkaneConfig.ArenaHalfH - 0.65f);
            nextPos = AkaneConfig.ResolveObstacles(nextPos, 0.42f);
            transform.position = new Vector3(nextPos.x, nextPos.y, 0f);
        }

        private static bool IsPointerOverUi()
        {
            var es = EventSystem.current;
            var mouse = Mouse.current;
            if (es == null || mouse == null) return false;
            if (_cachedPed == null) _cachedPed = new PointerEventData(es);
            _cachedPed.position = mouse.position.ReadValue();
            _uiRaycastBuf.Clear();
            es.RaycastAll(_cachedPed, _uiRaycastBuf);
            return _uiRaycastBuf.Count > 0;
        }

        // Mobile Sword Block & Fireball Deflect — can now keep running smoothly while blocking!
        public void TryActivateBlock()
        {
            if (IsDead || _dragonSlayerRunning || _blockCooldown > 0f || _blockActiveTimer > 0.12f) return;

            bool refleks = CurChip.WideParry;
            _blockActiveTimer = (refleks ? 0.66f : 0.50f) + (ChipLvl - 1) * 0.03f;
            Rig?.SetBlocking(true);
            AkaneAudio.Instance?.PlayKatanaSwing();
            AkaneEvents.RaiseBlock(true, 1f);
        }

        public bool TryBlockMelee(YakuzaEnemy attacker, Vector2 incomingDir)
        {
            if (!IsBlocking) return false;

            Rig?.TriggerBlockImpactRecoil();
            AkaneAudio.Instance?.PlaySwordBlock();
            CombatVfx.Instance?.SpawnSwordClash(ChestCenter + (-incomingDir * 0.45f));
            AkaneCamera.Instance?.HitStop(0.062f);
            AkaneCamera.Instance?.ZoomPunch(0.30f);
            AkaneCamera.Instance?.AddShake(0.32f);
            AkaneEvents.RaiseCallout(ChestCenter + Vector2.up * 0.65f, Loc.Get("call_block"), AkaneConfig.NeonCyan);

            attacker?.Stagger(attacker.IsBoss ? 0.65f : 1.15f, -incomingDir * 10.0f);
            if (attacker != null && attacker.IsBoss) attacker.OnBossParriedByPlayer();

            _blockCooldown = 0f;
            _invulnTimer = Mathf.Max(_invulnTimer, 0.30f);
            _special = Mathf.Min(3f, _special + 0.30f);
            _stamina = Mathf.Min(MaxStamina, _stamina + 0.70f);
            AkaneEvents.RaiseSpecial(_special);
            AkaneEvents.RaiseStamina(_stamina, MaxStamina);

            if ((ChipId)AkaneSave.Data.EquippedChip == ChipId.Refleks)
                AkaneCamera.Instance?.TriggerSlowMo(0.42f, 0.35f);

            return true;
        }

        public bool TryDeflectBulletRandom(Vector2 bulletPos, Vector2 incomingVel)
        {
            if (!IsBlocking) return false;

            Rig?.TriggerBlockImpactRecoil();
            AkaneAudio.Instance?.PlayBulletRicochet();
            CombatVfx.Instance?.SpawnSwordClash(bulletPos);
            AkaneCamera.Instance?.HitStop(0.048f);
            AkaneCamera.Instance?.ZoomPunch(0.24f);
            AkaneCamera.Instance?.AddShake(0.26f);
            AkaneEvents.RaiseCallout(ChestCenter + Vector2.up * 0.65f, Loc.Get("call_deflect"), AkaneConfig.NeonGold);

            float backAngle = Mathf.Atan2(-incomingVel.y, -incomingVel.x) * Mathf.Rad2Deg;
            float randomSpread = Random.Range(-115f, 115f);
            float finalRad = (backAngle + randomSpread) * Mathf.Deg2Rad;
            Vector2 ricochetDir = new Vector2(Mathf.Cos(finalRad), Mathf.Sin(finalRad));

            ArenaDirector.Instance?.SpawnRicochetFireball(bulletPos, ricochetDir * 24f);

            _blockCooldown = 0f;
            _special = Mathf.Min(3f, _special + 0.28f);
            _stamina = Mathf.Min(MaxStamina, _stamina + 0.45f);
            AkaneEvents.RaiseSpecial(_special);
            AkaneEvents.RaiseStamina(_stamina, MaxStamina);

            if ((ChipId)AkaneSave.Data.EquippedChip == ChipId.Refleks)
                AkaneCamera.Instance?.TriggerSlowMo(0.45f, 0.30f);

            return true;
        }

        // Fluid Chained 3-Hit Combo Slash with Input Buffering so rapid taps visibly chain 1 -> 2 -> 3 back-to-back!
        public void TryKatanaSlash()
        {
            if (IsDead || _dragonSlayerRunning || _lockedByBossExecution) return;
            if (_slashCd > 0f || IsCasting)
            {
                // Buffer the rapid tap so the next combo strike fires the instant cooldown ends!
                _slashBufferTimer = 0.18f;
                return;
            }
            ExecuteKatanaSlash();
        }

        private void ExecuteKatanaSlash()
        {
            if (IsDead || _dragonSlayerRunning || IsCasting || _lockedByBossExecution) return;
            if (_stamina < SlashStaminaCost)
            {
                Rig?.SetUnderfootStamina(_stamina / MaxStamina);
                AkaneEvents.RaiseCallout(ChestCenter + Vector2.up * 0.65f, Loc.Get("call_stam"), AkaneConfig.NeonPink);
                return;
            }

            _stamina = Mathf.Max(0f, _stamina - SlashStaminaCost);
            Rig?.SetUnderfootStamina(_stamina / MaxStamina);
            AkaneEvents.RaiseStamina(_stamina, MaxStamina);

            _slashCd = 0.145f;
            _blockActiveTimer = 0f;
            Rig?.SetBlocking(false);

            var katDef = CurKatana;
            float reach = 2.30f * Mathf.Max(1f, katDef.ReachMult) * (1f + (KatanaLvl - 1) * 0.055f);
            float arcHalfDeg = Mathf.Min(108f, 70f + (katDef.ReachMult - 1f) * 55f + (KatanaLvl - 1) * 3f);

            int comboStep = Rig.TriggerKatanaSwing(); // 0 = Right-to-Left, 1 = Backhand Left-to-Right, 2 = Heavy Cross Finisher!
            float aimAng = Mathf.Atan2(AimDir.y, AimDir.x) * Mathf.Rad2Deg;

            bool flip = (comboStep == 1);
            float comboAngleOff = comboStep == 0 ? -18f : (comboStep == 1 ? 18f : 0f);
            Color slashCol = comboStep == 2 ? AkaneConfig.NeonPink : (comboStep == 1 ? AkaneConfig.HudBright : katDef.Accent);
            CombatVfx.Instance?.SpawnKatanaSlash(ChestCenter + AimDir * 0.58f, aimAng + comboAngleOff, flip, reach * (comboStep == 2 ? 0.78f : 0.60f), slashCol);
            if (comboStep == 2)
                CombatVfx.Instance?.SpawnKatanaSlash(ChestCenter + AimDir * 0.65f, aimAng - 16f, true, reach * 0.72f, AkaneConfig.NeonGold);
            AkaneAudio.Instance?.PlayKatanaSwing();
            AkaneCamera.Instance?.Punch(AimDir, 0.12f);

            int parried = ArenaDirector.Instance != null
                ? ArenaDirector.Instance.TrySliceBulletsInArc(ChestCenter, AimDir, reach * 1.2f, arcHalfDeg + 16f)
                : 0;
            if (parried > 0)
            {
                _special = Mathf.Min(3f, _special + 0.28f * parried);
                AkaneEvents.RaiseSpecial(_special);
                AkaneAudio.Instance?.PlayBulletRicochet();
                AkaneCamera.Instance?.HitStop(0.050f);
                AkaneCamera.Instance?.ZoomPunch(0.22f);
            }

            var enemies = ArenaDirector.Instance?.ActiveEnemies;
            if (enemies == null) return;
            int hitCount = 0;
            int killCount = 0;
            int dmg = 1 + katDef.ExtraDamage + (comboStep == 2 ? 1 : 0) + (KatanaLvl >= 3 ? 1 : 0);

            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                var e = enemies[i];
                if (!e.IsAlive) continue;
                Vector2 toE = e.ChestCenter - ChestCenter;
                float dist = toE.magnitude;
                if (dist > reach + e.Radius) continue;

                float deltaAng = dist < 0.85f ? 0f : Mathf.Abs(Mathf.DeltaAngle(aimAng, Mathf.Atan2(toE.y, toE.x) * Mathf.Rad2Deg));
                if (deltaAng <= arcHalfDeg)
                {
                    bool killed = e.TakeHit(dmg, AimDir, comboStep == 2, false);
                    CombatVfx.Instance?.SpawnCutLine(e.ChestCenter, aimAng + (flip ? 28f : -28f), slashCol, killed ? 1.15f : 0.82f, killed);
                    hitCount++;
                    if (killed) killCount++;
                }
            }

            if (hitCount > 0)
            {
                AkaneAudio.Instance?.PlaySlashHit();
                AkaneCamera.Instance?.HitStop(killCount >= 2 ? 0.068f : 0.045f);
                AkaneCamera.Instance?.ZoomPunch(killCount >= 2 ? 0.36f : 0.24f);
                AkaneCamera.Instance?.AddShake(killCount >= 2 ? 0.40f : 0.26f);
                AkaneCamera.Instance?.Punch(AimDir, 0.20f);
            }
        }

        // Stationary Right-Click Fireball Cast with heavy impact & upgradeable flame styles!
        public void TryCastFireball()
        {
            if (_gunCd > 0f || _ammo <= 0 || IsDead || _dragonSlayerRunning) return;
            if (_stamina < FireballStaminaCost)
            {
                AkaneEvents.RaiseCallout(ChestCenter + Vector2.up * 0.65f, Loc.Get("call_stam"), AkaneConfig.NeonGold);
                return;
            }

            _stamina = Mathf.Max(0f, _stamina - FireballStaminaCost);
            AkaneEvents.RaiseStamina(_stamina, MaxStamina);

            var gDef = CurGun;
            _ammo--;
            _ammoReloadTimer = 0f;
            _gunCd = Mathf.Max(0.18f, (gDef.ExtraAmmo >= 2 ? 0.24f : 0.34f) - (GunLvl - 1) * 0.02f);
            _castLockTimer = 0.24f;
            _vel = Vector2.zero;
            _blockActiveTimer = 0f;
            AkaneEvents.RaiseAmmo(_ammo, _maxAmmo, 0f);

            Rig.TriggerFireballCast();
            Vector2 muzzle = ChestCenter + AimDir * 0.68f;
            int style = gDef.FireStyle;
            Color castCol = gDef.Accent;

            CombatVfx.Instance?.SpawnMuzzleFlash(muzzle, AimDir, castCol);
            AkaneAudio.Instance?.PlayFireballCast();
            AkaneCamera.Instance?.Punch(-AimDir, 0.30f);
            AkaneCamera.Instance?.ZoomPunch(0.22f);
            AkaneCamera.Instance?.AddShake(0.28f);

            int fDmg = 2 + gDef.ExtraDamage + (GunLvl >= 3 ? 1 : 0);
            int fPierce = 2 + (GunLvl >= 4 ? 1 : 0) + (gDef.FireSpread == 1 ? 2 : 0);
            float fSpd = 22f + (GunLvl - 1) * 1.2f;
            int spread = Mathf.Max(1, gDef.FireSpread);
            int half = spread / 2;
            float degStep = spread >= 5 ? 10.5f : 13f;

            for (int i = -half; i <= half; i++)
            {
                Vector2 d = i == 0 ? AimDir : (Vector2)(Quaternion.Euler(0, 0, i * degStep) * AimDir);
                ArenaDirector.Instance?.SpawnPlayerFireball(muzzle, d * fSpd, fDmg, fPierce, style);
            }
        }

        public void TryDash(Vector2 moveDir)
        {
            if (_stamina < DashStaminaCost || _dashTimer > 0f || IsDead || _dragonSlayerRunning) return;
            _blockActiveTimer = 0f;
            _castLockTimer = 0f;
            Rig?.SetBlocking(false);

            _stamina = Mathf.Max(0f, _stamina - DashStaminaCost);
            Rig?.SetUnderfootStamina(_stamina / MaxStamina);
            AkaneEvents.RaiseStamina(_stamina, MaxStamina);

            _dashDir = moveDir.sqrMagnitude > 0.05f ? moveDir.normalized : AimDir;
            _dashTimer = 0.165f;
            _invulnTimer = Mathf.Max(_invulnTimer, 0.28f);
            _dashGhostTimer = 0f;

            Rig.TriggerDashSquash();
            CombatVfx.Instance?.SpawnDashBurst(Position, _dashDir, AkaneConfig.NeonCyan);
            AkaneAudio.Instance?.PlayDash();
            AkaneCamera.Instance?.Punch(_dashDir, 0.15f);
        }

        // [Q] HILAL KESIGI (1 Bar)
        public void TryDragonSlash()
        {
            if (_special < 1f || IsDead || _dragonSlayerRunning) return;
            _special -= 1f;
            _blockActiveTimer = 0f;
            _castLockTimer = 0f;
            AkaneEvents.RaiseSpecial(_special);

            Vector2 start = Position;
            Vector2 dir = AimDir;
            Vector2 end = start + dir * 9.0f;
            end.x = Mathf.Clamp(end.x, -AkaneConfig.ArenaHalfW + 0.7f, AkaneConfig.ArenaHalfW - 0.7f);
            end.y = Mathf.Clamp(end.y, -AkaneConfig.ArenaHalfH + 0.7f, AkaneConfig.ArenaHalfH - 0.7f);
            end = AkaneConfig.ResolveObstacles(end, 0.45f);

            _invulnTimer = 0.48f;
            transform.position = new Vector3(end.x, end.y, 0f);
            Rig.TriggerLungeAnim();

            CombatVfx.Instance?.SpawnDragonBeam(start + Vector2.up * 0.55f, end + Vector2.up * 0.55f, AkaneConfig.NeonPink);
            for (int g = 0; g < 6; g++)
                CombatVfx.Instance?.SpawnAfterimage(Vector2.Lerp(start, end, g / 5f), AkaneConfig.NeonPink);

            AkaneAudio.Instance?.PlayDragonSlash();
            AkaneCamera.Instance?.HitStop(0.075f);
            AkaneCamera.Instance?.ZoomPunch(0.42f);
            AkaneCamera.Instance?.AddShake(0.55f);
            AkaneCamera.Instance?.Flash(AkaneConfig.NeonPink, 0.25f, 0.26f);

            var enemies = ArenaDirector.Instance?.ActiveEnemies;
            if (enemies == null) return;
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                var e = enemies[i];
                if (!e.IsAlive) continue;
                if (DistToSegment(e.Position, start, end) <= 2.0f + e.Radius)
                {
                    CombatVfx.Instance?.SpawnCutLine(e.ChestCenter, ang, AkaneConfig.NeonPink, 1.35f, true);
                    e.TakeHit(5, dir, true, true);
                }
            }
        }

        // [R] KIZIL KIYAMET (3 Bars Ultimate)
        public void TryDragonSlayer()
        {
            if (_special < 2.99f || IsDead || _dragonSlayerRunning) return;
            _special = 0f;
            _blockActiveTimer = 0f;
            _castLockTimer = 0f;
            Rig?.SetBlocking(false);
            AkaneEvents.RaiseSpecial(_special);
            StartCoroutine(DragonSlayerSequence());
        }

        private IEnumerator DragonSlayerSequence()
        {
            _dragonSlayerRunning = true;
            _invulnTimer = 1.6f;

            Time.timeScale = 0.06f;
            ArenaBackdropRig.Instance?.SetDragonSilhouette(1f);
            AkaneAudio.Instance?.PlayDragonSlayer();

            Vector2 center = Position;
            for (int s = 0; s < 14; s++)
            {
                while (AkaneGameManager.Instance != null && AkaneGameManager.Instance.State == GameState.Paused)
                    yield return null;
                if (AkaneGameManager.Instance != null && AkaneGameManager.Instance.State == GameState.Playing)
                    Time.timeScale = 0.06f;

                Vector2 a = center + new Vector2(Random.Range(-11f, 11f), Random.Range(-6.5f, 6.5f));
                Vector2 dir = Random.insideUnitCircle.normalized;
                CombatVfx.Instance?.SpawnDragonBeam(a - dir * 9f, a + dir * 9f, s % 2 == 0 ? AkaneConfig.NeonGold : AkaneConfig.NeonPink);
                AkaneCamera.Instance?.AddShake(0.24f);
                yield return new WaitForSecondsRealtime(0.042f);
            }

            yield return new WaitForSecondsRealtime(0.14f);
            while (AkaneGameManager.Instance != null && AkaneGameManager.Instance.State == GameState.Paused)
                yield return null;

            if (AkaneGameManager.Instance == null || AkaneGameManager.Instance.State == GameState.Playing)
                Time.timeScale = 1f;
            ArenaBackdropRig.Instance?.SetDragonSilhouette(0f);
            AkaneCamera.Instance?.Flash(AkaneConfig.NeonPink, 0.30f, 0.30f);
            AkaneCamera.Instance?.AddShake(0.75f);
            ArenaDirector.Instance?.ClearAllEnemyBullets();

            var enemies = ArenaDirector.Instance?.ActiveEnemies;
            if (enemies != null)
            {
                for (int i = enemies.Count - 1; i >= 0; i--)
                {
                    var e = enemies[i];
                    if (e != null && e.IsAlive)
                    {
                        CombatVfx.Instance?.SpawnCutLine(e.ChestCenter, Random.Range(0f, 180f), AkaneConfig.NeonPink, 1.45f, true);
                        e.TakeHit(e.IsBoss ? 6 : 99, (e.Position - Position).normalized, true, true);
                    }
                }
            }

            _dragonSlayerRunning = false;
        }

        // Unavoidable Sekiro-style Boss Counter-Parry Execution!
        // Player CANNOT dash, block, or escape once they greedily strike a Guarded Boss!
        public void BeginBossExecutionLock()
        {
            if (IsDead) return;
            StopAllCoroutines();
            _dragonSlayerRunning = false;
            _lockedByBossExecution = true;
            _dashTimer = 0f;
            _blockActiveTimer = 0f;
            _castLockTimer = 0f;
            _vel = Vector2.zero;
            Rig?.SetBlocking(false);
            Rig?.SetStaggered(true);
            Rig?.FlashWhite(0.26f);
        }

        public void FinishBossExecutionDeath(YakuzaEnemy boss)
        {
            _lockedByBossExecution = false;
            if (IsDead) return;

            _hp = 0;
            _invulnTimer = 0f;
            _blockActiveTimer = 0f;
            _castLockTimer = 0f;
            Rig?.SetBlocking(false);
            Rig?.SetStaggered(false);

            Vector2 hitDir = boss != null ? (Position - boss.Position).normalized : Vector2.right;
            AkaneAudio.Instance?.PlayHeroDeath();
            AkaneCamera.Instance?.AddShake(0.95f);
            AkaneCamera.Instance?.Flash(AkaneConfig.BloodRed, 0.42f, 0.40f);
            CombatVfx.Instance?.SpawnBloodExplosion(Position, hitDir, 1.65f);
            CombatVfx.Instance?.StampFloorBlood(Position, hitDir, 1.6f);

            if (Rig != null && Rig.AnimSet.Death != null)
                CombatVfx.Instance?.SpawnDeathAnim(Rig.AnimSet.Death, Position, Rig.FacingLeft, Rig.BaseScale, Rig.BaseTint);
            if (Rig?.BodySr != null) Rig.BodySr.enabled = false;

            AkaneEvents.RaiseVitality(0, _maxHp);
            AkaneGameManager.Instance?.OnPlayerKilled();
        }

        public void TakeDamage(Vector2 hitDir, YakuzaEnemy meleeAttacker = null)
        {
            if (_lockedByBossExecution) return;
            if (meleeAttacker != null && TryBlockMelee(meleeAttacker, hitDir)) return;
            if (_invulnTimer > 0f || IsDead || _dragonSlayerRunning) return;

            _hp--;
            _invulnTimer = 1.05f;
            _blockActiveTimer = 0f;
            _castLockTimer = 0f;
            Rig?.SetBlocking(false);

            Rig.FlashWhite(0.20f);
            AkaneAudio.Instance?.PlayHeroDeath();
            AkaneCamera.Instance?.HitStop(0.08f);
            AkaneCamera.Instance?.AddShake(0.70f);
            AkaneCamera.Instance?.Flash(AkaneConfig.BloodRed, 0.32f, 0.34f);
            CombatVfx.Instance?.SpawnBloodExplosion(Position, hitDir, 1.1f);

            AkaneEvents.RaiseVitality(_hp, _maxHp);
            if (_hp <= 0)
            {
                if (Rig != null && Rig.AnimSet.Death != null)
                    CombatVfx.Instance?.SpawnDeathAnim(Rig.AnimSet.Death, Position, Rig.FacingLeft, Rig.BaseScale, Rig.BaseTint);
                if (Rig?.BodySr != null) Rig.BodySr.enabled = false;
                AkaneGameManager.Instance?.OnPlayerKilled();
            }
        }

        private static float DistToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float lSq = ab.sqrMagnitude;
            if (lSq < 0.0001f) return Vector2.Distance(p, a);
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lSq);
            return Vector2.Distance(p, a + ab * t);
        }
    }
}
