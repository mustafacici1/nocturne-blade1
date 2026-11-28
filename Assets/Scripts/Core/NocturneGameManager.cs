using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NocturneBlade
{
    public class NocturneBladeManager : MonoBehaviour
    {
        public static NocturneBladeManager Instance { get; private set; }

        public GameState State { get; private set; } = GameState.Menu;
        public int Kills { get; private set; }
        public int Combo { get; private set; }
        public int MaxComboRun { get; private set; }
        public int RunGold { get; private set; }
        public bool NewBestAchieved { get; private set; }

        public int RevivesUsedThisRun { get; private set; }
        public bool AdReviveUsedThisRun { get; private set; }
        public int GoldReviveCost => RevivesUsedThisRun == 0 ? 50 : 120;
        public bool CanReviveWithGold => RevivesUsedThisRun < 2 && NocturneSave.Data.Gold >= GoldReviveCost;
        public bool CanReviveWithAd => !AdReviveUsedThisRun && RevivesUsedThisRun < 2;

        private float _comboTimer;
        private bool _introShownOnce;

        public void Initialize()
        {
            Instance = this;
            DOTween.SetTweensCapacity(500, 100);
            QualitySettings.vSyncCount = 0;
            int refresh = Mathf.Clamp(Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value), 60, 144);
            Application.targetFrameRate = refresh;
            Physics2D.gravity = Vector2.zero;
#if UNITY_EDITOR
            if (GetComponent<StoreScreenshotHelper>() == null) gameObject.AddComponent<StoreScreenshotHelper>();
#endif
            EnterMenuImmediate();
        }

        public void EnterMenu()
        {
            if (NocturneMenus.Instance != null)
            {
                NocturneMenus.Instance.ShowTransitionLoading(Loc.Get("load_menu"), EnterMenuImmediate);
                return;
            }
            EnterMenuImmediate();
        }

        public void StartRun()
        {
            // Gentle anti-fatigue interstitial ONLY between full restarts (never during gameplay or revive!)
            if (State == GameState.GameOver && MonetizationManager.Instance != null && MonetizationManager.Instance.ShouldShowSoftInterstitial())
            {
                MonetizationManager.Instance.TryShowSoftInterstitial(BeginRunWithLoading);
                return;
            }
            BeginRunWithLoading();
        }

        private void BeginRunWithLoading()
        {
            if (NocturneMenus.Instance != null)
            {
                string label = State == GameState.Menu ? Loc.Get("load_enter") : Loc.Get("load_retry");
                NocturneMenus.Instance.ShowTransitionLoading(label, StartRunImmediate);
                return;
            }
            StartRunImmediate();
        }

        public void EnterMenuImmediate()
        {
            StopAllCoroutines();
            Time.timeScale = 1f;
            State = GameState.Menu;
            Cursor.visible = true;

            ArenaDirector.Instance?.ResetArena();
            CombatVfx.Instance?.ClearFloorDecals();
            ArenaBackdropRig.Instance?.SetDragonSilhouette(0f);
            ArenaBackdropRig.Instance?.SetAtmosphereKills(0);
            NocturnePlayer.Instance?.ResetForMenu();
            DarksynthMusic.Instance?.SetMode(0);

            NocturneEvents.RaiseGold(NocturneSave.Data.Gold, 0);
            NocturneEvents.RaiseState(State);
        }

        public void StartRunImmediate()
        {
            StopAllCoroutines();
            Time.timeScale = 1f;
            State = GameState.Playing;
            Cursor.visible = MobileControls.IsActive;

            Kills = 0;
            Combo = 0;
            MaxComboRun = 0;
            RunGold = 0;
            RevivesUsedThisRun = 0;
            AdReviveUsedThisRun = false;
            NewBestAchieved = false;
            _comboTimer = 0f;

            NocturneSave.Data.TotalRuns++;
            NocturneSave.Data.RunsSinceInterstitial++;
            NocturneSave.Save();

            ArenaDirector.Instance?.ResetArena();
            CombatVfx.Instance?.ClearFloorDecals();
            ArenaBackdropRig.Instance?.SetDragonSilhouette(0f);
            ArenaBackdropRig.Instance?.SetAtmosphereKills(0);
            NocturnePlayer.Instance?.ResetForRun();
            DarksynthMusic.Instance?.SetMode(1);

            NocturneEvents.RaiseKillCombo(0, 0, NocturneConfig.KillsPerBoss);
            NocturneEvents.RaiseGold(NocturneSave.Data.Gold, 0);
            NocturneEvents.RaiseState(State);

            if (!_introShownOnce)
            {
                _introShownOnce = true;
                NocturneHud.Instance?.ShowIntroStory();
            }
        }

        public void AddRunGold(int amount)
        {
            if (amount <= 0) return;
            RunGold += amount;
            NocturneSave.AddGold(amount, RunGold);
        }

        // Revive using collected or purchased Gold!
        public bool TryReviveWithGold()
        {
            if (State != GameState.GameOver || !CanReviveWithGold) return false;
            int cost = GoldReviveCost;
            if (!NocturneSave.SpendGold(cost)) return false;
            CompleteRevive(false);
            return true;
        }

        // Voluntary Rewarded Video Ad Revive (1 free per run!)
        public void TryReviveWithAd()
        {
            if (State != GameState.GameOver || !CanReviveWithAd) return;
            if (MonetizationManager.Instance == null) { CompleteRevive(true); return; }

            MonetizationManager.Instance.ShowRewardedAd(Loc.Get("rev_ad"), () =>
            {
                CompleteRevive(true);
            });
        }

        private void CompleteRevive(bool viaAd)
        {
            RevivesUsedThisRun++;
            if (viaAd) AdReviveUsedThisRun = true;

            Time.timeScale = 1f;
            State = GameState.Playing;
            Cursor.visible = MobileControls.IsActive;

            ArenaDirector.Instance?.ClearAllEnemyBullets();
            NocturnePlayer.Instance?.ReviveInPlace();
            DarksynthMusic.Instance?.SetMode(ArenaDirector.Instance != null && ArenaDirector.Instance.IsBossDuelActive ? 2 : 1);

            NocturneEvents.RaiseGold(NocturneSave.Data.Gold, RunGold);
            NocturneEvents.RaiseState(State);
            NocturneEvents.RaiseBanner(Loc.Get("call_revive"), Loc.Get("call_revsub"), NocturneConfig.NeonGold);
        }

        public void RegisterKill(bool isBoss)
        {
            Kills++;
            Combo++;
            _comboTimer = 2.6f;
            if (Combo > MaxComboRun) MaxComboRun = Combo;

            NocturneSave.Data.TotalKills++;
            if (Kills > NocturneSave.Data.BestKills)
            {
                NocturneSave.Data.BestKills = Kills;
                NewBestAchieved = true;
            }
            if (Combo > NocturneSave.Data.BestCombo) NocturneSave.Data.BestCombo = Combo;

            // Evolve the surrounding rainy street atmosphere as kill count climbs!
            ArenaBackdropRig.Instance?.SetAtmosphereKills(Kills);

            int toBoss = ArenaDirector.Instance != null ? ArenaDirector.Instance.KillsUntilNextBoss(Kills) : 0;
            NocturneEvents.RaiseKillCombo(Kills, Combo, toBoss);

            if (isBoss) DarksynthMusic.Instance?.SetMode(1);
            else if (toBoss == 0) DarksynthMusic.Instance?.SetMode(2);
        }

        public void OnPlayerKilled()
        {
            if (State == GameState.GameOver) return;
            StartCoroutine(DeathSequence());
        }

        private IEnumerator DeathSequence()
        {
            State = GameState.GameOver;
            Cursor.visible = true;
            Time.timeScale = 0.14f;
            DarksynthMusic.Instance?.SetMode(0);
            yield return new WaitForSecondsRealtime(0.65f);
            Time.timeScale = 1f;

            NocturneSave.Save();
            NocturneEvents.RaiseState(State);
        }

        public void SetPaused(bool p)
        {
            if (p && State == GameState.Playing)
            {
                State = GameState.Paused;
                Time.timeScale = 0f;
                Cursor.visible = true;
                NocturneEvents.RaiseState(State);
            }
            else if (!p && State == GameState.Paused)
            {
                State = GameState.Playing;
                Time.timeScale = 1f;
                Cursor.visible = MobileControls.IsActive;
                NocturneEvents.RaiseState(State);
            }
        }

        private void Update()
        {
            if (NocturneMenus.Instance != null && NocturneMenus.Instance.IsLoadingTransition) return;

            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
            {
                if (State == GameState.Playing) SetPaused(true);
                else if (State == GameState.Paused) SetPaused(false);
                else if (State == GameState.Menu) NocturneMenus.Instance?.CloseModal();
            }

            if (State != GameState.Playing) return;

            if (Combo > 0)
            {
                _comboTimer -= Time.deltaTime;
                if (_comboTimer <= 0f)
                {
                    Combo = 0;
                    int toBoss = ArenaDirector.Instance != null ? ArenaDirector.Instance.KillsUntilNextBoss(Kills) : 0;
                    NocturneEvents.RaiseKillCombo(Kills, Combo, toBoss);
                }
            }
        }

        private void OnApplicationPause(bool p) { if (p && State == GameState.Playing) SetPaused(true); }
        private void OnApplicationFocus(bool f) { if (!f && State == GameState.Playing) SetPaused(true); }
    }
}
