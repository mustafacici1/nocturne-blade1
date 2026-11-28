#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace NocturneBlade.EditorTools
{
    public class PixelAssetImporter : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            string p = assetPath.Replace('\\', '/');
            var imp = (TextureImporter)assetImporter;
            if (p.StartsWith("Assets/Fire_Worrior/") || p.StartsWith("Assets/npc/"))
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.filterMode = FilterMode.Point;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.mipmapEnabled = false;
                imp.npotScale = TextureImporterNPOTScale.None;
                imp.maxTextureSize = 4096;
            }
        }
    }

    [InitializeOnLoad]
    public static class KaraKilicAssetBinder
    {
        private const string ManifestPath = "Assets/Resources/KaraKilicAssets.asset";

        static KaraKilicAssetBinder()
        {
            EditorApplication.delayCall += () => BindAllAssets(false);
        }

        public static void BindAllAssets(bool forceReimport)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            if (!Directory.Exists("Assets/Resources"))
                Directory.CreateDirectory("Assets/Resources");

            EnsurePointImport("Assets/Fire_Worrior/Fire_Warrior/Fire_Warrior(FireSword)/Fire_WarriorFireSword-Sheet.png");
            if (forceReimport)
            {
                EnsurePointImport("Assets/Fire_Worrior/Fire_Warrior/Fire_Warrior_Portrait.png");
                EnsurePointImport("Assets/Fire_Worrior/Fire_Warrior/FireBall-Sheet.png");
                EnsurePointImport("Assets/Fire_Worrior/Fire_Warrior/Fire Breath-Sheet.png");
            }

            var manifest = AssetDatabase.LoadAssetAtPath<KaraKilicAssets>(ManifestPath);
            if (manifest == null)
            {
                manifest = ScriptableObject.CreateInstance<KaraKilicAssets>();
                AssetDatabase.CreateAsset(manifest, ManifestPath);
            }

            // Hero: Fire Warrior (Commercial OK — Dreamir)
            manifest.heroFireSwordSheet = LoadTex("Assets/Fire_Worrior/Fire_Warrior/Fire_Warrior(FireSword)/Fire_WarriorFireSword-Sheet.png");
            manifest.heroNoEffectSheet = LoadTex("Assets/Fire_Worrior/Fire_Warrior/Fire_Warrior/Fire_WarriorNoEffect-Sheet.png");
            manifest.heroPortrait = LoadTex("Assets/Fire_Worrior/Fire_Warrior/Fire_Warrior_Portrait.png");
            manifest.fireBallSheet = LoadTex("Assets/Fire_Worrior/Fire_Warrior/FireBall-Sheet.png");
            manifest.fireBreathSheet = LoadTex("Assets/Fire_Worrior/Fire_Warrior/Fire Breath-Sheet.png");

            // NPC Packs 1, 2, 3 (CC0 — LuizMelo)
            manifest.npc1Idle = LoadTex("Assets/npc/Medieval Warrior Pack/Idle.png");
            manifest.npc1Run = LoadTex("Assets/npc/Medieval Warrior Pack/Run.png");
            manifest.npc1Attack1 = LoadTex("Assets/npc/Medieval Warrior Pack/Attack1.png");
            manifest.npc1Attack2 = LoadTex("Assets/npc/Medieval Warrior Pack/Attack2.png");
            manifest.npc1Hit = LoadTex("Assets/npc/Medieval Warrior Pack/Hit.png");
            manifest.npc1Death = LoadTex("Assets/npc/Medieval Warrior Pack/Death.png");

            manifest.npc2Idle = LoadTex("Assets/npc/Medieval Warrior Pack 2/Sprites/Idle.png");
            manifest.npc2Run = LoadTex("Assets/npc/Medieval Warrior Pack 2/Sprites/Run.png");
            manifest.npc2Attack1 = LoadTex("Assets/npc/Medieval Warrior Pack 2/Sprites/Attack1.png");
            manifest.npc2Attack2 = LoadTex("Assets/npc/Medieval Warrior Pack 2/Sprites/Attack2.png");
            manifest.npc2Hit = LoadTex("Assets/npc/Medieval Warrior Pack 2/Sprites/Take Hit.png");
            manifest.npc2Death = LoadTex("Assets/npc/Medieval Warrior Pack 2/Sprites/Death.png");

            manifest.npc3Idle = LoadTex("Assets/npc/Medieval Warrior Pack 3/Sprites/Idle.png");
            manifest.npc3Run = LoadTex("Assets/npc/Medieval Warrior Pack 3/Sprites/Run.png");
            manifest.npc3Attack1 = LoadTex("Assets/npc/Medieval Warrior Pack 3/Sprites/Attack1.png");
            manifest.npc3Attack2 = LoadTex("Assets/npc/Medieval Warrior Pack 3/Sprites/Attack2.png");
            manifest.npc3Attack3 = LoadTex("Assets/npc/Medieval Warrior Pack 3/Sprites/Attack3.png");
            manifest.npc3Hit = LoadTex("Assets/npc/Medieval Warrior Pack 3/Sprites/Get Hit.png");
            manifest.npc3Death = LoadTex("Assets/npc/Medieval Warrior Pack 3/Sprites/Death.png");

            // Font (SIL OFL 1.1)
            manifest.pixelFont = FindBestFont();

            EditorUtility.SetDirty(manifest);
            AssetDatabase.SaveAssets();
        }

        private static Texture2D LoadTex(string path)
        {
            EnsurePointImport(path);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static void EnsurePointImport(string path)
        {
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) return;
            bool dirty = false;
            if (imp.filterMode != FilterMode.Point) { imp.filterMode = FilterMode.Point; dirty = true; }
            if (imp.maxTextureSize < 4096) { imp.maxTextureSize = 4096; dirty = true; }
            if (imp.textureCompression != TextureImporterCompression.Uncompressed) { imp.textureCompression = TextureImporterCompression.Uncompressed; dirty = true; }
            if (imp.mipmapEnabled) { imp.mipmapEnabled = false; dirty = true; }
            if (imp.npotScale != TextureImporterNPOTScale.None) { imp.npotScale = TextureImporterNPOTScale.None; dirty = true; }
            if (dirty) imp.SaveAndReimport();
        }

        private static Font FindBestFont()
        {
            if (!Directory.Exists("Assets/Font")) return null;
            string[] guids = AssetDatabase.FindAssets("t:Font", new[] { "Assets/Font" });
            Font fallback = null;
            foreach (string g in guids)
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                var f = AssetDatabase.LoadAssetAtPath<Font>(p);
                if (f == null) continue;
                string lower = p.ToLowerInvariant();
                if (lower.Contains("pixelify") || lower.Contains("silkscreen") || lower.Contains("turk"))
                    return f;
                if (fallback == null) fallback = f;
            }
            return fallback;
        }
    }
}
#endif
