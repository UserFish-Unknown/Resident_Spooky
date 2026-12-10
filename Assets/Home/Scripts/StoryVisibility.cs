using UnityEngine;

public class StoryVisibility : MonoBehaviour
{
    public enum When { Always, MorningOnly, EveningOnly }

    public GameObject target;          // the object to show/hide (use a CHILD of this one)
    public int fromDay = 1;
    public int toDay = 5;
    public When when = When.Always;
    public string showWhenDone = "";   // a task key like d2_bag
    public string hideWhenDone = "";   // a task key like d3_trash

    void OnEnable() { StoryState.Changed += Refresh; Refresh(); }
    void OnDisable() { StoryState.Changed -= Refresh; }
    void Start() { Refresh(); }

    void Refresh()
    {
        if (target == null) return;
        bool show = StoryState.Day >= fromDay && StoryState.Day <= toDay;
        if (show && when == When.MorningOnly) show = StoryState.Phase == DayPhase.Morning;
        if (show && when == When.EveningOnly) show = StoryState.Phase == DayPhase.Evening;
        if (show && showWhenDone != "") show = StoryState.IsDone(showWhenDone);
        if (show && hideWhenDone != "") show = !StoryState.IsDone(hideWhenDone);
        target.SetActive(show);
    }
}