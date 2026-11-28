using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace NocturneBlade
{
    // Moody dim-amber 2.5D camera (ZERO harsh white bloom!) + cinematic live loading-screen framing!
    public class NocturneCamera : MonoBehaviour
    {
        public static NocturneCamera Instance { get; private set; }

        private Camera _cam;
        private Vector3 _smoothPos = new Vector3(0, 0, -10);
        private Vector2 _punch;
        private float _trauma;
        private float _zoomPunch;
        private float _hitstop;
        private float _slowMoTimer;
        private float _slowMoScale = 1f;
        private bool _cinematicLoadingView;

        private SpriteRenderer _flashSr;
        private Bloom _bloom;
        private ChromaticAberration _chrom;
        private float _aberration;

        public void SetCinematicLoadingView(bool active) => _cinematicLoadingView = active;

        public void Initialize(Camera cam)
        {
            Instance = this;
            _cam = cam;
            _cam.orthographic = true;
            _cam.orthographicSize = NocturneConfig.CameraOrtho;
            _cam.backgroundColor = new Color(0.02f, 0.016f, 0.022f, 1f);
            _cam.transform.position = _smoothPos;

            var camData = cam.GetComponent<UniversalAdditionalCameraData>() ?? cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;

            var volGo = new GameObject("NocturnePostVolume");
            volGo.transform.SetParent(transform, false);
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.priority = 100f;
            var prof = ScriptableObject.CreateInstance<VolumeProfile>();

            // Deep Midnight Paris 2121 Noir Post-Processing (ZERO harsh white glare, moody night contrast!)
            _bloom = prof.Add<Bloom>(true);
            _bloom.threshold.Override(1.68f);
            _bloom.intensity.Override(0.18f);
            _bloom.scatter.Override(0.42f);
            _bloom.tint.Override(new Color(0.72f, 0.56f, 0.96f, 1f));

            var colorAdj = prof.Add<ColorAdjustments>(true);
            colorAdj.postExposure.Override(-0.34f);
            colorAdj.contrast.Override(14f);
            colorAdj.colorFilter.Override(new Color(0.82f, 0.85f, 0.96f, 1f));

            var vig = prof.Add<Vignette>(true);
            vig.color.Override(new Color(0.01f, 0.008f, 0.022f, 1f));
            vig.intensity.Override(0.48f);
            vig.smoothness.Override(0.54f);

            _chrom = prof.Add<ChromaticAberration>(true);
            _chrom.intensity.Override(0f);
            vol.profile = prof;

            var fGo = new GameObject("FlashOverlay");
            fGo.transform.SetParent(_cam.transform, false);
            fGo.transform.localPosition = new Vector3(0, 0, 2f);
            fGo.transform.localScale = new Vector3(80f, 80f, 1f);
            _flashSr = fGo.AddComponent<SpriteRenderer>();
            _flashSr.sprite = CyberArt.RectSolid;
            _flashSr.material = CyberArt.DefaultMat;
            _flashSr.color = new Color(1, 1, 1, 0);
            _flashSr.sortingOrder = 500;

            ApplyQuality();
            NocturneEvents.OnSettingsChanged += ApplyQuality;
        }

        private void OnDestroy() => NocturneEvents.OnSettingsChanged -= ApplyQuality;

        public void ApplyQuality()
        {
            if (_bloom != null) _bloom.active = !NocturneSave.Data.Settings.LowQuality;
        }

        public void AddShake(float amt)
        {
            if (!NocturneSave.Data.Settings.ScreenShake) return;
            _trauma = Mathf.Clamp01(_trauma + amt);
        }

        public void Punch(Vector2 dir, float strength)
        {
            if (!NocturneSave.Data.Settings.ScreenShake || dir.sqrMagnitude < 0.001f) return;
            _punch = Vector2.ClampMagnitude(_punch + dir.normalized * strength, 0.48f);
        }

        public void ZoomPunch(float amount)
        {
            if (!NocturneSave.Data.Settings.ScreenShake) return;
            _zoomPunch = Mathf.Clamp(_zoomPunch + amount, 0f, 0.55f);
        }

        public void HitStop(float sec)
        {
            if (NocturneBladeManager.Instance != null && NocturneBladeManager.Instance.State == GameState.Playing)
                _hitstop = Mathf.Max(_hitstop, Mathf.Min(sec, 0.090f));
        }

        public void TriggerSlowMo(float scale, float dur)
        {
            _slowMoScale = Mathf.Clamp(scale, 0.15f, 0.8f);
            _slowMoTimer = Mathf.Max(_slowMoTimer, dur);
        }

        // Low-key warm flash (never blinding white!)
        public void Flash(Color col, float dur = 0.24f, float alpha = 0.24f)
        {
            if (_flashSr == null) return;
            if (col.r > 0.88f && col.g > 0.88f && col.b > 0.88f) col = NocturneConfig.NeonGold;
            _aberration = Mathf.Max(_aberration, 0.36f);
            _flashSr.DOKill(false);
            _flashSr.color = new Color(col.r, col.g, col.b, Mathf.Min(alpha, 0.28f));
            _flashSr.DOFade(0f, dur).SetEase(Ease.OutCubic).SetUpdate(true);
        }

        private void LateUpdate()
        {
            if (_cam == null) return;
            float udt = Time.unscaledDeltaTime;

            float aspect = Mathf.Max(0.55f, _cam.aspect);
            float baseOrtho = aspect < 1.35f ? NocturneConfig.CameraOrtho * (1.35f / aspect) : NocturneConfig.CameraOrtho;
            if (_cinematicLoadingView) baseOrtho = 5.6f; // Clean close-up of our hero during mini opening scene!

            _zoomPunch = Mathf.Lerp(_zoomPunch, 0f, 1f - Mathf.Exp(-14f * udt));
            float targetOrtho = Mathf.Clamp(baseOrtho - _zoomPunch, 5.2f, 9.4f);
            _cam.orthographicSize = Mathf.Lerp(_cam.orthographicSize, targetOrtho, 1f - Mathf.Exp(-8f * udt));

            if (NocturneBladeManager.Instance != null && NocturneBladeManager.Instance.State == GameState.Playing
                && (NocturnePlayer.Instance == null || !NocturnePlayer.Instance.IsDragonSlayerActive))
            {
                if (_hitstop > 0f) { _hitstop -= udt; Time.timeScale = 0.04f; }
                else if (_slowMoTimer > 0f) { _slowMoTimer -= udt; Time.timeScale = _slowMoScale; }
                else if (!Mathf.Approximately(Time.timeScale, 1f))
                    Time.timeScale = Mathf.MoveTowards(Time.timeScale, 1f, udt * 9f);
            }

            if (_aberration > 0.001f && _chrom != null)
            {
                _aberration = Mathf.MoveTowards(_aberration, 0f, udt * 3.2f);
                _chrom.intensity.Override(_aberration);
            }

            Vector3 goal = new Vector3(0f, 0.6f, -10f);
            if (_cinematicLoadingView && NocturnePlayer.Instance != null)
            {
                // Slow cinematic tracking pan across our Fire Warrior standing under warm amber streetlamps!
                Vector2 p = NocturnePlayer.Instance.Position;
                float panX = Mathf.Sin(Time.unscaledTime * 0.45f) * 1.4f;
                goal = new Vector3(p.x + panX, p.y + 0.55f, -10f);
            }
            else if (NocturnePlayer.Instance != null && NocturneBladeManager.Instance != null && NocturneBladeManager.Instance.State == GameState.Playing)
            {
                Vector2 p = NocturnePlayer.Instance.Position;
                Vector2 look = (NocturnePlayer.Instance.AimWorldPos - p) * 0.14f;
                look = Vector2.ClampMagnitude(look, 2.2f);
                // 2.5D Beat-'em-Up Camera: tracks hero smoothly across the boulevard X while keeping Paris skyline & crowd framed on top!
                float halfViewH = _cam.orthographicSize;
                float halfViewW = halfViewH * aspect;
                float maxX = Mathf.Max(1f, NocturneConfig.ArenaHalfW + 1.6f - halfViewW);
                float camX = Mathf.Clamp(p.x + look.x, -maxX, maxX);
                float camY = Mathf.Clamp(1.05f + p.y * 0.38f, -1.1f, 3.0f);
                goal = new Vector3(camX, camY, -10f);
            }
            _smoothPos = Vector3.Lerp(_smoothPos, goal, 1f - Mathf.Exp(-7.5f * udt));

            _punch = Vector2.Lerp(_punch, Vector2.zero, 1f - Mathf.Exp(-20f * udt));
            Vector3 shake = new Vector3(_punch.x, _punch.y, 0f);
            if (_trauma > 0f)
            {
                float s = _trauma * _trauma;
                float t = Time.unscaledTime * 52f;
                shake.x += (Mathf.PerlinNoise(t, 1.1f) * 2f - 1f) * 0.44f * s;
                shake.y += (Mathf.PerlinNoise(5.3f, t) * 2f - 1f) * 0.44f * s;
                _trauma = Mathf.Max(0f, _trauma - udt * 2.8f);
            }
            _cam.transform.position = _smoothPos + shake;
        }
    }
}
