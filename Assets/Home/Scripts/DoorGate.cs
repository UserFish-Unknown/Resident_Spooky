using UnityEngine;

public class DoorGate : MonoBehaviour
{
    public HingeDoor door;
    public string lockedMessage = "I should get ready first.";
    public string eveningMessage = "I'm not going out again tonight.";

    public bool CanOpen(out string reason)
    {
        reason = "";
        if (StoryState.Phase == DayPhase.Evening) { reason = eveningMessage; return false; }
        if (!TaskManager.AllDone(DayPhase.Morning)) { reason = lockedMessage; return false; }
        return true;
    }

    public void Toggle() { if (door != null) door.Toggle(); }
}