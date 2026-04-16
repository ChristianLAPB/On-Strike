using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.UI;

public class compass : MonoBehaviour
{

    public GameObject iconPrefab;
    List<DeliveryMarker> deliveryMarkers = new List<DeliveryMarker>();

    public RawImage compassImage;
    public Transform player;


    public float maxDistance = 450f;

    float compassUnit;


    public DeliveryMarker one;
    
    private void Start()
    {
        compassUnit = compassImage.rectTransform.rect.width / 360f;

       // AddDeliveryMarker(one);
    }

    public void AddDeliveryMarker(DeliveryMarker deliveryMarker)
    {
        if (deliveryMarker == null)
            return;

        if (deliveryMarker.image != null)
        {
            //Debug.LogWarning("Marker already exists: " + deliveryMarker.markerID);
            return;
        }

        GameObject newMarker = Instantiate(iconPrefab, compassImage.transform);

        deliveryMarker.image = newMarker.GetComponent<Image>();

        if (deliveryMarker.image == null)
        {
            //Debug.LogError("Icon prefab missing Image component!");
            return;
        }

        deliveryMarker.image.sprite = deliveryMarker.icon;

        deliveryMarkers.Add(deliveryMarker);

        //Debug.Log("Marker added: " + deliveryMarker.markerID);
    }

    public void RemoveDeliveryMarker(DeliveryMarker deliveryMarker)
    {
        if (deliveryMarker == null)
            return;

        if (deliveryMarker.image != null)
        {
            Destroy(deliveryMarker.image.gameObject);

            //VERY IMPORTANT
            deliveryMarker.image = null;
        }

        deliveryMarkers.Remove(deliveryMarker);
    }

    private void Update()
    {
        compassImage.uvRect = new Rect(player.localEulerAngles.y / 360f, 0f, 1f, 1f);

        foreach (DeliveryMarker deliveryMarker in deliveryMarkers)
        {
            deliveryMarker.image.rectTransform.anchoredPosition = GetPosOnCompass(deliveryMarker);

            float dst = Vector2.Distance(new Vector2(player.transform.position.x, player.transform.position.z), deliveryMarker.position);
            float scale = 0f;
            if(dst < maxDistance)
            {
                scale = 1f - (dst / maxDistance);
            }
            deliveryMarker.image.rectTransform.localScale = Vector3.one * scale;

        }
    }

    Vector2 GetPosOnCompass (DeliveryMarker deliveryMarker)
    {
        Vector2 playerPos = new Vector2(player.transform.position.x, player.transform.position.z);
        Vector2 playerFwd = new Vector2(player.transform.forward.x, player.transform.forward.z);

        float angle = Vector2.SignedAngle(deliveryMarker.position - playerPos, playerFwd);

        return new Vector2(compassUnit * angle, 0f);
    }

}
