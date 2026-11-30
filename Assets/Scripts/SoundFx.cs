using UnityEngine;

namespace SkyDodge
{
    // Tiny synthesized sounds so the game needs no audio files.
    public static class SoundFx
    {
        static AudioClip coin;
        static AudioClip hit;
        static AudioClip start;

        public static void Coin() { Play(ref coin, 920f, 0.10f, 0.30f, 1.6f); }
        public static void Hit() { Play(ref hit, 180f, 0.22f, 0.45f, 0.45f); }
        public static void Start() { Play(ref start, 520f, 0.16f, 0.30f, 1.9f); }

        static void Play(ref AudioClip clip, float frequency, float duration, float volume, float sweep)
        {
            if (clip == null) clip = MakeTone(frequency, duration, sweep);
            AudioSource.PlayClipAtPoint(clip, Vector3.zero, volume);
        }

        static AudioClip MakeTone(float frequency, float duration, float sweep)
        {
            const int rate = 44100;
            int length = Mathf.Max(1, (int)(rate * duration));
            var data = new float[length];
            float phase = 0f;
            for (int i = 0; i < length; i++)
            {
                float t = i / (float)rate;
                float env = Mathf.Clamp01(1f - t / duration);
                phase += 2f * Mathf.PI * frequency * (1f + sweep * t) / rate;
                data[i] = Mathf.Sin(phase) * env * env * 0.4f;
            }
            var clip = AudioClip.Create("tone", length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
