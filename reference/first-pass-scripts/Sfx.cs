using System.Collections.Generic;
using UnityEngine;

namespace LuckyDice
{
    /// <summary>Tiny procedural sound effects, so the game ships with no audio files.</summary>
    public static class Sfx
    {
        static AudioSource source;
        static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

        public static void Init(GameObject host)
        {
            source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.volume = 0.6f;
        }

        public static void Roll(int value) { Play("roll" + value, 0.09f, 0.35f, 300f + value * 80f); }
        public static void Hit() { Play("hit", 0.07f, 0.25f, 190f, 120f); }
        public static void Hurt() { Play("hurt", 0.12f, 0.4f, 110f, 80f); }
        public static void Jackpot() { Play("jackpot", 0.14f, 0.4f, 523f, 659f, 784f, 1047f); }
        public static void Buy() { Play("buy", 0.07f, 0.35f, 660f, 880f); }
        public static void Deny() { Play("deny", 0.1f, 0.3f, 150f); }
        public static void Win() { Play("win", 0.18f, 0.4f, 523f, 659f, 784f, 1047f, 1319f); }
        public static void Lose() { Play("lose", 0.22f, 0.4f, 392f, 330f, 262f, 196f); }

        static void Play(string key, float segDur, float vol, params float[] freqs)
        {
            if (source == null) return;
            AudioClip clip;
            if (!cache.TryGetValue(key, out clip) || clip == null)
            {
                clip = Build(key, freqs, segDur, vol);
                cache[key] = clip;
            }
            source.PlayOneShot(clip);
        }

        static AudioClip Build(string name, float[] freqs, float segDur, float vol)
        {
            const int rate = 44100;
            int per = Mathf.Max(1, (int)(rate * segDur));
            var data = new float[per * freqs.Length];
            for (int s = 0; s < freqs.Length; s++)
            {
                for (int i = 0; i < per; i++)
                {
                    float t = i / (float)rate;
                    float env = Mathf.Exp(-6f * i / per);
                    data[s * per + i] = Mathf.Sin(2f * Mathf.PI * freqs[s] * t) * env * vol;
                }
            }
            var clip = AudioClip.Create(name, data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
