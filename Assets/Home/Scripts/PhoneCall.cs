using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PhoneCall : MonoBehaviour
{
    [Header("Sounds (all optional)")]
    public AudioClip dialTone;
    public AudioClip playerClip;        // you: "is the offer for the trip still open?"
    public AudioClip friendClip;        // optional reply

    [Header("Lines (shown as subtitles)")]
    public string playerLine = "Is the offer for the trip still open?";
    public string friendLine = "";      // leave empty to skip a reply

    [Header("Ending")]
    public float endHold = 4f;
    [TextArea] public string endText = "";   // optional closing line on the black screen
    public string loadSceneAfter = "";       // optional: a credits or menu scene

    bool running;
    float alpha;
    GUIStyle style;

    public void Begin()
    {
        if (!running) StartCoroutine(Call());
    }

    IEnumerator Call()
    {
        running = true;
        PlayerFreeze.Freeze();
        yield return new WaitForSeconds(0.8f);

        if (dialTone != null)
        {
            Play2D(dialTone);
            yield return new WaitForSeconds(Mathf.Min(dialTone.length, 5f));
        }
        else yield return new WaitForSeconds(2.5f);

        yield return Speak(playerLine, playerClip);

        if (!string.IsNullOrEmpty(friendLine) || friendClip != null)
        {
            yield return new WaitForSeconds(0.8f);
            yield return Speak(friendLine, friendClip);
        }

        yield return new WaitForSeconds(1.5f);
        for (float t = 0f; t < 1f; t += Time.deltaTime / 3f) { alpha = t; yield return null; }
        alpha = 1f;
        yield return new WaitForSeconds(endHold);

        if (!string.IsNullOrEmpty(loadSceneAfter)) SceneManager.LoadScene(loadSceneAfter);
    }

    IEnumerator Speak(string line, AudioClip clip)
    {
        float len = clip != null ? clip.length : 3f;
        if (clip != null) Play2D(clip);
        Subtitles.Show(line, len + 0.5f);
        yield return new WaitForSeconds(len + 0.8f);
    }

    void Play2D(AudioClip clip)
    {
        var go = new GameObject("CallSound");
        var src = go.AddComponent<AudioSource>();
        src.clip = clip;
        src.spatialBlend = 0f;
        src.Play();
        Destroy(go, clip.length + 0.5f);
    }

    void OnGUI()
    {
        if (alpha <= 0f) return;
        GUI.depth = -900;
        GUI.color = new Color(0f, 0f, 0f, alpha);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);

        if (alpha >= 1f && !string.IsNullOrEmpty(endText))
        {
            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label)
                { alignment = TextAnchor.MiddleCenter, fontSize = 30, wordWrap = true };
                style.normal.textColor = Color.white;
            }
            GUI.color = Color.white;
            GUI.Label(new Rect(Screen.width * 0.15f, Screen.height * 0.4f, Screen.width * 0.7f, 140f), endText, style);
        }
    }
}