using System.IO;
using UnityEditor;
using UnityEngine;

public static class AudioWavGenerator
{
    private const int SampleRate = 22050;
    private const string OutputFolder = "Assets/Audio";

    [MenuItem("CoreSurvival/Generate Audio Files")]
    public static void GenerateAll()
    {
        if (!Directory.Exists(OutputFolder))
            Directory.CreateDirectory(OutputFolder);

        WriteWav("bgm_gameplay.wav", GenerateBgm(16f));
        WriteWav("sfx_shoot.wav", GenerateShoot());
        WriteWav("sfx_enemy_hit.wav", GenerateEnemyHit());
        WriteWav("sfx_enemy_die.wav", GenerateEnemyDie());
        WriteWav("sfx_player_hit.wav", GeneratePlayerHit());
        WriteWav("sfx_dash.wav", GenerateDash());
        WriteWav("sfx_pickup.wav", GeneratePickup());
        WriteWav("sfx_levelup.wav", GenerateLevelUp());
        WriteWav("sfx_win.wav", GenerateWin());
        WriteWav("sfx_lose.wav", GenerateLose());

        AssetDatabase.Refresh();
        Debug.Log("Semua file BGM & SFX berhasil dibuat di Assets/Audio/!");
    }

    private static float[] GenerateBgm(float duration)
    {
        int total = Mathf.RoundToInt(SampleRate * duration);
        float[] samples = new float[total];

        // Progresi akor A minor (Am - F - C - G) x 2 putaran @ 120 BPM
        float[] bassNotes = { 110.00f, 87.31f, 130.81f, 98.00f };
        float[][] arpNotes =
        {
            new[] { 220.00f, 261.63f, 329.63f, 440.00f }, // Am
            new[] { 174.61f, 220.00f, 261.63f, 349.23f }, // F
            new[] { 261.63f, 329.63f, 392.00f, 523.25f }, // C
            new[] { 196.00f, 246.94f, 293.66f, 392.00f }  // G
        };

        float stepDur = 0.25f;
        float barDur = 2.0f;
        System.Random rng = new System.Random(42);

        for (int i = 0; i < total; i++)
        {
            float t = (float)i / SampleRate;
            int barIndex = Mathf.FloorToInt(t / barDur) % bassNotes.Length;
            float barT = t % barDur;
            int stepIndex = Mathf.FloorToInt(barT / stepDur);
            float stepT = barT % stepDur;

            float bassFreq = bassNotes[barIndex];
            float beatT = t % 0.5f;
            float bassEnv = Mathf.Exp(-beatT * 4.5f) * Mathf.Clamp01(beatT / 0.01f);
            float bass = (Mathf.Sin(2f * Mathf.PI * bassFreq * beatT) * 0.75f +
                          Triangle(bassFreq * beatT) * 0.25f) * bassEnv * 0.28f;

            float arpFreq = arpNotes[barIndex][stepIndex % 4];
            float arpEnv = Mathf.Exp(-stepT * 7.5f) * Mathf.Clamp01(stepT / 0.01f);
            float arp = (Mathf.Sin(2f * Mathf.PI * arpFreq * stepT) * 0.6f +
                         Triangle(arpFreq * stepT) * 0.4f) * arpEnv * 0.16f;

            float hat = 0f;
            if (stepIndex % 2 == 1)
            {
                float hatEnv = Mathf.Exp(-stepT * 55f);
                hat = ((float)rng.NextDouble() * 2f - 1f) * hatEnv * 0.035f;
            }

            float loopFade = 1f;
            if (t < 0.02f) loopFade = t / 0.02f;
            else if (t > duration - 0.02f) loopFade = (duration - t) / 0.02f;

            samples[i] = Mathf.Clamp((bass + arp + hat) * loopFade, -0.9f, 0.9f);
        }

        return samples;
    }

    private static float[] GenerateShoot()
    {
        float dur = 0.11f;
        int total = Mathf.RoundToInt(SampleRate * dur);
        float[] samples = new float[total];
        float phase = 0f;

        for (int i = 0; i < total; i++)
        {
            float t = (float)i / total;
            float freq = Mathf.Lerp(920f, 200f, t * t);
            phase += freq / SampleRate;
            float env = (1f - t) * (1f - t);
            samples[i] = (Mathf.Sin(2f * Mathf.PI * phase) * 0.6f + Triangle(phase) * 0.4f) * env * 0.45f;
        }
        return samples;
    }

    private static float[] GenerateEnemyHit()
    {
        float dur = 0.06f;
        int total = Mathf.RoundToInt(SampleRate * dur);
        float[] samples = new float[total];
        float phase = 0f;
        System.Random rng = new System.Random(1);

        for (int i = 0; i < total; i++)
        {
            float t = (float)i / total;
            float freq = Mathf.Lerp(320f, 120f, t);
            phase += freq / SampleRate;
            float env = 1f - t;
            float noise = ((float)rng.NextDouble() * 2f - 1f) * 0.25f;
            samples[i] = (Mathf.Sin(2f * Mathf.PI * phase) * 0.75f + noise) * env * 0.45f;
        }
        return samples;
    }

