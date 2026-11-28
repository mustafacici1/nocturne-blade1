using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace NocturneBlade
{
    [Serializable]
    public class ControlButtonLayout
    {
        public string Id;
        public float NormX;
        public float NormY;
        public float Scale = 1f;
    }

    [Serializable]
    public class NocturneSettings
    {
        public float MasterVolume = 0.9f;
        public float MusicVolume = 0.68f;
        public float SfxVolume = 0.88f;
        public bool ScreenShake = true;
        public bool OneHitKillMode = false;
        public bool LowQuality = false;
        public bool MobileControls = false;
        public int Language = -1; // -1 = auto-detect system language (0=EN, 1=TR, 2=DE, 3=ZH)
        public float HudGlobalScale = 1.0f; // Global mobile button scale multiplier (0.70..1.40)
        public List<ControlButtonLayout> CustomControls = new List<ControlButtonLayout>();
    }

    [Serializable]
    public class NocturneSaveData
    {
        public int SchemaVersion = 2;
        public int BestKills = 0;
        public int BestCombo = 0;
        public int TotalKills = 0;
        public int BossesDefeated = 0;
        public int Gold = 120; // Small starter pouch so player feels gold loop right away
        public int EquippedKatana = 0;
        public int EquippedGun = 0;
        public int EquippedChip = 0;
        public int[] ItemLevels = new int[27]; // 0 = locked, 1..5 = owned upgrade level (cat*9 + idx)
        public bool AdFreeUnlocked = false;    // Permanently removes forced ads after ANY gold purchase!
        public int TotalRuns = 0;
        public int RunsSinceInterstitial = 0;
        public NocturneSettings Settings = new NocturneSettings();
    }

    public static class NocturneSave
    {
        private static NocturneSaveData _data;
        private static string SavePath => Path.Combine(Application.persistentDataPath, "nocturne_blade_save_v2.json");

        public static NocturneSaveData Data
        {
            get
            {
                if (_data == null) Load();
                return _data;
            }
        }

        public static void Load()
        {
            try
            {
                if (File.Exists(SavePath))
                    _data = JsonUtility.FromJson<NocturneSaveData>(File.ReadAllText(SavePath));
            }
            catch { }

            if (_data == null) _data = new NocturneSaveData();
            if (_data.Settings == null) _data.Settings = new NocturneSettings();
            if (_data.Settings.CustomControls == null) _data.Settings.CustomControls = new List<ControlButtonLayout>();
            if (_data.Settings.HudGlobalScale < 0.5f || _data.Settings.HudGlobalScale > 1.8f) _data.Settings.HudGlobalScale = 1.0f;

            int need = NocturneConfig.ItemsPerCategory * 3;
            if (_data.ItemLevels == null || _data.ItemLevels.Length < need)
            {
                var next = new int[need];
                if (_data.ItemLevels != null)
                    Array.Copy(_data.ItemLevels, next, Math.Min(_data.ItemLevels.Length, need));
                _data.ItemLevels = next;
            }

            // Starters (index 0 of each category) are always unlocked at Lv.1
            if (_data.ItemLevels[0] < 1) _data.ItemLevels[0] = 1;
            if (_data.ItemLevels[9] < 1) _data.ItemLevels[9] = 1;
            if (_data.ItemLevels[18] < 1) _data.ItemLevels[18] = 1;

            _data.EquippedKatana = Mathf.Clamp(_data.EquippedKatana, 0, NocturneConfig.ItemsPerCategory - 1);
            _data.EquippedGun = Mathf.Clamp(_data.EquippedGun, 0, NocturneConfig.ItemsPerCategory - 1);
            _data.EquippedChip = Mathf.Clamp(_data.EquippedChip, 0, NocturneConfig.ItemsPerCategory - 1);
        }

        public static int GetItemLevel(int cat, int idx)
        {
            int flat = cat * NocturneConfig.ItemsPerCategory + idx;
            if (flat < 0 || flat >= Data.ItemLevels.Length) return 0;
            return Data.ItemLevels[flat];
        }

        public static bool IsItemOwned(int cat, int idx) => GetItemLevel(cat, idx) >= 1;

        public static void SetItemLevel(int cat, int idx, int level)
        {
            int flat = cat * NocturneConfig.ItemsPerCategory + idx;
            if (flat < 0 || flat >= Data.ItemLevels.Length) return;
            Data.ItemLevels[flat] = Mathf.Clamp(level, 0, NocturneConfig.MaxItemLevel);
            Save();
        }

        public static void AddGold(int amount, int runGold = 0)
        {
            if (amount <= 0) return;
            Data.Gold += amount;
            Save();
            NocturneEvents.RaiseGold(Data.Gold, runGold);
        }

        public static bool SpendGold(int amount)
        {
            if (amount <= 0) return true;
            if (Data.Gold < amount) return false;
            Data.Gold -= amount;
            Save();
            NocturneEvents.RaiseGold(Data.Gold, 0);
            return true;
        }

        public static ControlButtonLayout GetControlLayout(string id)
        {
            var list = Data.Settings.CustomControls;
            if (list == null) return null;
            for (int i = 0; i < list.Count; i++)
                if (list[i] != null && list[i].Id == id) return list[i];
            return null;
        }

        public static void SetControlLayout(string id, float normX, float normY, float scale)
        {
            if (Data.Settings.CustomControls == null) Data.Settings.CustomControls = new List<ControlButtonLayout>();
            var existing = GetControlLayout(id);
            if (existing != null)
            {
                existing.NormX = normX;
                existing.NormY = normY;
                existing.Scale = scale;
            }
            else
            {
                Data.Settings.CustomControls.Add(new ControlButtonLayout
                {
                    Id = id,
                    NormX = normX,
                    NormY = normY,
                    Scale = scale
                });
            }
        }

        public static void ResetControlLayouts()
        {
            Data.Settings.HudGlobalScale = 1.0f;
            if (Data.Settings.CustomControls != null) Data.Settings.CustomControls.Clear();
            Save();
        }

        public static void Save()
        {
            if (_data == null) return;
            try { File.WriteAllText(SavePath, JsonUtility.ToJson(_data, true)); }
            catch { }
        }
    }
}
