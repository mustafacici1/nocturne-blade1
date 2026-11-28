using UnityEngine;

namespace NocturneBlade
{
    public class NocturneAudio : MonoBehaviour
    {
        public static NocturneAudio Instance { get; private set; }

        private const int SR = 44100;
        private AudioSource[] _voices;
        private AudioSource _rainSrc;
        private int _cursor;

        private AudioClip _katanaSwing, _slashHit, _fireballCast, _fireballExplode, _enemyCast, _parry, _swordBlock, _bulletRicochet, _dash, _dragonSlash, _dragonSlayer, _heroDeath, _enemyDeath, _bossDeath, _bossIntro, _uiClick, _crowdCheer, _goldPickup, _upgradeBuy, _carPassBy;

        public void Initialize()
        {
            Instance = this;
            _voices = new AudioSource[16];
            for (int i = 0; i < _voices.Length; i++)
            {
                var go = new GameObject($"Voice_{i}");
                go.transform.SetParent(transform, false);
                var s = go.AddComponent<AudioSource>();
                s.playOnAwake = false;
                _voices[i] = s;
            }

            // Rich rainy Neo-Istanbul street rainfall ambience
            var rainGo = new GameObject("RainAmbience");
            rainGo.transform.SetParent(transform, false);
            _rainSrc = rainGo.AddComponent<AudioSource>();
            _rainSrc.clip = MakeRainLoop(2.4f);
            _rainSrc.loop = true;
            _rainSrc.volume = 0.024f;
            _rainSrc.Play();

            _katanaSwing = MakeKatanaShing(0.11f, 0.48f);
            _slashHit = MakeSlashCrunch(0.15f, 0.78f);
            _fireballCast = MakeFireballCast(0.24f, 0.86f);
            _fireballExplode = MakeFireballExplode(0.28f, 0.90f);
            _enemyCast = MakeFireballCast(0.18f, 0.55f);
            _parry = MakeMetallicClang(0.16f, 0.78f);
            _swordBlock = MakeSwordBlock(0.26f, 0.94f);
            _bulletRicochet = MakeBulletRicochet(0.24f, 0.90f);
            _dash = MakeDashWhoosh(0.15f, 0.55f);
            _dragonSlash = MakeAnimeBassDrop(0.36f, 0.85f);
            _dragonSlayer = MakeAnimeBassDrop(0.65f, 0.95f);
            _heroDeath = MakeHeroFatalDeath(0.75f, 1.0f);
            _enemyDeath = MakeDeathGroan(0.24f, 0.76f, 215f, 75f);
            _bossDeath = MakeDeathGroan(0.62f, 0.98f, 130f, 38f);
            _bossIntro = MakeAnimeBassDrop(0.55f, 0.84f);
            _uiClick = MakeMetallicClang(0.05f, 0.35f);
            _crowdCheer = MakeCrowdCheer(1.35f, 0.72f);
            _goldPickup = MakeGoldCoinChime(0.24f, 0.82f);
            _upgradeBuy = MakeUpgradeFanfare(0.42f, 0.86f);
            _carPassBy = MakeCarPassBy(1.65f, 0.58f);
        }

        private float Gain => NocturneSave.Data.Settings.MasterVolume * NocturneSave.Data.Settings.SfxVolume;

        private void Update()
        {
            if (_rainSrc != null) _rainSrc.volume = Gain * 0.024f;
        }

        private void Play(AudioClip clip, float vol = 1f, float pitch = 1f)
        {
            if (clip == null || _voices == null) return;
            float g = Gain * vol;
            if (g <= 0.001f) return;
            var s = _voices[_cursor];
            _cursor = (_cursor + 1) % _voices.Length;
            s.pitch = pitch;
            s.volume = Mathf.Clamp01(g);
            s.PlayOneShot(clip);
        }

