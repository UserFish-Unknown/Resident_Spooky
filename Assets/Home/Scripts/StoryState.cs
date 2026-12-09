using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum DayPhase { Morning, Evening }

public static class StoryState
{
    public const int MaxDay = 5;

    public static int Day = 1;
    public static bool LeftHomeToday;          // false = morning, true = evening
    public static string HomeSceneName = "";
    public static event Action Changed;

    static bool reloadingForNextDay;
    static readonly HashSet<string> done = new HashSet<string>();

    public static DayPhase Phase
    {
        get { return LeftHomeToday ? DayPhase.Evening : DayPhase.Morning; }
    }

    public static string Key(string id, int day) { return "d" + day + "_" + id; }
    public static bool IsDone(string key) { return done.Contains(key); }
    public static bool IsDoneToday(string id) { return done.Contains(Key(id, Day)); }

    public static void MarkDone(string id)
    {
        done.Add(Key(id, Day));
        RaiseChanged();
    }

    public static void NextDay()
    {
        Day = Mathf.Min(Day + 1, MaxDay);
        LeftHomeToday = false;
        reloadingForNextDay = true;
    }

    public static void RaiseChanged() { if (Changed != null) Changed(); }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Init()
    {
        Day = 1;
        LeftHomeToday = false;
        HomeSceneName = "";
        reloadingForNextDay = false;
        done.Clear();
        Changed = null;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    // Leaving Home by any route (your teammate's SceneExit) means "I left today".
    static void OnSceneUnloaded(Scene scene)
    {
        if (scene.name != HomeSceneName) return;
        if (reloadingForNextDay) { reloadingForNextDay = false; return; }
        LeftHomeToday = true;
    }
}
