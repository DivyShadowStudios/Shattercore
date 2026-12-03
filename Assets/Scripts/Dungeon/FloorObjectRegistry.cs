using System.Collections.Generic;
using UnityEngine;

public static class FloorObjectRegistry
{
    private static readonly HashSet<GameObject> registeredObjects = new();

    public static void Register(GameObject obj)
    {
        if (obj == null)
            return;

        registeredObjects.Add(obj);
    }

    public static void Unregister(GameObject obj)
    {
        if (obj == null)
            return;

        registeredObjects.Remove(obj);
    }

    public static void Clear()
    {
        foreach (GameObject obj in registeredObjects)
        {
            if (obj != null)
                Object.Destroy(obj);
        }

        registeredObjects.Clear();
    }

    public static int RegisteredCount => registeredObjects.Count;
}
