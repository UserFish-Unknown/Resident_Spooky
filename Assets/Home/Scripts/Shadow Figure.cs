using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class ShadowFigure : MonoBehaviour
{
    public enum ShowPhase { Any, MorningOnly, EveningOnly }

    [Header("When it exists")]
    public string id = "shadow";
    public int appearsOnDay = 5;
    public int lastDay = 5;
    public ShowPhase showPhase = ShowPhase.MorningOnly;   // only matters in Home

    [Header("The figure")]
    public GameObject visual;            // a CHILD object: the model or placeholder
    public bool facePlayer = true;
    public float yawOffset = 0f;         // turn the model if it faces the wrong way

    [Header("When you get close")]
    public bool vanishOnApproach = true; // true: it vanishes in static. false: you can reach it
    public float triggerDistance = 2.5f;
    public AudioClip staticClip;
    public float vanishSeconds = 0.6f;
    public UnityEvent onReached;         // used when Vanish On Approach is off

    Camera cam;
    bool shown, finished;
    Renderer[] renderers;

    void Start()
    {
        if (visual == null)
        {
            Debug.LogError("ShadowFigure: assign the Visual child object.", this);
            enabled = false; return;
        }
        shown = ShouldShow();
        visual.SetActive(shown);
        if (shown) renderers = visual.GetComponentsInChildren<Renderer>(true);
        cam = FindCam();
    }

    bool ShouldShow()
    {
        if (StoryState.Day < appearsOnDay || StoryState.Day > lastDay) return false;
        if (showPhase == ShowPhase.MorningOnly && StoryState.Phase != DayPhase.Morning) return false;
        if (showPhase == ShowPhase.EveningOnly && StoryState.Phase != DayPhase.Evening) return false;
        if (StoryState.IsDoneToday("shadow_" + id)) return false;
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
        if (!shown || finished) return;
        if (cam == null) { cam = FindCam(); if (cam == null) return; }

        Vector3 to = visual.transform.position - cam.transform.position;
        to.y = 0f;

        if (facePlayer && to.sqrMagnitude > 0.01f)
            visual.transform.rotation =
                Quaternion.Euler(0f, Quaternion.LookRotation(-to).eulerAngles.y + yawOffset, 0f);

        if (to.magnitude <= triggerDistance)
        {
            finished = true;
            if (vanishOnApproach) StartCoroutine(Vanish());
            else onReached.Invoke();
        }
    }

    IEnumerator Vanish()
    {
        if (staticClip != null)
        {
            var go = new GameObject("ShadowStatic");
            go.transform.position = visual.transform.position;
            var src = go.AddComponent<AudioSource>();
            src.clip = staticClip;
            src.spatialBlend = 1f;
            src.minDistance = 4f;
            src.maxDistance = 30f;
            src.Play();
            Destroy(go, staticClip.length + 0.5f);
        }

        float end = Time.time + vanishSeconds;
        while (Time.time < end)                       // flicker in and out
        {
            bool on = Random.value > 0.5f;
            foreach (var r in renderers) if (r != null) r.enabled = on;
            yield return new WaitForSeconds(0.05f);
        }

        visual.SetActive(false);
        foreach (var r in renderers) if (r != null) r.enabled = true;
        StoryState.MarkDone("shadow_" + id);          // so it doesn't come back today
        shown = false;
    }
}