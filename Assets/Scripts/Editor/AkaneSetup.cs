#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AkaneGame.EditorTools
{
    public static class AkaneSetup
    {
        [MenuItem("NocturneBlade/1. Sahneyi ve Shader Ayarlarını Hazırla")]
        public static void PrepareScene()
        {
            PlayerSettings.productName = "NOCTURNE BLADE";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

            foreach (string oldName in new[] { "SarkacBootstrap", "SonSiginakBootstrap" })
            {
                var oldObj = GameObject.Find(oldName);
                if (oldObj != null) Object.DestroyImmediate(oldObj);
            }

            if (Object.FindFirstObjectByType<Bootstrap>() == null)
            {
                var go = new GameObject("AkaneBootstrap");
                go.AddComponent<Bootstrap>();
                Undo.RegisterCreatedObjectUndo(go, "Create AkaneBootstrap");
            }

            KaraKilicAssetBinder.BindAllAssets(true);

            string[] shaders = { "Akane/CyberRainArena", "Sarkac/NeonAdditive", "KaraKilic/VoxelPropUnlit" };
            var gs = AssetDatabase.LoadAssetAtPath<Object>("ProjectSettings/GraphicsSettings.asset");
            if (gs != null)
            {
                var so = new SerializedObject(gs);
                var prop = so.FindProperty("m_AlwaysIncludedShaders");
                foreach (string sName in shaders)
                {
                    var sh = Shader.Find(sName);
                    if (sh == null) continue;
                    bool exists = false;
                    for (int i = 0; i < prop.arraySize; i++)
                        if (prop.GetArrayElementAtIndex(i).objectReferenceValue == sh) { exists = true; break; }
                    if (!exists)
                    {
                        int idx = prop.arraySize;
                        prop.InsertArrayElementAtIndex(idx);
                        prop.GetArrayElementAtIndex(idx).objectReferenceValue = sh;
                    }
                }
                so.ApplyModifiedProperties();
            }

            AssetDatabase.Refresh();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            AssetDatabase.SaveAssets();

            EditorUtility.DisplayDialog(
                "KARA KILIÇ Kurulumu Tamamlandı!",
                "• Neo-İstanbul Pixel-Art Shader'ı ve NeonAdditive build listesine eklendi.\n" +
                "• Sahneye AkaneBootstrap yerleştirildi.\n\n" +
                "Kontroller:\n" +
                "• WASD + Fare: Hareket & Nişan\n" +
                "• Sol Tık: Yatağan Kesiği • Sağ Tık: Siber Piştov\n" +
                "• [E] Tuşu: Kılıç Blok & Rastgele Mermi Sektirme!\n" +
                "• [Space]: Dash • [Q]: Hilal Kesiği • [R]: Kızıl Kıyamet\n" +
                "• Her 100 Öldürmede Boss (Demir Yeniçeri ↔ Gölge Ağa)",
                "Kılıcı Çek!"
            );
        }

        [MenuItem("NocturneBlade/2. Kayıt Verisini Sıfırla")]
        public static void ResetSave()
        {
            foreach (string file in new[] { "akane_cyber_save_v2.json", "akane_cyber_save_v1.json" })
            {
                string path = System.IO.Path.Combine(Application.persistentDataPath, file);
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            }
            Debug.Log("[NOCTURNE BLADE] Kayıt verisi sıfırlandı.");
        }
    }
}
#endif
