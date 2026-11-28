using UnityEngine;

namespace NocturneBlade
{
    // Driving 138 BPM Neo-Istanbul Anatolian-Cyberpunk Darksynth soundtrack (Turkish Hicaz Makam!)
    public class DarksynthMusic : MonoBehaviour
    {
        public static DarksynthMusic Instance { get; private set; }

        private const int SR = 44100;
        private const float Bpm = 138f;
        private const int Bars = 4;

        private AudioSource[] _layers;
        private readonly float[] _targets = { 0.85f, 0f, 0f };
        private readonly float[] _cur = { 0.85f, 0f, 0f };
        private float _duck = 1f;

        public void Initialize()
        {
            Instance = this;
            float beat = 60f / Bpm;
            int n = Mathf.RoundToInt(SR * beat * 4f * Bars);

            var clips = new[]
            {
                BuildHicazPad(n, beat),
                BuildDarksynthDrive(n, beat),
                BuildHicazLead(n, beat)
            };

            _layers = new AudioSource[3];
            double dsp = AudioSettings.dspTime + 0.12;
            for (int i = 0; i < 3; i++)
            {
                var go = new GameObject($"CyberMusic_{i}");
                go.transform.SetParent(transform, false);
                var s = go.AddComponent<AudioSource>();
                s.clip = clips[i];
                s.loop = true;
                s.playOnAwake = false;
                s.volume = 0f;
                s.PlayScheduled(dsp);
                _layers[i] = s;
            }
            SetMode(0);
        }

        // 0 = Rainy Neo-Istanbul Menu Pad, 1 = Full Darksynth Combat, 2 = Turkish Hicaz Boss Lead
        public void SetMode(int mode)
        {
            _targets[0] = 0.82f;
            _targets[1] = mode >= 1 ? 0.85f : 0f;
            _targets[2] = mode >= 2 ? 0.76f : 0f;
        }

        public void Duck(float depth) => _duck = Mathf.Min(_duck, Mathf.Clamp01(depth));

        private void Update()
        {
            if (_layers == null) return;
            float dt = Time.unscaledDeltaTime;
            _duck = Mathf.MoveTowards(_duck, 1f, dt * 2.8f);
            float gain = NocturneSave.Data.Settings.MasterVolume * NocturneSave.Data.Settings.MusicVolume * _duck * 0.42f;
            for (int i = 0; i < _layers.Length; i++)
            {
                _cur[i] = Mathf.MoveTowards(_cur[i], _targets[i], dt * 1.4f);
                _layers[i].volume = _cur[i] * gain;
            }
        }

        private static AudioClip Make(string name, float[] d) { var c = AudioClip.Create(name, d.Length, 1, SR, false); c.SetData(d, 0); return c; }

        // Paris Cyberpunk Darkwave Minor progression (Cm -> Ab -> Fm -> G7) — nocturnal French synthwave!
        private static AudioClip BuildHicazPad(int n, float beat)
        {
            var d = new float[n];
            float bar = beat * 4f;
            float[][] ch =
            {
                new[] { 65.41f, 98.00f, 130.81f, 155.56f }, // Cm (C-G-C-Eb)
                new[] { 103.83f, 130.81f, 155.56f, 207.65f }, // Ab (Ab-C-Eb-Ab)
                new[] { 87.31f, 130.81f, 174.61f, 207.65f }, // Fm (F-C-F-Ab)
                new[] { 98.00f, 123.47f, 146.83f, 196.00f }  // G (G-B-D-G)
            };
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / SR;
                int b = Mathf.Clamp((int)(t / bar), 0, 3);
                float bt = (t % bar) / bar;
                float env = Mathf.Sin(Mathf.Clamp01(bt * 8f) * Mathf.PI * 0.5f) * Mathf.Sin(Mathf.Clamp01((1f - bt) * 8f) * Mathf.PI * 0.5f);
                float s = 0f;
                for (int k = 0; k < 4; k++) s += Mathf.Sin(2f * Mathf.PI * ch[b][k] * t) + 0.35f * Mathf.Sin(2f * Mathf.PI * ch[b][k] * 1.005f * t);
                d[i] = (s / 5f) * env * 0.42f;
            }
            return Make("ParisDarkwave_Pad", d);
        }

        private static AudioClip BuildDarksynthDrive(int n, float beat)
        {
            var d = new float[n];
            float step = beat * 0.25f;
            float[] roots = { 65.41f, 103.83f, 87.31f, 98.00f }; // C -> Ab -> F -> G
            uint rng = 998877u;
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / SR;
                int st = (int)(t / step);
                int st16 = st % 16;
                float stT = t % step;
                float sp = stT / step;
                int b = Mathf.Clamp((st / 16) % 4, 0, 3);

                float f = roots[b] * ((st16 % 4 == 2) ? 2f : 1f);
                float saw = 2f * ((t * f) % 1f) - 1f;
                lp += (saw - lp) * 0.20f;
                float bass = (float)System.Math.Tanh(lp * 1.8f) * Mathf.Pow(1f - sp, 1.3f) * 0.52f;

                rng = rng * 1664525u + 1013904223u;
                float nse = (rng & 0xFFFF) / 32768f - 1f;
                float drums = 0f;
                if (st16 % 4 == 0) drums += Mathf.Sin(2f * Mathf.PI * (45f + 135f * Mathf.Exp(-stT * 45f)) * stT) * Mathf.Exp(-stT * 24f) * 0.72f;
                if (st16 == 4 || st16 == 12) drums += (nse * 0.75f + Mathf.Sin(2f * Mathf.PI * 195f * stT) * 0.3f) * Mathf.Exp(-stT * 17f) * 0.55f;
                if (st16 % 2 == 1) drums += nse * Mathf.Exp(-stT * 58f) * 0.14f;

                d[i] = Mathf.Clamp(bass + drums, -1f, 1f);
            }
            return Make("Hicaz_Drive", d);
        }

        // Authentic Turkish Hicaz Makam synth lead (E - F - G# - A - B - C - D - E)
        private static AudioClip BuildHicazLead(int n, float beat)
        {
            var d = new float[n];
            float step = beat * 0.5f;
            float[] notes =
            {
                // Bar 1: E Hicaz iconic augmented-2nd leap (E -> F -> G# -> A -> B -> G# -> F -> E)
                329.63f, 349.23f, 415.30f, 440.00f, 493.88f, 415.30f, 349.23f, 329.63f,
                // Bar 2: F climbing tension
                349.23f, 415.30f, 440.00f, 523.25f, 493.88f, 440.00f, 415.30f, 349.23f,
                // Bar 3: Dm soaring Anatolian motif
                587.33f, 523.25f, 493.88f, 440.00f, 523.25f, 493.88f, 440.00f, 415.30f,
                // Bar 4: E Hicaz dramatic boss cadence
                659.25f, 587.33f, 523.25f, 493.88f, 440.00f, 415.30f, 349.23f, 329.63f
            };
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / SR;
                int idx = (int)(t / step) % notes.Length;
                float f = notes[idx];
                if (f <= 0f) continue;
                float sp = (t % step) / step;
                // Subtle vibrato reminiscent of electric bağlama / synth-oud
                float vib = 1f + Mathf.Sin(t * 36f) * 0.006f;
                float sq = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * f * vib * t)) * 0.52f + Mathf.Sin(2f * Mathf.PI * f * vib * t) * 0.48f;
                d[i] = sq * Mathf.Pow(1f - sp, 1.35f) * 0.30f;
            }
            return Make("Hicaz_Lead", d);
        }
    }
}
