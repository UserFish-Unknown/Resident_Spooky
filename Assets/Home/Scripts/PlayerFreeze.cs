using System.Collections.Generic;
using UnityEngine;

public static class PlayerFreeze
{
    static readonly List<MonoBehaviour> frozen = new List<MonoBehaviour>();

    public static void Freeze()
    {
        frozen.Clear();
        var p = GameObject.Find("Player&Camera");
        if (p != null)
        {
            foreach (var m in p.GetComponentsInChildren<MonoBehaviour>())
            {
                if (m == null || !m.enabled) continue;
                string ns = m.GetType().Namespace;
                if (ns != null && (ns.StartsWith("Unity") || ns.StartsWith("Cinemachine"))) continue;
                m.enabled = false;
                frozen.Add(m);
            }
        }
        TaskManager.Busy = true;
    }

    public static void Unfreeze()
    {
        foreach (var m in frozen) if (m != null) m.enabled = true;
        frozen.Clear();
        TaskManager.Busy = false;
    }
}