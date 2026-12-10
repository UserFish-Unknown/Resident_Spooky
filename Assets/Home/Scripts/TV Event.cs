using System.Collections;
using UnityEngine;

public class TVEvent : MonoBehaviour
{
    [Header("What it controls")]
    public AudioSource staticSource;    // the TV's looping static
    public AudioSource musicSource;     // a SEPARATE object with the creepy music (Loop on, Play On Awake off)
    public Behaviour screenFlicker;     // your TVFlicker component
    public Renderer screen;             // TV_Screen
    public Light glow;                  // optional: TV_Glow

    [Header("The event")]
    public int eventDay = 4;
    public AudioClip childVoice;        // "when will you see?"
    public string subtitle = "when will you see?";
    public float silenceSeconds = 2.5f;
    public float musicFadeIn = 3f;
    public float voiceDelay = 4f;
    [Range(0f, 1f)] public float musicLoud = 0.5f;
    [Range(0f, 1f)] public float musicSubtle = 0.12f;
    public float glowAfter = 0.3f;

    const string Key = "tvEvent";
    bool running;

    bool AfterEvent
    {
        get { return StoryState.Day > eventDay || (StoryState.Day == eventDay && StoryState.IsDoneToday(Key)); }
    }

    void Start()
    {
        if (AfterEvent) MusicMode();
        else if (musicSource != null) musicSource.Stop();
    }

    public void PlayEvent()
    {
        if (running || AfterEvent) return;
        StartCoroutine(Sequence());
    }

    // How the TV behaves for the rest of the game
    void MusicMode()
    {
        if (staticSource != null) staticSource.Stop();
        if (screenFlicker != null) screenFlicker.enabled = false;
        SetScreen(new Color(0.03f, 0.06f, 0.12f));
        if (glow != null) { glow.enabled = true; glow.intensity = glowAfter; glow.color = new Color(0.3f, 0.4f, 0.8f); }
        if (musicSource != null)
        {
            musicSource.loop = true;
            musicSource.volume = musicSubtle;
            if (!musicSource.isPlaying) musicSource.Play();
        }
    }

    IEnumerator Sequence()
    {
        running = true;
        StoryState.MarkDone(Key);          // remembered, so the music stays on afterwards

        if (staticSource != null) staticSource.Stop();
        if (screenFlicker != null) screenFlicker.enabled = false;
        SetScreen(Color.black);
        if (glow != null) glow.enabled = false;
        yield return new WaitForSeconds(silenceSeconds);

        if (musicSource != null) { musicSource.loop = true; musicSource.volume = 0f; musicSource.Play(); }
        yield return FadeMusic(musicLoud, musicFadeIn);
        yield return new WaitForSeconds(voiceDelay);

        float len = childVoice != null ? childVoice.length : 2.5f;
        PlayVoice();
        Subtitles.Show(subtitle, len + 0.5f);
        yield return new WaitForSeconds(len + 1f);

        yield return FadeMusic(musicSubtle, 3f);
        MusicMode();
        running = false;
    }

    IEnumerator FadeMusic(float target, float seconds)
    {
        if (musicSource == null) yield break;
        float start = musicSource.volume;
        for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(0.01f, seconds))
        {
            musicSource.volume = Mathf.Lerp(start, target, t);
            yield return null;
        }
        musicSource.volume = target;
    }

    void SetScreen(Color c)
    {
        if (screen == null) return;
        var m = screen.material;
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", c);
    }

    void PlayVoice()
    {
        if (childVoice == null) return;
        var go = new GameObject("ChildVoice");
        go.transform.position = transform.position;
        var src = go.AddComponent<AudioSource>();
        src.clip = childVoice;
        src.spatialBlend = 1f;
        src.minDistance = 8f;      // loud enough to hear anywhere in the apartment
        src.maxDistance = 40f;
        src.Play();
        Destroy(go, childVoice.length + 0.5f);
    }
}