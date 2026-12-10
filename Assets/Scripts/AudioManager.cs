using UnityEngine;

public enum Sfx { Select, Deselect, Take, Confirm, Click, Hint, Win, Lose }

/// <summary>Phat nhac nen va hieu ung am thanh (tao bang SoundSynth), am luong luu trong PlayerPrefs.</summary>
public class AudioManager : MonoBehaviour
{
    public const string KeyMusic = "Vol_Music", KeySfx = "Vol_Sfx";
    public const float DefaultMusic = 0.35f, DefaultSfx = 0.8f;

    private AudioSource music, sfx;
    private AudioClip[] clips;

    public float MusicVolume { get; private set; }
    public float SfxVolume { get; private set; }

    static AudioClip Make(string name, float[] data)
    {
        var clip = AudioClip.Create(name, data.Length, 1, SoundSynth.SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    void Awake()
    {
        clips = new AudioClip[8];
        clips[(int)Sfx.Select] = Make("select", SoundSynth.Select());
        clips[(int)Sfx.Deselect] = Make("deselect", SoundSynth.Deselect());
        clips[(int)Sfx.Take] = Make("take", SoundSynth.Take());
        clips[(int)Sfx.Confirm] = Make("confirm", SoundSynth.Confirm());
        clips[(int)Sfx.Click] = Make("click", SoundSynth.Click());
        clips[(int)Sfx.Hint] = Make("hint", SoundSynth.Hint());
        clips[(int)Sfx.Win] = Make("win", SoundSynth.Win());
        clips[(int)Sfx.Lose] = Make("lose", SoundSynth.Lose());

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        music = gameObject.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.loop = true;
        music.clip = Make("music", SoundSynth.Music());

        MusicVolume = PlayerPrefs.GetFloat(KeyMusic, DefaultMusic);
        SfxVolume = PlayerPrefs.GetFloat(KeySfx, DefaultSfx);
        music.volume = MusicVolume;
        sfx.volume = SfxVolume;
        music.Play();
    }

    public AudioClip GetClip(Sfx id) => clips[(int)id];

    public void Play(Sfx id)
    {
        if (sfx == null || SfxVolume <= 0f) return;
        sfx.PlayOneShot(clips[(int)id]);
    }

    public void SetMusicVolume(float v)
    {
        MusicVolume = Mathf.Clamp01(v);
        if (music != null) music.volume = MusicVolume;
        PlayerPrefs.SetFloat(KeyMusic, MusicVolume);
    }

    public void SetSfxVolume(float v)
    {
        SfxVolume = Mathf.Clamp01(v);
        if (sfx != null) sfx.volume = SfxVolume;
        PlayerPrefs.SetFloat(KeySfx, SfxVolume);
    }
}
