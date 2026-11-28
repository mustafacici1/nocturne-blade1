using DG.Tweening;
using UnityEngine;

namespace NocturneBlade
{
    // Expressive, Juicy 2.5D Pixel-Art Animator:
    // - Living breathing idle rhythm + ambient Fire-Sword embers for Hero
    // - Snappy turn squash & boot dust puffs
    // - Coiled attack anticipation + blade glint + directional step-in weight shift
    // - Stagger wobble, clean warm-crimson hit recoil (NO blinding white!), & Tank overhead HP bar!
    public class ArticulatedCharacter : MonoBehaviour
    {
        public Transform RootRig { get; private set; }
        public Transform Torso { get; private set; }
        public SpriteRenderer BodySr { get; private set; }
        public SpriteRenderer TelegraphSr { get; private set; }
        public bool EmitSwordEmbers { get; set; }

        public bool FacingLeft => _facingLeft;
        public SpriteAnimSet AnimSet => _anims;
        public Color BaseTint => _baseTint;
        public float BaseScale => _baseScale;

        private Transform _tf;
        private SpriteAnimSet _anims;
        private bool _usingSpriteSheet;
        private Color _baseTint = Color.white;
        private float _baseScale = 1f;
        private bool _facingLeft;
        private bool _isTelegraphing;
        private bool _isStaggered;
        private bool _isExhausted;
        private float _jumpHeight;

        private Sprite[] _curClip;
        private float _animTime;
        private float _animFps = 10f;
        private bool _animLoop = true;
        private float _lockTimer;
        private int _comboIdx;
        private float _comboResetTimer;
        private bool _isBlocking;
        private float _breathPhase;
        private float _leanAngle;
        private float _scalePunchTimer;
        private int _lastSortOrder = int.MinValue;
        private float _lastAlpha = 1f;

        // Clean mini overhead HP bar for heavy multi-HP armored Tanks
        private Transform _hpBarRoot;
        private Transform _hpBarFill;

        // Clean mini underfoot Stamina bar for Hero (hidden when full, appears on spend, turns crimson when low!)
        private Transform _stamBarRoot;
        private Transform _stamBarFill;
        private SpriteRenderer _stamFillSr;
        private SpriteRenderer _blockBadgeSr;

        public void BuildSpriteRig(
            SpriteAnimSet anims,
            Color tint,
            float scale,
            Color auraColor,
            int baseOrder = 40)
        {
            _tf = transform;
            _anims = anims;
            _baseTint = tint;
            _baseScale = scale;
            _usingSpriteSheet = anims.IsValid;
            _lastAlpha = 1f;
            _breathPhase = Random.Range(0f, Mathf.PI * 2f);

            // Grounded crisp contact shadow beneath feet
            CreatePart("Shadow", _tf, CyberArt.ShadowOval, new Color(1f, 1f, 1f, 0.90f), 2, new Vector3(0, -0.04f, 0), new Vector3(1.18f * scale, 0.44f * scale, 1f));

            var rigGo = new GameObject("Rig");
            rigGo.transform.SetParent(_tf, false);
            RootRig = rigGo.transform;
            RootRig.localScale = Vector3.one * scale;
            Torso = RootRig;

            Sprite startSp = _usingSpriteSheet ? anims.Idle[0] : CyberArt.RectOutlined;
            BodySr = CreatePart("SpriteBody", RootRig, startSp, tint, baseOrder, Vector3.zero, _usingSpriteSheet ? Vector3.one : new Vector3(0.55f, 0.9f, 1f));

            // Subtle warm ground shadow/ring ONLY when explicitly requested (e.g. Hero/Bosses)
            if (auraColor.a > 0.05f)
            {
                CreatePart("GroundAura", RootRig, CyberArt.CircleSoft, new Color(auraColor.r, auraColor.g, auraColor.b, 0.16f), 3, new Vector3(0, 0.04f, 0), new Vector3(1.30f, 0.50f, 1f), true);
            }

            TelegraphSr = CreatePart("Telegraph", RootRig, CyberArt.IconExclaim, new Color(0.95f, 0.58f, 0.14f, 0.95f), 240, new Vector3(0, 1.92f, 0), Vector3.one * 0.36f, true);
            TelegraphSr.enabled = false;

            if (_usingSpriteSheet) PlayClip(anims.Idle, 10f, true, 0f);
        }