        public void PlayKatanaSwing() => Play(_katanaSwing, 0.65f, Random.Range(0.92f, 1.16f));
        public void PlaySlashHit() => Play(_slashHit, 0.84f, Random.Range(0.88f, 1.15f));
        public void PlayFireballCast() { Play(_fireballCast, 0.88f, Random.Range(0.92f, 1.08f)); DarksynthMusic.Instance?.Duck(0.58f); }
        public void PlayFireballExplode() { Play(_fireballExplode, 0.92f, Random.Range(0.88f, 1.12f)); DarksynthMusic.Instance?.Duck(0.50f); }
        public void PlayGunshot() => PlayFireballCast();
        public void PlayEnemyShot() => Play(_enemyCast, 0.60f, Random.Range(0.88f, 1.14f));
        public void PlayParry() => Play(_parry, 0.90f, Random.Range(1.0f, 1.18f));
        public void PlaySwordBlock() { Play(_swordBlock, 0.96f, Random.Range(0.94f, 1.09f)); DarksynthMusic.Instance?.Duck(0.65f); }
        public void PlayBulletRicochet() { Play(_bulletRicochet, 0.94f, Random.Range(0.92f, 1.16f)); DarksynthMusic.Instance?.Duck(0.70f); }
        public void PlayDash() => Play(_dash, 0.68f, Random.Range(0.94f, 1.10f));
        public void PlayDragonSlash() { Play(_dragonSlash, 0.95f, 1.05f); DarksynthMusic.Instance?.Duck(0.32f); }
        public void PlayDragonSlayer() { Play(_dragonSlayer, 1.0f, 0.85f); DarksynthMusic.Instance?.Duck(0.18f); }
        public void PlayHeroDeath() { Play(_heroDeath, 1.0f, 1.0f); DarksynthMusic.Instance?.Duck(0.12f); }
        public void PlayEnemyDeath() => Play(_enemyDeath, 0.78f, Random.Range(0.84f, 1.22f));
        public void PlayBossDeath() { Play(_bossDeath, 1.0f, 0.88f); DarksynthMusic.Instance?.Duck(0.20f); }
        public void PlayBossIntro() { Play(_bossIntro, 0.92f, 0.78f); DarksynthMusic.Instance?.Duck(0.35f); }
        public void PlayUiClick() => Play(_uiClick, 0.50f, Random.Range(0.98f, 1.05f));
        public void PlayCrowdCheer() => Play(_crowdCheer, 0.76f, Random.Range(0.92f, 1.08f));
        public void PlayGoldPickup() => Play(_goldPickup, 0.82f, Random.Range(0.96f, 1.12f));
        public void PlayUpgradeBuy() => Play(_upgradeBuy, 0.88f, 1.0f);
        public void PlayCarPassBy() => Play(_carPassBy, 0.56f, Random.Range(0.90f, 1.12f));

        private static AudioClip MakeCarPassBy(float dur, float vol)
        {
            int n = (int)(SR * dur);
            var d = new float[n];
            uint rng = 918273u;
            float lp = 0f, ph1 = 0f, ph2 = 0f;
            for (int i = 0; i < n; i++)
            {
                float p = (float)i / n;
                // Smooth Doppler volume bell peaking as the cyber-car passes center screen!
                float env = Mathf.Pow(Mathf.Sin(p * Mathf.PI), 1.6f);
                // Doppler pitch drop (approaching high -> receding low!)
                float freq = Mathf.Lerp(172f, 68f, Mathf.Pow(p, 0.85f));
                ph1 += 2f * Mathf.PI * freq / SR;
                ph2 += 2f * Mathf.PI * (freq * 1.505f) / SR;
                float engine = (Mathf.Sin(ph1) * 0.55f + Mathf.Sin(ph2) * 0.28f + Mathf.Sin(ph1 * 2f) * 0.18f);

                // Wet rain-tire asphalt swoosh
                rng = rng * 1664525u + 1013904223u;
                float w = (rng & 0xFFFF) / 32768f - 1f;
                lp += (w - lp) * Mathf.Lerp(0.18f, 0.05f, p);
                float tireSwoosh = (w - lp) * 0.42f + lp * 0.35f;

                d[i] = Mathf.Clamp((engine * 0.65f + tireSwoosh * 0.72f) * env * vol, -1f, 1f);
            }
            return Make("CarPassBy", d);
        }

