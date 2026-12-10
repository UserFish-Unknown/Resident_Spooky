using System.Collections.Generic;
using UnityEngine;

public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance;
    public static bool Busy;                 // BedRoutine sets this during cutscenes

    public KeyCode interactKey = KeyCode.E;
    public float reach = 3.5f;

    readonly List<TaskSpot> spots = new List<TaskSpot>();
    Camera cam;
    TaskSpot lookSpot;
    DoorGate lookDoor;
    float held;
    string message = "";
    float messageUntil;
    GUIStyle bold, normal, centered;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { Instance = null; Busy = false; }

    void Awake() { Instance = this; }

    void Start()
    {
        spots.AddRange(FindObjectsByType<TaskSpot>(FindObjectsInactive.Include, FindObjectsSortMode.None));
        spots.Sort((a, b) => a.order.CompareTo(b.order));
    }

    bool Relevant(TaskSpot s)
    {
        return s != null && s.ActiveNow && (s.gameObject.activeInHierarchy || s.DoneToday);
    }

    public static bool AllDone(DayPhase phase)
    {
        if (Instance == null) return true;
        foreach (var s in Instance.spots)
        {
            if (s == null || !s.required) continue;
            if (s.phase != phase || !s.AppliesToday) continue;
            if (!s.gameObject.activeInHierarchy) continue;   // a hidden spot can't block you
            if (!s.DoneToday) return false;
        }
        return true;
    }

    Camera FindCam()
    {
        if (Camera.main != null) return Camera.main;
        var p = GameObject.Find("Player&Camera");
        return p != null ? p.GetComponentInChildren<Camera>() : null;
    }

    void Update()
    {
        lookSpot = null;
        lookDoor = null;
        if (Busy) { held = 0f; return; }

        if (cam == null) cam = FindCam();
        if (cam == null) return;

        RaycastHit hit;
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, reach, ~0, QueryTriggerInteraction.Ignore))
        {
            TaskSpot s = hit.collider.GetComponentInParent<TaskSpot>();
            if (s != null && s.ActiveNow && !s.DoneToday) lookSpot = s;
            else lookDoor = hit.collider.GetComponentInParent<DoorGate>();
        }

        if (lookSpot != null)
        {
            if (lookSpot.holdSeconds <= 0f)
            {
                held = 0f;
                if (Input.GetKeyDown(interactKey)) Complete(lookSpot);
            }
            else if (Input.GetKey(interactKey))
            {
                held += Time.deltaTime;
                if (held >= lookSpot.holdSeconds) { held = 0f; Complete(lookSpot); }
            }
            else held = 0f;
        }
        else
        {
            held = 0f;
            if (lookDoor != null && Input.GetKeyDown(interactKey))
            {
                string reason;
                if (lookDoor.CanOpen(out reason)) lookDoor.Toggle();
                else Say(reason);
            }
        }
    }

    void Complete(TaskSpot s)
    {
        StoryState.MarkDone(s.id);
        if (s.sound != null) AudioSource.PlayClipAtPoint(s.sound, s.transform.position);
        if (s.eventOnlyOnDay == 0 || s.eventOnlyOnDay == StoryState.Day) s.onComplete.Invoke();
    }

    void Say(string text) { message = text; messageUntil = Time.time + 2.5f; }

    void OnGUI()
    {
        if (Busy) return;
        if (bold == null)
        {
            bold = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold };
            normal = new GUIStyle(GUI.skin.label) { fontSize = 22 };
            centered = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        }

        float y = 20f;
        Shadowed(new Rect(24f, y, 700f, 34f),
            "Day " + StoryState.Day + (StoryState.Phase == DayPhase.Morning ? "  -  Morning" : "  -  Evening"), bold);
        y += 38f;
        foreach (var s in spots)
        {
            if (!Relevant(s)) continue;
            Shadowed(new Rect(24f, y, 700f, 30f),
                (s.DoneToday ? "[x]  " : "[  ]  ") + s.label + (s.required ? "" : "  (optional)"), normal);
            y += 30f;
        }

        GUI.color = new Color(1f, 1f, 1f, 0.7f);    // crosshair dot
        GUI.DrawTexture(new Rect(Screen.width / 2f - 2f, Screen.height / 2f - 2f, 4f, 4f), Texture2D.whiteTexture);
        GUI.color = Color.white;

        string prompt = lookSpot != null ? "E   " + lookSpot.prompt : (lookDoor != null ? "E   Door" : null);
        if (prompt != null)
            Shadowed(new Rect(0f, Screen.height - 200f, Screen.width, 40f), prompt, centered);

        if (lookSpot != null && lookSpot.holdSeconds > 0f && held > 0f)
        {
            float w = 240f, f = Mathf.Clamp01(held / lookSpot.holdSeconds);
            GUI.color = new Color(0f, 0f, 0f, 0.6f);
            GUI.DrawTexture(new Rect(Screen.width / 2f - w / 2f, Screen.height - 150f, w, 10f), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(Screen.width / 2f - w / 2f, Screen.height - 150f, w * f, 10f), Texture2D.whiteTexture);
        }

        if (Time.time < messageUntil)
            Shadowed(new Rect(0f, Screen.height * 0.35f, Screen.width, 40f), message, centered);
    }

    void Shadowed(Rect r, string text, GUIStyle st)
    {
        GUI.color = Color.black;
        GUI.Label(new Rect(r.x + 1.5f, r.y + 1.5f, r.width, r.height), text, st);
        GUI.color = Color.white;
        GUI.Label(r, text, st);
    }
}