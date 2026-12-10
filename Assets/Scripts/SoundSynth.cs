using System;

/// <summary>
/// Tao am thanh bang cong thuc (khong can tep am thanh). Chi dung song sin co bao hinh,
/// KHONG dung nhieu trang, de khong bi "re re". Moi clip bat dau va ket thuc o 0 de khong co tieng "tach".
/// </summary>
public static class SoundSynth
{
    public const int SampleRate = 44100;
    const double TwoPi = Math.PI * 2.0;

    /// <summary>Mot not: song sin truot tan so f0 -> f1, them hoa am bac 2, bao hinh tang nhanh va tat dan.</summary>
    public static float[] Note(float f0, float f1, float seconds, float gain, float decayTau, float overtone = 0.25f)
    {
        int n = (int)(seconds * SampleRate);
        var s = new float[n];
        double phase = 0.0;
        int attack = Math.Max(1, (int)(0.006f * SampleRate));
        int release = Math.Max(1, (int)(0.015f * SampleRate));
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SampleRate;
            double f = f0 + (f1 - f0) * (i / (double)n);
            phase += TwoPi * f / SampleRate;
            double v = Math.Sin(phase) + overtone * Math.Sin(2.0 * phase);
            double env = Math.Exp(-t / decayTau);
            if (i < attack) env *= i / (double)attack;
            if (i > n - release) env *= (n - i) / (double)release;
            s[i] = (float)(v * env * gain);
        }
        return s;
    }

    /// <summary>Tron <paramref name="src"/> vao <paramref name="dst"/> bat dau tu <paramref name="startSeconds"/>.</summary>
    public static void MixInto(float[] dst, float[] src, float startSeconds)
    {
        int offset = (int)(startSeconds * SampleRate);
        for (int i = 0; i < src.Length && offset + i < dst.Length; i++) dst[offset + i] += src[i];
    }

    static float[] Empty(float seconds) => new float[(int)(seconds * SampleRate)];

    public static float[] Select()   => Note(660f, 880f, 0.10f, 0.45f, 0.05f);
    public static float[] Deselect() => Note(520f, 380f, 0.09f, 0.40f, 0.05f);
    public static float[] Click()    => Note(900f, 900f, 0.05f, 0.30f, 0.02f, 0f);
    public static float[] Confirm()  => Note(260f, 200f, 0.12f, 0.55f, 0.06f, 0.4f);

    public static float[] Take()
    {
        var clip = Empty(0.45f);
        MixInto(clip, Note(420f, 1100f, 0.40f, 0.35f, 0.18f, 0.35f), 0f);
        MixInto(clip, Note(840f, 1500f, 0.30f, 0.15f, 0.12f, 0f), 0.05f);
        return clip;
    }

    public static float[] Hint()
    {
        var clip = Empty(0.7f);
        MixInto(clip, Note(988f, 988f, 0.35f, 0.40f, 0.20f), 0f);
        MixInto(clip, Note(1319f, 1319f, 0.45f, 0.40f, 0.25f), 0.12f);
        return clip;
    }

    public static float[] Win()
    {
        var clip = Empty(1.3f);
        float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };
        for (int i = 0; i < notes.Length; i++)
            MixInto(clip, Note(notes[i], notes[i], 0.5f, 0.35f, 0.25f, 0.3f), i * 0.16f);
        return clip;
    }

    public static float[] Lose()
    {
        var clip = Empty(1.4f);
        float[] notes = { 392f, 329.63f, 261.63f };
        for (int i = 0; i < notes.Length; i++)
            MixInto(clip, Note(notes[i], notes[i] * 0.98f, 0.6f, 0.35f, 0.3f, 0.2f), i * 0.3f);
        return clip;
    }

    /// <summary>Nhac nen 24 giay: 4 hop am (Am - F - C - G), moi hop 6 giay, em dem, nho dan o hai dau.</summary>
    public static float[] Music()
    {
        const float chordSeconds = 6f;
        float[][] chords =
        {
            new[] { 110.00f, 164.81f, 220.00f, 261.63f },
            new[] {  87.31f, 130.81f, 174.61f, 261.63f },
            new[] { 130.81f, 164.81f, 196.00f, 261.63f },
            new[] {  98.00f, 146.83f, 196.00f, 246.94f },
        };
        int perChord = (int)(chordSeconds * SampleRate);
        var s = new float[perChord * chords.Length];
        for (int c = 0; c < chords.Length; c++)
        {
            foreach (float f in chords[c])
            {
                double p1 = 0, p2 = 0;
                for (int i = 0; i < perChord; i++)
                {
                    p1 += TwoPi * f / SampleRate;
                    p2 += TwoPi * f * 1.004 / SampleRate;
                    double x = i / (double)perChord;
                    double env = Math.Sin(Math.PI * x); env *= env;           // 0 o hai dau, nho dan
                    double trem = 1.0 + 0.08 * Math.Sin(TwoPi * 0.25 * (c * chordSeconds + i / (double)SampleRate));
                    s[c * perChord + i] += (float)((Math.Sin(p1) + 0.6 * Math.Sin(p2)) * env * trem * 0.09);
                }
            }
        }
        return s;
    }
}