        private static AudioClip Make(string n, float[] d) { var c = AudioClip.Create(n, d.Length, 1, SR, false); c.SetData(d, 0); return c; }

        private static AudioClip MakeRainLoop(float dur)
        {
            int n = (int)(SR * dur);
            var d = new float[n];
            uint rng = 556677u;
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                rng = rng * 1664525u + 1013904223u;
                float w = (rng & 0xFFFF) / 32768f - 1f;
                lp += (w - lp) * 0.14f;
                // Subtle soft raindrop patter spikes mixed into warm rain hiss
                float drop = ((rng & 0xFF) == 0) ? 0.35f : 0f;
                d[i] = Mathf.Clamp((w - lp) * 0.28f + lp * 0.22f + drop * 0.25f, -1f, 1f);
            }
            return Make("Rain", d);
        }

        private static AudioClip MakeFireballCast(float dur, float vol)
        {
            int n = (int)(SR * dur);
            var d = new float[n];
            uint rng = 334455u;
            float lp = 0f, ph = 0f;
            for (int i = 0; i < n; i++)
            {
                float p = (float)i / n;
                rng = rng * 1664525u + 1013904223u;
                float w = (rng & 0xFFFF) / 32768f - 1f;
                lp += (w - lp) * Mathf.Lerp(0.45f, 0.08f, p);
                ph += 2f * Mathf.PI * Mathf.Lerp(260f, 58f, Mathf.Pow(p, 0.45f)) / SR;
                float whoosh = lp * Mathf.Sin(Mathf.Min(1f, p * 2.2f) * Mathf.PI * 0.5f) * Mathf.Pow(1f - p, 1.2f);
                float thump = Mathf.Sin(ph) * Mathf.Exp(-p * 7.5f) * 0.65f;
                d[i] = Mathf.Clamp((float)System.Math.Tanh((whoosh * 1.4f + thump) * 1.35f) * vol, -1f, 1f);
            }
            return Make("FireCast", d);
        }

        private static AudioClip MakeFireballExplode(float dur, float vol)
        {
            int n = (int)(SR * dur);
            var d = new float[n];
            uint rng = 661122u;
            float lp = 0f, ph = 0f;
            for (int i = 0; i < n; i++)
            {
                float p = (float)i / n;
                rng = rng * 1664525u + 1013904223u;
                float w = (rng & 0xFFFF) / 32768f - 1f;
                lp += (w - lp) * Mathf.Lerp(0.50f, 0.06f, p);
                ph += 2f * Mathf.PI * Mathf.Lerp(140f, 34f, Mathf.Pow(p, 0.4f)) / SR;
                float boom = (Mathf.Sin(ph) * 0.85f + lp * 1.2f) * Mathf.Pow(1f - p, 1.5f);
                d[i] = Mathf.Clamp((float)System.Math.Tanh(boom * 1.8f) * vol, -1f, 1f);
            }
            return Make("FireExplode", d);
        }

