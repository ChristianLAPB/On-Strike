using System.Collections.Generic;
using UnityEngine;

public class MarkerRegistry : MonoBehaviour
{
    public static MarkerRegistry Instance;

    private Dictionary<string, DeliveryMarker> markers = new();

    private void Awake()
    {
        Instance = this;

        // Find all DeliveryMarker components in the scene
        foreach (var m in FindObjectsByType<DeliveryMarker>(FindObjectsSortMode.None))
        {
            if (!string.IsNullOrEmpty(m.markerID))
                markers[m.markerID] = m;
        }
    }

    public DeliveryMarker GetMarker(string id)
    {
        if (markers.ContainsKey(id))
            return markers[id];

        return null;
    }
}
