using System;
using UnityEngine;

namespace NocturneBlade
{
    public static class NocturneEvents
    {
        public static event Action<GameState> OnStateChanged;
        public static event Action<int, int, int> OnKillComboChanged;     // kills, combo, killsToBoss
        public static event Action<int, int, int> OnWaveChanged;          // waveNum, killedInWave, totalInWave
        public static event Action<Vector2, float> OnSoulOrbSpawned;      // deadEnemyWorldPos, specAmount
        public static event Action<int, int> OnVitalityChanged;           // hp, maxHp
        public static event Action<float, int> OnStaminaChanged;          // current (0..3), max
        public static event Action<int, int, float> OnAmmoChanged;        // cur, max, reloadNorm
        public static event Action<float> OnSpecialChanged;               // 0..3 (1=Q, 3=R)
        public static event Action<bool, float> OnBlockChanged;           // isBlocking, readyNorm 0..1
        public static event Action<float, string> OnBossHpChanged;        // 0..1 (-1 hides), name
        public static event Action<int, int> OnGoldChanged;               // totalGold, runGold
        public static event Action<Vector2, string, Color> OnCallout;
        public static event Action<string, string, Color> OnBanner;
        public static event Action OnSettingsChanged;
        public static event Action OnLanguageChanged;

        public static void RaiseState(GameState s) => OnStateChanged?.Invoke(s);
        public static void RaiseKillCombo(int k, int c, int toBoss) => OnKillComboChanged?.Invoke(k, c, toBoss);
        public static void RaiseWave(int wave, int killedInWave, int totalInWave) => OnWaveChanged?.Invoke(wave, killedInWave, totalInWave);
        public static void RaiseSoulOrb(Vector2 worldPos, float amount) => OnSoulOrbSpawned?.Invoke(worldPos, amount);
        public static void RaiseVitality(int hp, int max) => OnVitalityChanged?.Invoke(hp, max);
        public static void RaiseStamina(float cur, int max) => OnStaminaChanged?.Invoke(cur, max);
        public static void RaiseAmmo(int cur, int max, float rel) => OnAmmoChanged?.Invoke(cur, max, rel);
        public static void RaiseSpecial(float val) => OnSpecialChanged?.Invoke(val);
        public static void RaiseBlock(bool active, float readyNorm) => OnBlockChanged?.Invoke(active, readyNorm);
        public static void RaiseBossHp(float norm, string n) => OnBossHpChanged?.Invoke(norm, n);
        public static void RaiseGold(int totalGold, int runGold) => OnGoldChanged?.Invoke(totalGold, runGold);
        public static void RaiseCallout(Vector2 pos, string text, Color col) => OnCallout?.Invoke(pos, text, col);
        public static void RaiseBanner(string t, string s, Color c) => OnBanner?.Invoke(t, s, c);
        public static void RaiseSettingsChanged() => OnSettingsChanged?.Invoke();
        public static void RaiseLanguageChanged() => OnLanguageChanged?.Invoke();
    }
}
