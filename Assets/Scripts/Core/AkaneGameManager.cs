using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AkaneGame
{
    public class AkaneGameManager : MonoBehaviour
    {
        public static AkaneGameManager Instance { get; private set; }

        public GameState State { get; private set; } = GameState.Menu;
        public int Kills { get; private set; }
        public int Combo { get; private set; }
        public int MaxComboRun { get; private set; }
        public int RunGold { get; private set; }
        public bool NewBestAchieved { get; private set; }

        public int RevivesUsedThisRun { get; private set; }
        public bool AdReviveUsedThisRun { get; private set; }
        public int GoldReviveCost => RevivesUsedThisRun == 0 ? 50 : 120;
        public bool CanReviveWithGold => RevivesUsedThisRun < 2 && AkaneSave.Data.Gold >= GoldReviveCost;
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
            if (AkaneMenus.Instance != null)
            {
                AkaneMenus.Instance.ShowTransitionLoading(Loc.Get("load_menu"), EnterMenuImmediate);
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
            if (AkaneMenus.Instance != null)
            {
                string label = State == GameState.Menu ? Loc.Get("load_enter") : Loc.Get("load_retry");
                AkaneMenus.Instance.ShowTransitionLoading(label, StartRunImmediate);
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
            AkanePlayer.Instance?.ResetForMenu();
            DarksynthMusic.Instance?.SetMode(0);

            AkaneEvents.RaiseGold(AkaneSave.Data.Gold, 0);
            AkaneEvents.RaiseState(State);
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

            AkaneSave.Data.TotalRuns++;
            AkaneSave.Data.RunsSinceInterstitial++;
            AkaneSave.Save();

            ArenaDirector.Instance?.ResetArena();
            CombatVfx.Instance?.ClearFloorDecals();
            ArenaBackdropRig.Instance?.SetDragonSilhouette(0f);
            ArenaBackdropRig.Instance?.SetAtmosphereKills(0);
            AkanePlayer.Instance?.ResetForRun();
            DarksynthMusic.Instance?.SetMode(1);

            AkaneEvents.RaiseKillCombo(0, 0, AkaneConfig.KillsPerBoss);
            AkaneEvents.RaiseGold(AkaneSave.Data.Gold, 0);
            AkaneEvents.RaiseState(State);

            if (!_introShownOnce)
            {
                _introShownOnce = true;
                AkaneHud.Instance?.ShowIntroStory();
            }
        }

        public void AddRunGold(int amount)
        {
            if (amount <= 0) return;
            RunGold += amount;
            AkaneSave.AddGold(amount, RunGold);
        }

        // Revive using collected or purchased Gold!
        public bool TryReviveWithGold()
        {
            if (State != GameState.GameOver || !CanReviveWithGold) return false;
            int cost = GoldReviveCost;
            if (!AkaneSave.SpendGold(cost)) return false;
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
            }, null, msg =>
            {
                AkaneMenus.Instance?.ShowDeathStatusMessage(msg);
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
            AkanePlayer.Instance?.ReviveInPlace();
            DarksynthMusic.Instance?.SetMode(ArenaDirector.Instance != null && ArenaDirector.Instance.IsBossDuelActive ? 2 : 1);

            AkaneEvents.RaiseGold(AkaneSave.Data.Gold, RunGold);
            AkaneEvents.RaiseState(State);
            AkaneEvents.RaiseBanner(Loc.Get("call_revive"), Loc.Get("call_revsub"), AkaneConfig.NeonGold);
        }

        public void RegisterKill(bool isBoss)
        {
            Kills++;
            Combo++;
            _comboTimer = 2.6f;
            if (Combo > MaxComboRun) MaxComboRun = Combo;

            AkaneSave.Data.TotalKills++;
            if (Kills > AkaneSave.Data.BestKills)
            {
                AkaneSave.Data.BestKills = Kills;
                NewBestAchieved = true;
            }
            if (Combo > AkaneSave.Data.BestCombo) AkaneSave.Data.BestCombo = Combo;

            // Evolve the surrounding rainy street atmosphere as kill count climbs!
            ArenaBackdropRig.Instance?.SetAtmosphereKills(Kills);

            int toBoss = ArenaDirector.Instance != null ? ArenaDirector.Instance.KillsUntilNextBoss(Kills) : 0;
            AkaneEvents.RaiseKillCombo(Kills, Combo, toBoss);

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

            AkaneSave.Save();
            AkaneEvents.RaiseState(State);
        }

        public void SetPaused(bool p)
        {
            if (p && State == GameState.Playing)
            {
                State = GameState.Paused;
                Time.timeScale = 0f;
                Cursor.visible = true;
                AkaneEvents.RaiseState(State);
            }
            else if (!p && State == GameState.Paused)
            {
                State = GameState.Playing;
                Time.timeScale = 1f;
                Cursor.visible = MobileControls.IsActive;
                AkaneEvents.RaiseState(State);
            }
        }

        private void Update()
        {
            if (AkaneMenus.Instance != null && AkaneMenus.Instance.IsLoadingTransition) return;

            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
            {
                if (State == GameState.Playing) SetPaused(true);
                else if (State == GameState.Paused) SetPaused(false);
                else if (State == GameState.Menu) AkaneMenus.Instance?.CloseModal();
            }

            if (State != GameState.Playing) return;

            if (Combo > 0)
            {
                _comboTimer -= Time.deltaTime;
                if (_comboTimer <= 0f)
                {
                    Combo = 0;
                    int toBoss = ArenaDirector.Instance != null ? ArenaDirector.Instance.KillsUntilNextBoss(Kills) : 0;
                    AkaneEvents.RaiseKillCombo(Kills, Combo, toBoss);
                }
            }
        }

        private void OnApplicationPause(bool p) { if (p && State == GameState.Playing) SetPaused(true); }
        private void OnApplicationFocus(bool f) { if (!f && State == GameState.Playing) SetPaused(true); }
    }
}