    private static float[] GenerateEnemyDie()
    {
        float dur = 0.22f;
        int total = Mathf.RoundToInt(SampleRate * dur);
        float[] samples = new float[total];
        float phase = 0f;
        System.Random rng = new System.Random(2);

        for (int i = 0; i < total; i++)
        {
            float t = (float)i / total;
            float freq = Mathf.Lerp(210f, 45f, t);
            phase += freq / SampleRate;
            float env = Mathf.Pow(1f - t, 1.8f);
            float noise = ((float)rng.NextDouble() * 2f - 1f) * 0.45f;
            samples[i] = (Mathf.Sin(2f * Mathf.PI * phase) * 0.55f + noise) * env * 0.55f;
        }
        return samples;
    }

    private static float[] GeneratePlayerHit()
    {
        float dur = 0.24f;
        int total = Mathf.RoundToInt(SampleRate * dur);
        float[] samples = new float[total];
        float phase = 0f;
        System.Random rng = new System.Random(3);

        for (int i = 0; i < total; i++)
        {
            float t = (float)i / total;
            float freq = Mathf.Lerp(160f, 55f, t);
            phase += freq / SampleRate;
            float env = Mathf.Pow(1f - t, 1.4f);
            float saw = 2f * (phase - Mathf.Floor(phase + 0.5f));
            float noise = ((float)rng.NextDouble() * 2f - 1f) * 0.25f;
            samples[i] = (saw * 0.55f + noise) * env * 0.55f;
        }
        return samples;
    }

    private static float[] GenerateDash()
    {
        float dur = 0.16f;
        int total = Mathf.RoundToInt(SampleRate * dur);
        float[] samples = new float[total];
        System.Random rng = new System.Random(4);
        float prev = 0f;

        for (int i = 0; i < total; i++)
        {
            float t = (float)i / total;
            float env = Mathf.Sin(t * Mathf.PI);
            float raw = (float)rng.NextDouble() * 2f - 1f;
            prev = Mathf.Lerp(prev, raw, Mathf.Lerp(0.12f, 0.35f, t));
            samples[i] = prev * env * 0.6f;
        }
        return samples;
    }

    private static float[] GeneratePickup() =>
        GenerateSequence(new[] { 659.25f, 987.77f }, 0.07f, 0.4f);

    private static float[] GenerateLevelUp() =>
        GenerateSequence(new[] { 523.25f, 659.25f, 783.99f, 1046.50f }, 0.10f, 0.42f);

    private static float[] GenerateWin() =>
        GenerateSequence(new[] { 523.25f, 659.25f, 783.99f, 1046.50f, 1318.51f }, 0.14f, 0.42f);

    private static float[] GenerateLose() =>
        GenerateSequence(new[] { 392.00f, 349.23f, 329.63f, 261.63f }, 0.16f, 0.42f);

    private static float[] GenerateSequence(float[] freqs, float noteDur, float volume)
    {
        int noteSamples = Mathf.RoundToInt(SampleRate * noteDur);
        float[] samples = new float[noteSamples * freqs.Length];

        for (int n = 0; n < freqs.Length; n++)
        {
            float freq = freqs[n];
            for (int i = 0; i < noteSamples; i++)
            {
                float t = (float)i / SampleRate;
                float u = (float)i / noteSamples;
                float env = Mathf.Clamp01(u / 0.06f) * Mathf.Exp(-u * 2.8f);
                float wave = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.7f + Triangle(freq * t) * 0.3f;
                samples[n * noteSamples + i] = wave * env * volume;
            }
        }
        return samples;
    }

    private static float Triangle(float phase)
    {
        float p = phase - Mathf.Floor(phase);
        return 4f * Mathf.Abs(p - 0.5f) - 1f;
    }

    private static void WriteWav(string fileName, float[] samples)
    {
        string path = Path.Combine(OutputFolder, fileName);
        int dataSize = samples.Length * 2;

        using (FileStream fs = new FileStream(path, FileMode.Create))
        using (BinaryWriter bw = new BinaryWriter(fs))
        {
            bw.Write(new[] { 'R', 'I', 'F', 'F' });
            bw.Write(36 + dataSize);
            bw.Write(new[] { 'W', 'A', 'V', 'E' });
            bw.Write(new[] { 'f', 'm', 't', ' ' });
            bw.Write(16);
            bw.Write((short)1);
            bw.Write((short)1);
            bw.Write(SampleRate);
            bw.Write(SampleRate * 2);
            bw.Write((short)2);
            bw.Write((short)16);
            bw.Write(new[] { 'd', 'a', 't', 'a' });
            bw.Write(dataSize);

            foreach (float s in samples)
            {
                short pcm = (short)Mathf.Clamp(Mathf.RoundToInt(s * 32767f), short.MinValue, short.MaxValue);
                bw.Write(pcm);
            }
        }
    }
}