        public void SetOverheadHp(float norm)
        {
            if (norm >= 0.999f || norm <= 0f)
            {
                if (_hpBarRoot != null) _hpBarRoot.gameObject.SetActive(false);
                return;
            }
            if (_hpBarRoot == null)
            {
                var bgGo = new GameObject("MiniHpBg");
                bgGo.transform.SetParent(_tf, false);
                bgGo.transform.localPosition = new Vector3(0f, 1.78f * _baseScale, 0f);
                var bgSr = bgGo.AddComponent<SpriteRenderer>();
                bgSr.sprite = CyberArt.RectSolid;
                bgSr.material = CyberArt.DefaultMat;
                bgSr.color = new Color(0.06f, 0.04f, 0.05f, 0.88f);
                bgSr.sortingOrder = 235;
                bgGo.transform.localScale = new Vector3(1.05f, 0.13f, 1f);
                _hpBarRoot = bgGo.transform;

                var fGo = new GameObject("MiniHpFill");
                fGo.transform.SetParent(_hpBarRoot, false);
                fGo.transform.localPosition = new Vector3(-0.46f, 0f, 0f);
                var fSr = fGo.AddComponent<SpriteRenderer>();
                fSr.sprite = CyberArt.RectSolid;
                fSr.material = CyberArt.DefaultMat;
                fSr.color = new Color(0.92f, 0.36f, 0.14f, 1f);
                fSr.sortingOrder = 236;
                _hpBarFill = fGo.transform;
            }
            _hpBarRoot.gameObject.SetActive(true);
            float w = Mathf.Clamp01(norm) * 0.92f;
            _hpBarFill.localScale = new Vector3(w, 0.66f, 1f);
            _hpBarFill.localPosition = new Vector3(-0.46f + w * 0.5f, 0f, 0f);
        }

        // Small underfoot Stamina Bar below hero's feet: hidden when full, turns vivid RED when low!
        public void SetUnderfootStamina(float norm)
        {
            if (norm >= 0.992f)
            {
                if (_stamBarRoot != null && _stamBarRoot.gameObject.activeSelf)
                    _stamBarRoot.gameObject.SetActive(false);
                return;
            }
            if (_stamBarRoot == null)
            {
                var bgGo = new GameObject("UnderfootStamBg");
                bgGo.transform.SetParent(_tf, false);
                bgGo.transform.localPosition = new Vector3(0f, -0.26f, 0f);
                var bgSr = bgGo.AddComponent<SpriteRenderer>();
                bgSr.sprite = CyberArt.RectSolid;
                bgSr.material = CyberArt.DefaultMat;
                bgSr.color = new Color(0.05f, 0.04f, 0.09f, 0.88f);
                bgSr.sortingOrder = 235;
                bgGo.transform.localScale = new Vector3(0.96f, 0.11f, 1f);
                _stamBarRoot = bgGo.transform;

                var fGo = new GameObject("UnderfootStamFill");
                fGo.transform.SetParent(_stamBarRoot, false);
                _stamFillSr = fGo.AddComponent<SpriteRenderer>();
                _stamFillSr.sprite = CyberArt.RectSolid;
                _stamFillSr.material = CyberArt.DefaultMat;
                _stamFillSr.color = NocturneConfig.HudBright;
                _stamFillSr.sortingOrder = 236;
                _stamBarFill = fGo.transform;
            }

            if (!_stamBarRoot.gameObject.activeSelf) _stamBarRoot.gameObject.SetActive(true);
            float n = Mathf.Clamp01(norm);
            float w = n * 0.92f;
            _stamBarFill.localScale = new Vector3(w, 0.66f, 1f);
            _stamBarFill.localPosition = new Vector3(-0.46f + w * 0.5f, 0f, 0f);
            if (_stamFillSr != null)
                _stamFillSr.color = n <= 0.38f ? NocturneConfig.NeonPink : NocturneConfig.HudBright;
        }

