using DG.Tweening;
using UnityEngine;

namespace NocturneBlade
{
    public class Bootstrap : MonoBehaviour
    {
        private static bool _initialized;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoLaunch()
        {
            if (_initialized) return;
            if (FindFirstObjectByType<Bootstrap>() != null) return;
            var go = new GameObject("NocturneBootstrap");
            go.AddComponent<Bootstrap>();
        }

        private void Awake()
        {
            if (_initialized) { Destroy(gameObject); return; }
            _initialized = true;
            DontDestroyOnLoad(gameObject);
            BuildAll();
        }

        private void OnDestroy()
        {
            if (_initialized) _initialized = false;
        }

        private void BuildAll()
        {
            NocturneSave.Load();
            KaraKilicAssetBank.EnsureLoaded();
            DOTween.Init(false, true, LogBehaviour.ErrorsOnly);
            DOTween.SetTweensCapacity(650, 150);

            Camera cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
            else if (cam.GetComponent<AudioListener>() == null)
            {
                cam.gameObject.AddComponent<AudioListener>();
            }

            Create<NocturneCamera>("NocturneCamera").Initialize(cam);
            Create<ArenaBackdropRig>("ArenaBackdropRig").Initialize();
            Create<CombatVfx>("CombatVfx").Initialize();
            Create<NocturneAudio>("NocturneAudio").Initialize();
            Create<DarksynthMusic>("DarksynthMusic").Initialize();
            Create<MonetizationManager>("MonetizationManager").Initialize();

            Create<ArenaDirector>("ArenaDirector").Initialize();
            Create<NocturnePlayer>("NocturnePlayer").Initialize();

            var rootCanvas = NocturneUiKit.CreateRootCanvas();
            Create<NocturneHud>("NocturneHud").Initialize(rootCanvas);
            Create<MobileControls>("MobileControls").Initialize(rootCanvas);
            Create<NocturneMenus>("NocturneMenus").Initialize(rootCanvas);

            Create<NocturneBladeManager>("NocturneBladeManager").Initialize();
        }

        private T Create<T>(string name) where T : Component
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            return go.AddComponent<T>();
        }
    }
}
