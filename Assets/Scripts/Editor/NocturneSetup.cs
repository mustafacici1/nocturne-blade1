#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NocturneBlade.EditorTools
{
    public static class NocturneSetup
    {
        [MenuItem("KaraKilic/1. Sahneyi ve Shader Ayarlarını Hazırla")]
        public static void PrepareScene()
        {
            PlayerSettings.productName = "KARA KILIC - Neo-Istanbul 2121";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

            foreach (string oldName in new[] { "SarkacBootstrap", "SonSiginakBootstrap" })
            {
                var oldObj = GameObject.Find(oldName);
                if (oldObj != null) Object.DestroyImmediate(oldObj);
            }

            if (Object.FindFirstObjectByType<Bootstrap>() == null)
            {
                var go = new GameObject("NocturneBootstrap");
                go.AddComponent<Bootstrap>();
                Undo.RegisterCreatedObjectUndo(go, "Create NocturneBootstrap");
            }

            KaraKilicAssetBinder.BindAllAssets(true);

            string[] shaders = { "Nocturne/CyberRainArena", "Sarkac/NeonAdditive", "KaraKilic/VoxelPropUnlit" };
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
                "• Sahneye NocturneBootstrap yerleştirildi.\n\n" +
                "Kontroller:\n" +
                "• WASD + Fare: Hareket & Nişan\n" +
                "• Sol Tık: Yatağan Kesiği • Sağ Tık: Siber Piştov\n" +
                "• [E] Tuşu: Kılıç Blok & Rastgele Mermi Sektirme!\n" +
                "• [Space]: Dash • [Q]: Hilal Kesiği • [R]: Kızıl Kıyamet\n" +
                "• Her 100 Öldürmede Boss (Demir Yeniçeri ↔ Gölge Ağa)",
                "Kılıcı Çek!"
            );
        }

        [MenuItem("KaraKilic/2. Kayıt Verisini Sıfırla")]
        public static void ResetSave()
        {
            string path = System.IO.Path.Combine(Application.persistentDataPath, "nocturne_cyber_save_v1.json");
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            Debug.Log("[KARA KILIÇ] Kayıt verisi sıfırlandı.");
        }
    }
}
#endif
