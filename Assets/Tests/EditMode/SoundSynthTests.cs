using NUnit.Framework;

public class SoundSynthTests
{
    static void AssertClean(string name, float[] clip, float maxSeconds)
    {
        Assert.Greater(clip.Length, 0, name);
        Assert.LessOrEqual(clip.Length, (int)(maxSeconds * SoundSynth.SampleRate), name + " too long");
        float peak = 0f;
        foreach (float v in clip)
        {
            Assert.IsFalse(float.IsNaN(v) || float.IsInfinity(v), name + " has NaN/Inf");
            if (System.Math.Abs(v) > peak) peak = System.Math.Abs(v);
        }
        Assert.Greater(peak, 0.05f, name + " is silent");
        Assert.LessOrEqual(peak, 1.0f, name + " clips (>1.0)");
        // bat dau / ket thuc o ~0 de khong co tieng "tach"
        Assert.Less(System.Math.Abs(clip[0]), 0.01f, name + " starts with a click");
        Assert.Less(System.Math.Abs(clip[clip.Length - 1]), 0.01f, name + " ends with a click");
    }

    [Test] public void Select_IsClean() => AssertClean("select", SoundSynth.Select(), 0.3f);
    [Test] public void Deselect_IsClean() => AssertClean("deselect", SoundSynth.Deselect(), 0.3f);
    [Test] public void Click_IsClean() => AssertClean("click", SoundSynth.Click(), 0.3f);
    [Test] public void Confirm_IsClean() => AssertClean("confirm", SoundSynth.Confirm(), 0.3f);
    [Test] public void Take_IsClean() => AssertClean("take", SoundSynth.Take(), 1f);
    [Test] public void Hint_IsClean() => AssertClean("hint", SoundSynth.Hint(), 1.5f);
    [Test] public void Win_IsClean() => AssertClean("win", SoundSynth.Win(), 2f);
    [Test] public void Lose_IsClean() => AssertClean("lose", SoundSynth.Lose(), 2f);

    [Test]
    public void Music_LoopsSeamlesslyAndStaysQuiet()
    {
        var m = SoundSynth.Music();
        AssertClean("music", m, 30f);
        float peak = 0f;
        foreach (float v in m) if (System.Math.Abs(v) > peak) peak = System.Math.Abs(v);
        Assert.Less(peak, 0.6f, "nhac nen qua to");
    }

    [Test]
    public void NoWhiteNoise_SignalIsSmooth()
    {
        // Nhieu trang = cac mau lien tiep nhay lung tung. Am thanh tong hop phai tron:
        // chenh lech giua hai mau ke nhau phai nho so voi bien do.
        var m = SoundSynth.Music();
        double sumDiff = 0, sumAbs = 0;
        for (int i = 1; i < m.Length; i++)
        {
            sumDiff += System.Math.Abs(m[i] - m[i - 1]);
            sumAbs += System.Math.Abs(m[i]);
        }
        Assert.Less(sumDiff / sumAbs, 0.3, "tin hieu co dac diem cua nhieu (khong tron)");
    }
}
