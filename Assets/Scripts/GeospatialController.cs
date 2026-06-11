using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Google.XR.ARCoreExtensions;

/// <summary>
/// Initializes and manages ARCore Geospatial API session
/// </summary>
public class GeospatialController : MonoBehaviour
{
    [Header("AR Components")]
    [SerializeField] private AREarthManager earthManager;
    [SerializeField] private ARAnchorManager anchorManager;

    // Status properties
    public bool IsGeospatialReady { get; private set; }
    public GeospatialPose LastGeospatialPose { get; private set; }

    private void Update()
    {
        if (earthManager == null) return;

        // Check if Geospatial is tracking
        var earthState = earthManager.EarthTrackingState;
        IsGeospatialReady = earthState == TrackingState.Tracking;

        if (IsGeospatialReady)
        {
            // Store latest geospatial pose
            LastGeospatialPose = earthManager.CameraGeospatialPose;
        }
    }

    public AREarthManager GetEarthManager() => earthManager;
    public ARAnchorManager GetAnchorManager() => anchorManager;
}
