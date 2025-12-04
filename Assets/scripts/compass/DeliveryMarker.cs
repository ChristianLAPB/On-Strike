using UnityEngine;
using UnityEngine.UI;

public class DeliveryMarker : MonoBehaviour
{
    public Sprite icon;
    public Image image;
    public string markerID;

    public Vector2 position
    {
        get { return new Vector2(transform.position.x, transform.position.z); }
    }
    
    void Start()
    {
        
    }

    
    void Update()
    {
        
    }
}
