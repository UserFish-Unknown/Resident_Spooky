using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class BedRoutine : MonoBehaviour
{
    public enum StartMode { Auto, ForceMorning, ForceEvening }

    [Header("Markers (empty objects)")]
    public Transform bedPoint;        // on the mattress
    public Transform standPoint;      // open floor beside the bed
    public Transform lyingView;       // where your EYES are when lying in bed
    public Transform arrivalPoint;    // just inside the front door (used when coming home)
    public Transform faceTarget;      // optional: what you face after standing up

    [Header("Voice and sound")]
    public AudioClip[] wakeVoices;    // one per day (Day 1 = first slot)
    public AudioClip snoreClip;
    public AudioClip shatterClip;
    public Transform soundPosition;   // where the crash comes from (the window)
    [Range(0f, 1f)] public float volume = 1f;
    public int[] eventNights = { 1 }; // nights with snoring + glass

    [Header("Behaviour")]
    public float sleepRange = 3f;
    public KeyCode sleepKey = KeyCode.E;
    public bool sleepEnabled = true;
    public bool pausePlayerScripts = true;
    public UnityEvent onSleepEnd;

    [Header("Lying pose")]
    public Vector3 lyingCamEuler = new Vector3(-75f, 0f, 0f);
    public float lyingEyeHeight = 0.4f;   // only used if Lying View is empty

    [Header("Testing (applies on the first load of a Play session only)")]
    public StartMode startMode = StartMode.Auto;
    public int debugDay = 0;              // 0 = ignore

    enum State { Waking, LyingWaiting, Standing, Busy, Asleep }
    State state = State.Waking;

    static bool debugUsed;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { debugUsed = false; }

    Transform root;
    Camera cam;
    CharacterController controller;
    CapsuleCollider capsule;
    Rigidbody rb;
    bool rbWasKinematic;
    readonly List<MonoBehaviour> frozen = new List<MonoBehaviour>();

    Renderer[] bodyRenderers;
    bool[] rendererWas;

    Transform camParent;
    Vector3 camLocalPos, camLocalScale;
    Quaternion camLocalRot;

    Vector3 lyingEye, standFeet;
    Quaternion lyingRot;
    float lyingYaw, standYaw;

    float blackAlpha = 1f;
    string hintText = "";
    GUIStyle style;

    // ---------- setup ----------
    void Awake()
    {
        if (bedPoint == null || standPoint == null)
        {
            Debug.LogError("BedRoutine: assign Bed Point and Stand Point.", this);
            enabled = false; return;
        }

        GameObject p = GameObject.Find("Player&Camera");
        if (p == null) p = GameObject.FindWithTag("Player");
        if (p == null && Camera.main != null) p = Camera.main.transform.root.gameObject;
        if (p == null) { Debug.LogError("BedRoutine: could not find the player.", this); enabled = false; return; }

        root = p.transform;
        cam = p.GetComponentInChildren<Camera>();
        if (cam == null) cam = Camera.main;
        if (cam == null) { Debug.LogError("BedRoutine: no camera found.", this); enabled = false; return; }

        controller = p.GetComponentInChildren<CharacterController>();
        capsule = p.GetComponentInChildren<CapsuleCollider>();
        rb = p.GetComponentInChildren<Rigidbody>();

        bodyRenderers = p.GetComponentsInChildren<Renderer>(true);
        rendererWas = new bool[bodyRenderers.Length];
        for (int i = 0; i < bodyRenderers.Length; i++) rendererWas[i] = bodyRenderers[i].enabled;

        StoryState.HomeSceneName = gameObject.scene.name;
        if (!debugUsed)
        {
            debugUsed = true;
            if (debugDay > 0) StoryState.Day = Mathf.Clamp(debugDay, 1, StoryState.MaxDay);
            if (startMode == StartMode.ForceMorning) StoryState.LeftHomeToday = false;
            if (startMode == StartMode.ForceEvening) StoryState.LeftHomeToday = true;
        }

        if (lyingView != null) { lyingEye = lyingView.position; lyingYaw = lyingView.eulerAngles.y; }
        else { lyingEye = bedPoint.position + Vector3.up * lyingEyeHeight; lyingYaw = bedPoint.eulerAngles.y; }
        lyingRot = Quaternion.Euler(lyingCamEuler.x, lyingYaw, lyingCamEuler.z);

        Vector3 look = (faceTarget != null ? faceTarget.position : Vector3.zero) - standPoint.position;
        look.y = 0f;
        standYaw = look.sqrMagnitude > 0.01f
            ? Quaternion.LookRotation(look).eulerAngles.y
            : standPoint.eulerAngles.y;

        if (pausePlayerScripts)
        {
            foreach (var m in p.GetComponentsInChildren<MonoBehaviour>())
            {
                if (m == null || !m.enabled) continue;
                string ns = m.GetType().Namespace;
                if (ns != null && (ns.StartsWith("Unity") || ns.StartsWith("Cinemachine"))) continue;
                frozen.Add(m);
            }
        }

        bool evening = StoryState.Phase == DayPhase.Evening;
        Debug.Log("BedRoutine: Day " + StoryState.Day +
                  (evening ? " EVENING (arriving home)" : " MORNING (waking up)") + " | player=" + root.name);

        Freeze();

        if (evening)
        {
            Vector3 spawn = arrivalPoint != null ? arrivalPoint.position : standPoint.position;
            float yaw = arrivalPoint != null ? arrivalPoint.eulerAngles.y : standYaw;
            if (arrivalPoint == null) Debug.LogWarning("BedRoutine: no Arrival Point assigned, using Stand Point.", this);
            standFeet = GroundAt(spawn) + Vector3.up * 0.02f;
            PlaceFeet(standFeet, yaw);
            Physics.SyncTransforms();
            StartCoroutine(EveningIntro());
        }
        else
        {
            standFeet = GroundAt(standPoint.position) + Vector3.up * 0.02f;
            PlaceFeet(standFeet, standYaw);
            Physics.SyncTransforms();
            DetachCamera();
            cam.transform.SetPositionAndRotation(lyingEye, lyingRot);
            StartCoroutine(WakeIntro());
        }
    }

    // ---------- camera detach / reattach ----------
    void DetachCamera()
    {
        camParent = cam.transform.parent;
        camLocalPos = cam.transform.localPosition;
        camLocalRot = cam.transform.localRotation;
        camLocalScale = cam.transform.localScale;
        cam.transform.SetParent(null, true);
        HideBody(true);
    }

    void ReattachCamera()
    {
        cam.transform.SetParent(camParent, false);
        cam.transform.localPosition = camLocalPos;
        cam.transform.localRotation = camLocalRot;
        cam.transform.localScale = camLocalScale;
        HideBody(false);
    }

    void HideBody(bool hide)
    {
        if (bodyRenderers == null) return;
        for (int i = 0; i < bodyRenderers.Length; i++)
            if (bodyRenderers[i] != null) bodyRenderers[i].enabled = hide ? false : rendererWas[i];
    }

    // ---------- measuring / placing the body ----------
    Vector3 FeetWorld()
    {
        if (controller != null)
        {
            Transform t = controller.transform;
            Vector3 c = t.TransformPoint(controller.center);
            return c + Vector3.down * (controller.height * 0.5f * Mathf.Abs(t.lossyScale.y));
        }
        if (capsule != null)
        {
            Transform t = capsule.transform;
            Vector3 c = t.TransformPoint(capsule.center);
            return c + Vector3.down * (capsule.height * 0.5f * Mathf.Abs(t.lossyScale.y));
        }
        return root.position;
    }

    float FacingYaw()
    {
        return cam.transform.IsChildOf(root) ? cam.transform.eulerAngles.y : root.eulerAngles.y;
    }

    void PlaceFeet(Vector3 feet, float yaw)
    {
        float d = Mathf.DeltaAngle(FacingYaw(), yaw);
        root.RotateAround(FeetWorld(), Vector3.up, d);
        root.position += feet - FeetWorld();
    }

    Vector3 GroundAt(Vector3 p)
    {
        var hits = Physics.RaycastAll(p + Vector3.up * 1f, Vector3.down, 4f, ~0, QueryTriggerInteraction.Ignore);
        float best = float.MaxValue;
        Vector3 point = p;
        foreach (var h in hits)
        {
            if (h.transform.IsChildOf(root)) continue;
            if (h.distance < best) { best = h.distance; point = h.point; }
        }
        return point;
    }

    // ---------- flow ----------
    void Update()
    {
        if (state == State.LyingWaiting)
        {
            hintText = "Press W A S D to get up";
            if (Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f ||
                Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f)
                StartCoroutine(StandUp());
        }
        else if (state == State.Standing)
        {
            Vector3 d = FeetWorld() - bedPoint.position; d.y = 0f;
            bool near = d.magnitude <= sleepRange;
            bool canSleep = sleepEnabled
                         && StoryState.Phase == DayPhase.Evening
                         && StoryState.Day < StoryState.MaxDay
                         && TaskManager.AllDone(DayPhase.Evening);
            hintText = (near && canSleep) ? "Press E to sleep" : "";
            if (near && canSleep && Input.GetKeyDown(sleepKey)) StartCoroutine(LieDown());
        }
    }

    IEnumerator WakeIntro()
    {
        state = State.Waking;
        yield return Settle();
        yield return new WaitForSeconds(1f);

        int i = StoryState.Day - 1;
        if (wakeVoices != null && i >= 0 && i < wakeVoices.Length && wakeVoices[i] != null)
        {
            AudioSource.PlayClipAtPoint(wakeVoices[i], cam.transform.position, volume);
            yield return new WaitForSeconds(wakeVoices[i].length + 0.5f);
        }

        yield return Fade(0f, 2.5f);
        state = State.LyingWaiting;
    }

    IEnumerator EveningIntro()
    {
        state = State.Waking;
        yield return Settle();
        Unfreeze();
        state = State.Standing;
        yield return Fade(0f, 1.5f);
    }

    IEnumerator Settle()
    {
        if (controller == null) yield break;
        Physics.SyncTransforms();
        controller.enabled = true;
        for (int n = 0; n < 30; n++)
        {
            controller.Move(Vector3.down * 0.05f);
            if (controller.isGrounded) break;
            yield return null;
        }
        standFeet = FeetWorld();
    }

    IEnumerator StandUp()
    {
        state = State.Busy;
        hintText = "";

        Vector3 endPos = camParent != null ? camParent.TransformPoint(camLocalPos) : camLocalPos;
        Quaternion endRot = camParent != null ? camParent.rotation * camLocalRot : camLocalRot;

        yield return MoveCam(cam.transform.position, cam.transform.rotation, endPos, endRot, 2.5f, 1.6f);

        ReattachCamera();
        Unfreeze();
        state = State.Standing;
        StartCoroutine(AnchorGuard(standFeet));
    }

    IEnumerator LieDown()
    {
        state = State.Busy;
        hintText = "";
        Freeze();
        DetachCamera();

        yield return MoveCam(cam.transform.position, cam.transform.rotation, lyingEye, lyingRot, 2f, 1f);
        yield return new WaitForSeconds(0.5f);
        yield return Fade(1f, 3f);

        bool eventNight = eventNights != null && System.Array.IndexOf(eventNights, StoryState.Day) >= 0;
        if (eventNight)
        {
            if (snoreClip != null)
            {
                AudioSource.PlayClipAtPoint(snoreClip, cam.transform.position, volume);
                yield return new WaitForSeconds(Mathf.Min(snoreClip.length, 8f));
            }
            else yield return new WaitForSeconds(1.5f);

            PlayShatter();
            yield return new WaitForSeconds(4f);
        }
        else
        {
            yield return new WaitForSeconds(2f);
        }

        state = State.Asleep;
        onSleepEnd.Invoke();

        StoryState.NextDay();
        int idx = gameObject.scene.buildIndex;
        if (idx >= 0) SceneManager.LoadScene(idx);
        else SceneManager.LoadScene(gameObject.scene.name);
    }

    // Moves ONLY the camera, along one smooth path
    IEnumerator MoveCam(Vector3 p0, Quaternion r0, Vector3 p1, Quaternion r1, float dur, float rotLead)
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / dur)
        {
            float s = Mathf.SmoothStep(0f, 1f, t);
            float sr = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t * rotLead));
            cam.transform.SetPositionAndRotation(Vector3.Lerp(p0, p1, s), Quaternion.Slerp(r0, r1, sr));
            yield return null;
        }
        cam.transform.SetPositionAndRotation(p1, r1);
    }

    IEnumerator AnchorGuard(Vector3 target)
    {
        float end = Time.time + 0.7f;
        while (Time.time < end)
        {
            yield return null;
            Vector3 f = FeetWorld();
            Vector3 flat = f - target; flat.y = 0f;
            if (flat.magnitude > 1.5f || f.y < target.y - 1f)
            {
                Debug.LogWarning("Player was moved to " + f + " right after standing. Putting back.");
                if (controller != null) controller.enabled = false;
                PlaceFeet(target, standYaw);
                Physics.SyncTransforms();
                if (controller != null) controller.enabled = true;
            }
        }
    }

    // ---------- freeze / sound / fade ----------
    void Freeze()
    {
        TaskManager.Busy = true;
        foreach (var m in frozen) if (m != null) m.enabled = false;
        if (controller != null) controller.enabled = false;
        if (rb != null) { rbWasKinematic = rb.isKinematic; rb.isKinematic = true; }
    }

    void Unfreeze()
    {
        Physics.SyncTransforms();
        if (controller != null) controller.enabled = true;
        if (rb != null) rb.isKinematic = rbWasKinematic;
        foreach (var m in frozen) if (m != null) m.enabled = true;
        TaskManager.Busy = false;
    }

    void PlayShatter()
    {
        if (shatterClip == null) { Debug.LogWarning("BedRoutine: no Shatter Clip assigned."); return; }
        var go = new GameObject("ShatterSFX");
        go.transform.position = soundPosition != null ? soundPosition.position : cam.transform.position;
        var src = go.AddComponent<AudioSource>();
        src.clip = shatterClip;
        src.volume = volume;
        src.spatialBlend = 1f;
        src.minDistance = 10f;
        src.maxDistance = 50f;
        src.Play();
        Destroy(go, shatterClip.length + 0.5f);
    }

    IEnumerator Fade(float target, float dur)
    {
        float start = blackAlpha;
        for (float t = 0f; t < 1f; t += Time.deltaTime / dur)
        {
            blackAlpha = Mathf.Lerp(start, target, t);
            yield return null;
        }
        blackAlpha = target;
    }

    // ---------- editor helpers ----------
    void OnDrawGizmos()
    {
        if (bedPoint != null) { Gizmos.color = Color.green; Gizmos.DrawWireSphere(bedPoint.position, 0.2f); }
        if (standPoint != null) { Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(standPoint.position, 0.2f); }
        if (arrivalPoint != null) { Gizmos.color = Color.blue; Gizmos.DrawWireSphere(arrivalPoint.position, 0.2f); Gizmos.DrawRay(arrivalPoint.position, arrivalPoint.forward * 0.6f); }
        if (lyingView != null)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(lyingView.position, 0.15f);
            Gizmos.DrawRay(lyingView.position, lyingView.forward * 0.5f);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (bedPoint == null) return;
        Gizmos.color = Color.cyan;
        Vector3 c = bedPoint.position;
        Vector3 prev = c + new Vector3(sleepRange, 0f, 0f);
        for (int i = 1; i <= 48; i++)
        {
            float a = i * Mathf.PI * 2f / 48f;
            Vector3 next = c + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * sleepRange;
            Gizmos.DrawLine(prev, next);
            prev = next;
        }
    }

    void OnGUI()
    {
        GUI.depth = -1000;
        if (blackAlpha > 0.001f)
        {
            GUI.color = new Color(0f, 0f, 0f, blackAlpha);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        }
        if (!string.IsNullOrEmpty(hintText) && blackAlpha < 0.5f)
        {
            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label)
                { alignment = TextAnchor.MiddleCenter, fontSize = 28, fontStyle = FontStyle.Bold };
                style.normal.textColor = Color.white;
            }
            GUI.color = Color.white;
            GUI.Label(new Rect(0, Screen.height - 120, Screen.width, 60), hintText, style);
        }
    }
}