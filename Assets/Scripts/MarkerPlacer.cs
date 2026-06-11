using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Fase B: Place markers on tap and display geospatial coordinates
/// </summary>
public class MarkerPlacer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GeospatialController geospatialController;
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private TextMeshProUGUI statusText;

    [Header("Marker Settings")]
    [SerializeField] private GameObject markerPrefab;
    [SerializeField] private Color markerColor = Color.red;

    private List<GameObject> placedMarkers = new List<GameObject>();

    private void Update()
    {
        // Only allow placement when geospatial is ready
        if (!geospatialController.IsGeospatialReady)
        {
            if (statusText != null)
                statusText.text = "Waiting for Geospatial tracking...";
            return;
        }

        // Detect tap
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            TryPlaceMarker(Input.GetTouch(0).position);
        }

        // For testing in editor
        if (Input.GetMouseButtonDown(0))
        {
            TryPlaceMarker(Input.mousePosition);
        }

        // Update status
        if (statusText != null)
        {
            statusText.text = $"<b>Ready to place markers</b>\n" +
                            $"Tap screen to place\n" +
                            $"Markers placed: {placedMarkers.Count}";
        }
    }

    private void TryPlaceMarker(Vector2 screenPosition)
    {
        // Raycast to find AR plane
        List<ARRaycastHit> hits = new List<ARRaycastHit>();

        if (raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            var hitPose = hits[0].pose;

            // Get geospatial pose at this moment
            var geoPose = geospatialController.LastGeospatialPose;

            // Create marker
            GameObject marker = CreateMarker(hitPose.position);

            // Log geospatial data
            Debug.Log($"[Fase B] Marker placed at:\n" +
                     $"Latitude: {geoPose.Latitude:F7}\n" +
                     $"Longitude: {geoPose.Longitude:F7}\n" +
                     $"Altitude: {geoPose.Altitude:F2}m\n" +
                     $"Heading: {geoPose.Heading:F1}°\n" +
                     $"H.Accuracy: {geoPose.HorizontalAccuracy:F2}m\n" +
                     $"V.Accuracy: {geoPose.VerticalAccuracy:F2}m\n" +
                     $"Head.Accuracy: {geoPose.HeadingAccuracy:F1}°");

            if (statusText != null)
            {
                statusText.text = $"<b>Marker Placed!</b>\n" +
                                $"Lat: {geoPose.Latitude:F7}\n" +
                                $"Lon: {geoPose.Longitude:F7}\n" +
                                $"Alt: {geoPose.Altitude:F2}m\n" +
                                $"Heading: {geoPose.Heading:F1}°";
            }
        }
    }

    private GameObject CreateMarker(Vector3 position)
    {
        GameObject marker;

        if (markerPrefab != null)
        {
            marker = Instantiate(markerPrefab, position, Quaternion.identity);
        }
        else
        {
            // Create simple cube if no prefab assigned
            marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.transform.position = position;
            marker.transform.localScale = Vector3.one * 0.2f;

            var renderer = marker.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = markerColor;
            }
        }

        marker.name = $"Marker_{placedMarkers.Count + 1}";
        placedMarkers.Add(marker);

        return marker;
    }

    public void ClearAllMarkers()
    {
        foreach (var marker in placedMarkers)
        {
            if (marker != null)
                Destroy(marker);
        }
        placedMarkers.Clear();
    }
}
