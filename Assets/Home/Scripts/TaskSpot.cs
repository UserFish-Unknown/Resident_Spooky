using UnityEngine;
using UnityEngine.Events;

public class TaskSpot : MonoBehaviour
{
    [Header("Which task")]
    public string id = "teeth";
    public string label = "Brush teeth";
    public string prompt = "Brush teeth";
    public DayPhase phase = DayPhase.Morning;
    public int firstDay = 1;
    public int lastDay = 5;
    public bool required = true;
    public int order = 0;

    [Header("How it works")]
    public float holdSeconds = 0f;       // 0 = one press, otherwise hold E this long
    public AudioClip sound;
    public int eventOnlyOnDay = 0;       // 0 = fire the event whenever it's done
    public UnityEvent onComplete;

    public bool AppliesToday { get { return StoryState.Day >= firstDay && StoryState.Day <= lastDay; } }
    public bool ActiveNow { get { return AppliesToday && StoryState.Phase == phase; } }
    public bool DoneToday { get { return StoryState.IsDoneToday(id); } }
}