        // Unmistakable, dramatic hero death SFX: steel shatter + vocal fall + deep noir bass drop!
        private static AudioClip MakeHeroFatalDeath(float dur, float vol)
        {
            int n = (int)(SR * dur);
            var d = new float[n];
            uint rng = 515253u;
            float phSub = 0f, phVoc = 0f, lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float p = (float)i / n;
                float t = (float)i / SR;
                phSub += 2f * Mathf.PI * Mathf.Lerp(180f, 36f, Mathf.Pow(p, 0.55f)) / SR;
                phVoc += 2f * Mathf.PI * Mathf.Lerp(260f, 78f, Mathf.Pow(p, 0.70f)) / SR;
                rng = rng * 1664525u + 1013904223u;
                float w = (rng & 0xFFFF) / 32768f - 1f;
                lp += (w - lp) * 0.18f;

                float clang = (Mathf.Sin(2f * Mathf.PI * 920f * t) + Mathf.Sin(2f * Mathf.PI * 1480f * t) * 0.6f) * Mathf.Exp(-p * 11f) * 0.45f;
                float voc = (Mathf.Sin(phVoc) * 0.65f + (2f * ((phVoc / (2f * Mathf.PI)) % 1f) - 1f) * 0.35f) * Mathf.Exp(-p * 3.2f) * 0.65f;
                float sub = Mathf.Sin(phSub) * Mathf.Pow(1f - p, 1.15f) * 0.95f;
                float thud = lp * Mathf.Exp(-p * 8f) * 0.80f;
                d[i] = Mathf.Clamp((float)System.Math.Tanh((clang + voc + sub + thud) * 1.45f) * vol, -1f, 1f);
            }
            return Make("HeroFatalDeath", d);
        }

        // Visceral synthesized character death vocal-collapse + thud SFX!
        private static AudioClip MakeDeathGroan(float dur, float vol, float startF, float endF)
        {
            int n = (int)(SR * dur);
            var d = new float[n];
            uint rng = 918273u;
            float ph = 0f, lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float p = (float)i / n;
                float f = Mathf.Lerp(startF, endF, Mathf.Pow(p, 0.65f));
                ph += 2f * Mathf.PI * f / SR;
                rng = rng * 1664525u + 1013904223u;
                float w = (rng & 0xFFFF) / 32768f - 1f;
                lp += (w - lp) * 0.16f;
                // Formant-like rough vocal fall + body collapse thud
                float saw = 2f * ((ph / (2f * Mathf.PI)) % 1f) - 1f;
                float vocal = (Mathf.Sin(ph) * 0.6f + saw * 0.35f) * Mathf.Sin(Mathf.Min(1f, p * 4f) * Mathf.PI * 0.5f);
                float impact = lp * Mathf.Exp(-p * 10f) * 0.9f;
                d[i] = Mathf.Clamp((float)System.Math.Tanh((vocal + impact) * 1.5f) * Mathf.Pow(1f - p, 1.35f) * vol, -1f, 1f);
            }
            return Make("DeathSfx", d);
        }

        private static AudioClip MakeKatanaShing(float dur, float vol)
        {
            int n = (int)(SR * dur);
            var d = new float[n];
            uint rng = 12345u;
            float lp = 0f, ph = 0f;
            for (int i = 0; i < n; i++)
            {
                float p = (float)i / n;
                rng = rng * 1664525u + 1013904223u;
                float w = (rng & 0xFFFF) / 32768f - 1f;
                lp += (w - lp) * Mathf.Lerp(0.55f, 0.10f, p);
                ph += 2f * Mathf.PI * Mathf.Lerp(3200f, 1400f, p) / SR;
                d[i] = (lp * 0.7f + Mathf.Sin(ph) * 0.35f) * Mathf.Sin(p * Mathf.PI) * vol;
            }
            return Make("Shing", d);
        }

        private static AudioClip MakeSwordBlock(float dur, float vol)
        {
            int n = (int)(SR * dur);
            var d = new float[n];
            uint rng = 773311u;
            for (int i = 0; i < n; i++)
            {
                float p = (float)i / n;
                float t = (float)i / SR;
                rng = rng * 1664525u + 1013904223u;
                float sparkNoise = ((rng & 0xFFFF) / 32768f - 1f) * Mathf.Exp(-p * 26f) * 0.85f;
                float ring = Mathf.Sin(2f * Mathf.PI * 1120f * t) * 0.36f
                           + Mathf.Sin(2f * Mathf.PI * 1890f * t) * 0.34f
                           + Mathf.Sin(2f * Mathf.PI * 2970f * t) * 0.28f
                           + Mathf.Sin(2f * Mathf.PI * 4410f * t) * 0.20f;
                float punch = Mathf.Sin(2f * Mathf.PI * 260f * t) * Mathf.Exp(-p * 18f) * 0.40f;
                float env = Mathf.Pow(1f - p, 1.9f);
                d[i] = Mathf.Clamp((float)System.Math.Tanh((ring * env + sparkNoise + punch) * 1.55f) * vol, -1f, 1f);
            }
            return Make("SwordBlock", d);
        }

        private static AudioClip MakeBulletRicochet(float dur, float vol)
        {
            int n = (int)(SR * dur);
            var d = new float[n];
            float phWhine = 0f;
            for (int i = 0; i < n; i++)
            {
                float p = (float)i / n;
                float t = (float)i / SR;
                float ping = (Mathf.Sin(2f * Mathf.PI * 2680f * t) * 0.45f
                           + Mathf.Sin(2f * Mathf.PI * 4120f * t) * 0.38f) * Mathf.Exp(-p * 14f);
                float whineFreq = Mathf.Lerp(1750f, 3650f, Mathf.Pow(p, 0.55f)) + Mathf.Sin(t * 95f) * 120f;
                phWhine += 2f * Mathf.PI * whineFreq / SR;
                float whine = Mathf.Sin(phWhine) * Mathf.Sin(Mathf.Min(1f, p * 4f) * Mathf.PI * 0.5f) * Mathf.Pow(1f - p, 1.5f) * 0.58f;
                d[i] = Mathf.Clamp((ping + whine) * vol, -1f, 1f);
            }
            return Make("BulletRicochet", d);
        }

        private static AudioClip MakeSlashCrunch(float dur, float vol)
        {
            int n = (int)(SR * dur);
            var d = new float[n];
            uint rng = 889911u;
            float ph = 0f;
            for (int i = 0; i < n; i++)
            {
                float p = (float)i / n;
                ph += 2f * Mathf.PI * Mathf.Lerp(210f, 42f, Mathf.Pow(p, 0.4f)) / SR;
                rng = rng * 1664525u + 1013904223u;
                float noise = ((rng & 0xFFFF) / 32768f - 1f) * Mathf.Exp(-p * 9f) * 0.65f;
                d[i] = Mathf.Clamp((Mathf.Sin(ph) * 0.85f + noise) * Mathf.Pow(1f - p, 1.8f) * vol, -1f, 1f);
            }
            return Make("Crunch", d);
        }

        // Lively street-crowd roar + excited whistle + clapping swell when approaching spectators!
        private static AudioClip MakeCrowdCheer(float dur, float vol)
        {
            int n = (int)(SR * dur);
            var d = new float[n];
            uint rng = 442299u;
            float bp1 = 0f, bp2 = 0f, lp = 0f;
            float whistlePh = 0f;
            for (int i = 0; i < n; i++)
            {
                float p = (float)i / n;
                float t = (float)i / SR;
                rng = rng * 1664525u + 1013904223u;
                float w = (rng & 0xFFFF) / 32768f - 1f;
                // Band-passed vocal crowd formant roar (~400Hz-1400Hz)
                lp += (w - lp) * 0.12f;
                bp1 += (lp - bp1) * 0.045f;
                float crowd = (lp - bp1) * 2.4f;
                // Layered excited crowd voices ("Ooooh / Heyyy!")
                float voices = Mathf.Sin(2f * Mathf.PI * (310f + 55f * Mathf.Sin(t * 4.2f)) * t) * 0.14f
                             + Mathf.Sin(2f * Mathf.PI * (465f + 40f * Mathf.Sin(t * 5.8f + 1.2f)) * t) * 0.12f
                             + Mathf.Sin(2f * Mathf.PI * (615f + 35f * Mathf.Sin(t * 3.6f + 2.1f)) * t) * 0.10f;
                // Clap bursts rhythmic modulation
                float claps = (Mathf.Sin(t * 28f) > 0.65f ? 1f : 0.25f) * (w - lp) * 0.35f;
                bp2 += (claps - bp2) * 0.22f;
                // Short celebratory street whistle near peak
                float whEnv = (p > 0.18f && p < 0.56f) ? Mathf.Sin(((p - 0.18f) / 0.38f) * Mathf.PI) : 0f;
                whistlePh += 2f * Mathf.PI * Mathf.Lerp(1680f, 2240f, p) / SR;
                float whistle = Mathf.Sin(whistlePh) * whEnv * 0.24f;

                float env = Mathf.Sin(Mathf.Min(1f, p * 3.8f) * Mathf.PI * 0.5f) * Mathf.Pow(1f - p, 0.85f);
                d[i] = Mathf.Clamp((float)System.Math.Tanh((crowd + voices * 0.8f + bp2 + whistle) * 1.15f) * env * vol, -1f, 1f);
            }
            return Make("CrowdCheer", d);
        }

        // Crisp double-chime Ottoman gold coin pickup SFX!
        private static AudioClip MakeGoldCoinChime(float dur, float vol)
        {
            int n = (int)(SR * dur);
            var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float p = (float)i / n;
                float t = (float)i / SR;
                float c1 = (Mathf.Sin(2f * Mathf.PI * 1980f * t) + 0.5f * Mathf.Sin(2f * Mathf.PI * 3960f * t)) * Mathf.Exp(-p * 14f);
                float c2 = p > 0.22f
                    ? (Mathf.Sin(2f * Mathf.PI * 2640f * t) + 0.45f * Mathf.Sin(2f * Mathf.PI * 5280f * t)) * Mathf.Exp(-(p - 0.22f) * 11f)
                    : 0f;
                d[i] = Mathf.Clamp((c1 * 0.55f + c2 * 0.70f) * vol, -1f, 1f);
            }
            return Make("GoldChime", d);
        }

        // Triumphant forged-blade upgrade fanfare chord!
        private static AudioClip MakeUpgradeFanfare(float dur, float vol)
        {
            int n = (int)(SR * dur);
            var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float p = (float)i / n;
                float t = (float)i / SR;
                float s1 = Mathf.Sin(2f * Mathf.PI * 523.25f * t) * Mathf.Exp(-p * 6f);
                float s2 = p > 0.14f ? Mathf.Sin(2f * Mathf.PI * 659.25f * t) * Mathf.Exp(-(p - 0.14f) * 5.5f) : 0f;
                float s3 = p > 0.28f ? (Mathf.Sin(2f * Mathf.PI * 783.99f * t) + 0.4f * Mathf.Sin(2f * Mathf.PI * 1568f * t)) * Mathf.Exp(-(p - 0.28f) * 5f) : 0f;
                d[i] = Mathf.Clamp((s1 * 0.4f + s2 * 0.45f + s3 * 0.55f) * vol, -1f, 1f);
            }
            return Make("UpgradeFanfare", d);
        }

        private static AudioClip MakeMetallicClang(float dur, float vol)
        {
            int n = (int)(SR * dur);
            var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float p = (float)i / n, t = (float)i / SR;
                float s = Mathf.Sin(2f * Mathf.PI * 1680f * t) * 0.45f
                        + Mathf.Sin(2f * Mathf.PI * 2410f * t) * 0.35f
                        + Mathf.Sin(2f * Mathf.PI * 3520f * t) * 0.25f;
                d[i] = s * Mathf.Pow(1f - p, 2.4f) * vol;
            }
            return Make("Clang", d);
        }

        private static AudioClip MakeDashWhoosh(float dur, float vol)
        {
            int n = (int)(SR * dur);
            var d = new float[n];
            uint rng = 223344u;
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float p = (float)i / n;
                rng = rng * 1664525u + 1013904223u;
                float w = (rng & 0xFFFF) / 32768f - 1f;
                lp += (w - lp) * Mathf.Lerp(0.05f, 0.38f, p);
                d[i] = lp * Mathf.Sin(p * Mathf.PI) * vol * 1.6f;
            }
            return Make("Dash", d);
        }

        private static AudioClip MakeAnimeBassDrop(float dur, float vol)
        {
            int n = (int)(SR * dur);
            var d = new float[n];
            float ph = 0f;
            for (int i = 0; i < n; i++)
            {
                float p = (float)i / n;
                float f = Mathf.Lerp(160f, 34f, Mathf.Pow(p, 0.45f));
                ph += 2f * Mathf.PI * f / SR;
                float dist = (float)System.Math.Tanh(Mathf.Sin(ph) * 2.4f);
                d[i] = dist * Mathf.Pow(1f - p, 1.3f) * vol;
            }
            return Make("BassDrop", d);
        }
    }
}
