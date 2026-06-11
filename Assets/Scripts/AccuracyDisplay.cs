using UnityEngine;
using TMPro;
using Google.XR.ARCoreExtensions;

/// <summary>
/// Displays live geospatial tracking accuracy on screen
/// </summary>
public class AccuracyDisplay : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GeospatialController geospatialController;
    [SerializeField] private TextMeshProUGUI accuracyText;

    private AREarthManager earthManager;

    private void Start()
    {
        if (geospatialController != null)
        {
            earthManager = geospatialController.GetEarthManager();
        }
    }

    private void Update()
    {
        if (earthManager == null || accuracyText == null) return;

        var earthState = earthManager.EarthTrackingState;
        var pose = earthManager.CameraGeospatialPose;

        accuracyText.text = $"<b>Earth Tracking:</b> {earthState}\n" +
                           $"<b>Horizontal Accuracy:</b> {pose.HorizontalAccuracy:F2}m\n" +
                           $"<b>Vertical Accuracy:</b> {pose.VerticalAccuracy:F2}m\n" +
                           $"<b>Heading Accuracy:</b> {pose.HeadingAccuracy:F1}°\n" +
                           $"<b>Lat/Lon:</b> {pose.Latitude:F7}, {pose.Longitude:F7}\n" +
                           $"<b>Altitude:</b> {pose.Altitude:F2}m";
    }
}
