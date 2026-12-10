using UnityEngine;

public class Subtitles : MonoBehaviour
{
    static Subtitles instance;
    string text = "";
    float until;
    GUIStyle style;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { instance = null; }

    public static void Show(string line, float seconds)
    {
        if (string.IsNullOrEmpty(line)) return;
        if (instance == null)
        {
            var go = new GameObject("Subtitles");
            instance = go.AddComponent<Subtitles>();
        }
        instance.text = line;
        instance.until = Time.time + seconds;
    }

    void OnGUI()
    {
        if (Time.time > until || string.IsNullOrEmpty(text)) return;
        GUI.depth = -500;
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label)
            { alignment = TextAnchor.MiddleCenter, fontSize = 26, fontStyle = FontStyle.Italic, wordWrap = true };
        }
        Rect r = new Rect(Screen.width * 0.15f, Screen.height - 110f, Screen.width * 0.7f, 70f);
        GUI.color = Color.black;
        GUI.Label(new Rect(r.x + 1.5f, r.y + 1.5f, r.width, r.height), text, style);
        GUI.color = Color.white;
        GUI.Label(r, text, style);
    }
}