        private static SpriteRenderer CreatePart(string n, Transform p, Sprite s, Color c, int order, Vector3 pos, Vector3 scale, bool additive = false)
        {
            var go = new GameObject(n);
            go.transform.SetParent(p, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = s;
            sr.material = additive ? CyberArt.AdditiveMat : CyberArt.DefaultMat;
            sr.color = c;
            sr.sortingOrder = order;
            return sr;
        }

        private void PlayClip(Sprite[] clip, float fps, bool loop, float lockDur, bool forceRestart = false)
        {
            if (!_usingSpriteSheet || clip == null || clip.Length == 0) return;
            if (!forceRestart && _curClip == clip && loop && _lockTimer <= 0f) return;
            _curClip = clip;
            _animFps = fps;
            _animLoop = loop;
            _animTime = 0f;
            if (lockDur > 0f) _lockTimer = lockDur;
            if (BodySr != null) BodySr.sprite = clip[0];
        }

        public void SetStaggered(bool staggered) => _isStaggered = staggered;

        public void SetExhausted(bool exhausted)
        {
            _isExhausted = exhausted;
            if (BodySr != null)
                BodySr.color = exhausted ? Color.Lerp(_baseTint, NocturneConfig.AcidGreen, 0.35f) : _baseTint;
        }

        public void SetJumpHeight(float h)
        {
            _jumpHeight = Mathf.Max(0f, h);
            if (RootRig != null) RootRig.localPosition = new Vector3(0f, _jumpHeight, 0f);
        }

        // Mobile-friendly Block stance: brief guard pose + subtle shield badge so player can keep running while blocking!
        public void SetBlocking(bool blocking)
        {
            _isBlocking = blocking;
            if (blocking)
            {
                if (_usingSpriteSheet && _anims.Block != null && _anims.Block.Length > 0)
                    PlayClip(_anims.Block, 22f, false, 0.18f, true);
                TriggerPunchScale(new Vector3(0.08f, -0.08f, 0f), 0.12f);

                if (_blockBadgeSr == null && RootRig != null)
                {
                    _blockBadgeSr = CreatePart("BlockShieldIcon", RootRig, CyberArt.IconShield,
                        new Color(0.85f, 0.72f, 1f, 0.85f), 238, new Vector3(0f, 1.55f, 0f), Vector3.one * 0.34f, false);
                }
                if (_blockBadgeSr != null) _blockBadgeSr.enabled = true;
            }
            else
            {
                if (_blockBadgeSr != null) _blockBadgeSr.enabled = false;
                if (_lockTimer > 0f && _curClip == _anims.Block) _lockTimer = 0f;
            }
        }

        public void TriggerBlockImpactRecoil()
        {
            TriggerPunchScale(new Vector3(-0.20f, 0.20f, 0f), 0.15f);
            CombatVfx.Instance?.SpawnFootDust(_tf.position, _facingLeft ? Vector2.left : Vector2.right);
        }

        private void TriggerPunchScale(Vector3 punch, float dur)
        {
            _scalePunchTimer = dur + 0.04f;
            RootRig.DOKill(false);
            RootRig.localScale = Vector3.one * _baseScale;
            RootRig.DOPunchScale(punch * _baseScale, dur, 6, 0.78f);
        }

        public void UpdateAnimation(Vector2 velocity, Vector2 aimDir, float dt)
        {
            float spdSq = velocity.sqrMagnitude;
            float spd = spdSq > 0.0001f ? Mathf.Sqrt(spdSq) : 0f;
            if (_scalePunchTimer > 0f) _scalePunchTimer -= dt;

            // Pure 2.5D Beat-'em-Up Facing (Streets of Rage style):
            // Characters always face crisp Left/Right with smooth hysteresis so stepping up/down in depth NEVER jitters!
            bool inCombatAction = _lockTimer > 0f || _isBlocking;
            float lookX = (!inCombatAction && Mathf.Abs(velocity.x) > 0.25f)
                ? velocity.x
                : (aimDir.sqrMagnitude > 0.001f ? aimDir.x : 0f);
            if (Mathf.Abs(lookX) > 0.16f)
                _facingLeft = lookX < 0f;

            if (_comboResetTimer > 0f)
            {
                _comboResetTimer -= dt;
                if (_comboResetTimer <= 0f) _comboIdx = 0;
            }

            // Crisp upright 2.5D beat-'em-up posture (zero awkward wobble — subtle lean only on stagger/telegraph!)
            float targetLean = 0f;
            if (_isStaggered)
                targetLean = (_facingLeft ? -14f : 14f) + Mathf.Sin(Time.time * 42f) * 6f;
            else if (_isTelegraphing)
                targetLean = _facingLeft ? -11f : 11f;

            _leanAngle = Mathf.Lerp(_leanAngle, targetLean, 1f - Mathf.Exp(-18f * dt));
            RootRig.localRotation = Quaternion.Euler(0f, 0f, _leanAngle);
            if (RootRig != null) RootRig.localPosition = new Vector3(0f, _jumpHeight, 0f);

            // Clean steady scale
            if (_scalePunchTimer <= 0f)
            {
                float t = Time.time * (_isExhausted ? 7.5f : 4.0f) + _breathPhase;
                if (_isExhausted)
                {
                    float pant = Mathf.Sin(t) * 0.06f;
                    RootRig.localScale = new Vector3(_baseScale * (1.10f - pant), _baseScale * (0.82f + pant), 1f);
                }
                else if (_isTelegraphing)
                {
                    RootRig.localScale = Vector3.Lerp(RootRig.localScale, new Vector3(_baseScale * 1.08f, _baseScale * 0.90f, 1f), 1f - Mathf.Exp(-14f * dt));
                }
                else
                {
                    RootRig.localScale = Vector3.Lerp(RootRig.localScale, Vector3.one * _baseScale, 1f - Mathf.Exp(-18f * dt));
                }
            }

            if (!_usingSpriteSheet) return;

            if (BodySr != null)
            {
                BodySr.flipX = _facingLeft;
                // High-precision 2.5D Y-depth sorting so foreground fighters cleanly overlap background fighters!
                int yOrder = Mathf.Clamp(100 - Mathf.RoundToInt(_tf.position.y * 6f), 20, 210);
                if (yOrder != _lastSortOrder)
                {
                    _lastSortOrder = yOrder;
                    BodySr.sortingOrder = yOrder;
                }
            }

            if (_lockTimer > 0f)
            {
                _lockTimer -= dt;
            }
            else
            {
                if (spd > 0.35f && _anims.Run != null && _anims.Run.Length > 0)
                    PlayClip(_anims.Run, Mathf.Clamp(spd * 1.85f, 11f, 17f), true, 0f);
                else if (!_isBlocking && _anims.Idle != null && _anims.Idle.Length > 0)
                    PlayClip(_anims.Idle, 10f, true, 0f);
            }

            if (_curClip != null && _curClip.Length > 0 && BodySr != null)
            {
                _animTime += dt * _animFps;
                int frame = _animLoop
                    ? (Mathf.FloorToInt(_animTime) % _curClip.Length)
                    : Mathf.Clamp(Mathf.FloorToInt(_animTime), 0, _curClip.Length - 1);
                Sprite targetSp = _curClip[frame];
                if (BodySr.sprite != targetSp) BodySr.sprite = targetSp;
            }
        }

        public int TriggerKatanaSwing()
        {
            SetBlocking(false);
            int step = _comboIdx;
            _comboIdx = (_comboIdx + 1) % 3;
            _comboResetTimer = 0.72f;

            if (_usingSpriteSheet)
            {
                Sprite[] atk = step == 0 ? _anims.Attack1
                    : (step == 1 && _anims.Attack2 != null ? _anims.Attack2
                    : (_anims.Attack3 != null ? _anims.Attack3 : _anims.Attack1));
                PlayClip(atk, step == 2 ? 21f : 25f, false, step == 2 ? 0.22f : 0.17f, true);
            }

            // Expressive directional weight-shift & snap per combo step!
            Vector3 punch = step == 0 ? new Vector3(0.24f, -0.15f, 0f)
                : (step == 1 ? new Vector3(-0.20f, 0.17f, 0f) : new Vector3(0.32f, -0.24f, 0f));
            TriggerPunchScale(punch, 0.15f);
            return step;
        }

        public void TriggerLungeAnim()
        {
            SetBlocking(false);
            if (_usingSpriteSheet && _anims.Lunge != null)
                PlayClip(_anims.Lunge, 22f, false, 0.24f, true);
            else if (_usingSpriteSheet && _anims.Attack2 != null)
                PlayClip(_anims.Attack2, 22f, false, 0.22f, true);
            else
                TriggerKatanaSwing();

            TriggerPunchScale(new Vector3(0.30f, -0.18f, 0f), 0.16f);
            CombatVfx.Instance?.SpawnFootDust(_tf.position, _facingLeft ? Vector2.left : Vector2.right);
        }

        public void TriggerFireballCast()
        {
            SetBlocking(false);
            if (_usingSpriteSheet && _anims.Cast != null && _anims.Cast.Length > 0)
                PlayClip(_anims.Cast, 24f, false, 0.24f, true);
            else if (_usingSpriteSheet && _anims.Attack2 != null)
                PlayClip(_anims.Attack2, 20f, false, 0.22f, true);

            TriggerPunchScale(new Vector3(-0.22f, 0.18f, 0f), 0.16f);
        }

        public void TriggerDashSquash()
        {
            if (_usingSpriteSheet && _anims.Dash != null && _anims.Dash.Length > 0)
                PlayClip(_anims.Dash, 26f, false, 0.18f, true);

            TriggerPunchScale(new Vector3(0.32f, -0.22f, 0f), 0.17f);
            CombatVfx.Instance?.SpawnFootDust(_tf.position, _facingLeft ? Vector2.left : Vector2.right);
        }

        public void FlashWhite(float dur = 0.14f)
        {
            if (BodySr == null) return;
            if (_usingSpriteSheet && _anims.Hit != null && _anims.Hit.Length > 0)
                PlayClip(_anims.Hit, 18f, false, Mathf.Min(0.18f, dur), true);
            BodySr.DOKill(false);
            // Warm crimson-amber hit flash (visceral impact WITHOUT blinding white glare!)
            BodySr.color = new Color(1.18f, 0.42f, 0.26f, 1f);
            BodySr.DOColor(_baseTint, dur);

            TriggerPunchScale(new Vector3(-0.24f, 0.20f, 0f), 0.14f);
        }

        public void SetTelegraph(bool active)
        {
            _isTelegraphing = active;
            if (active)
                CombatVfx.Instance?.SpawnAmberGlint((Vector2)_tf.position + new Vector2(_facingLeft ? -0.35f : 0.35f, 0.85f * _baseScale));

            if (TelegraphSr == null) return;
            TelegraphSr.enabled = active;
            if (active)
            {
                TelegraphSr.transform.DOKill(false);
                TelegraphSr.transform.localScale = Vector3.zero;
                TelegraphSr.transform.DOScale(Vector3.one * 0.38f, 0.12f).SetEase(Ease.OutBack);
            }
        }

        public void SetBladeColor(Color c) { }

        public void SetAlpha(float a)
        {
            if (BodySr == null || Mathf.Abs(_lastAlpha - a) < 0.005f) return;
            _lastAlpha = a;
            Color c = BodySr.color;
            c.a = a;
            BodySr.color = c;
        }
    }
}
