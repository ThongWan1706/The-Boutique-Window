using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Spawns the shop when the poster is scanned (image tracking), placing it on the detected floor (plane detection) in front of the poster.
[RequireComponent(typeof(ARRaycastManager), typeof(ARPlaneManager))]

public class ShopPlacementManager : MonoBehaviour
{
    [Header("Start")]
    public bool startScanningImmediately = false;

    [Header("Shop")]
    public GameObject shopPrefab;
    public float shopScale = 1f;

    [Header("Image Tracking (poster)")]
    public ARTrackedImageManager trackedImageManager;
    public string posterImageName = "";
    public float distanceFromPoster = 1.5f;
    public float extraYRotation = 0f;
    public bool allowTapToPlace = true;

    [Header("Plane Detection")]
    public float minPlaneSize = 0.5f;

    [Header("UI")]
    public GameObject placementIndicator;
    public GameObject scanningUI;
    public GameObject waitingForFloorUI;
    public GameObject[] enableAfterPlacing;

    ARRaycastManager raycastManager;
    ARPlaneManager planeManager;
    Camera arCamera;

    GameObject spawnedShop;
    Pose placementPose;
    bool hasPlacementPose;

    // Poster has been seen, but we may still be waiting for a floor plane
    ARTrackedImage detectedPoster;
    bool loggedWaitingForFloor;
    bool isScanning;

    List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
        planeManager = GetComponent<ARPlaneManager>();

        if (trackedImageManager == null)
            trackedImageManager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        if (trackedImageManager != null)
            trackedImageManager.trackablesChanged.AddListener(OnTrackedImagesChanged);
    }

    void OnDisable()
    {
        if (trackedImageManager != null)
            trackedImageManager.trackablesChanged.RemoveListener(OnTrackedImagesChanged);
    }

    void Start()
    {
        arCamera = Camera.main;

        // Debugging (see whether the image tracker is working fine)
        if (trackedImageManager == null)
            Debug.LogError("[Shop] No ARTrackedImageManager found! Add one to XR Origin and drag it into the Tracked Image Manager field.");
        else if (trackedImageManager.referenceLibrary == null)
            Debug.LogError("[Shop] ARTrackedImageManager has no Reference Image Library assigned!");
        else
            Debug.Log($"[Shop] Ready. Library has {trackedImageManager.referenceLibrary.count} image(s). Looking for: '{(string.IsNullOrEmpty(posterImageName) ? "any image" : posterImageName)}'");

        if (shopPrefab == null)
            Debug.LogError("[Shop] Shop Prefab is not assigned!");

        if (startScanningImmediately)
        {
            BeginScanning();
        }
        else
        {
            // Hide everything until BeginScanning() is called
            if (scanningUI != null) scanningUI.SetActive(false);
            if (waitingForFloorUI != null) waitingForFloorUI.SetActive(false);
            if (placementIndicator != null) placementIndicator.SetActive(false);
            foreach (GameObject obj in enableAfterPlacing)
                if (obj != null) obj.SetActive(false);
        }
    }

    // Call this from a UI button (e.g. greeting Continue) to start looking for the poster
    public void BeginScanning()
    {
        if (isScanning) return;

        Debug.Log("[Shop] Scanning started");
        isScanning = true;
        SetPlaced(false);
    }

    void Update()
    {
        // Not started yet, or shop is already placed: nothing to do
        if (!isScanning || spawnedShop != null)
            return;

        // Poster was scanned -> try to put the shop on the floor in front of it
        if (detectedPoster != null)
        {
            if (TryGetPoseFromPoster(detectedPoster, out Pose posterPose))
            {
                PlaceShopAt(posterPose);
                return;
            }

            // Poster found but no floor yet
            if (!loggedWaitingForFloor)
            {
                Debug.Log($"[Shop] Poster found at {detectedPoster.transform.position}, waiting for a floor below it. Planes detected: {planeManager.trackables.count}");
                loggedWaitingForFloor = true;
            }
            if (waitingForFloorUI != null) waitingForFloorUI.SetActive(true);
            if (scanningUI != null) scanningUI.SetActive(false);
        }

        // Fallback: tap on a detected floor
        if (!allowTapToPlace)
            return;

        FindPlacementPose();

        if (placementIndicator != null)
        {
            placementIndicator.SetActive(hasPlacementPose);
            if (hasPlacementPose)
                placementIndicator.transform.SetPositionAndRotation(placementPose.position, placementPose.rotation);
        }

        if (scanningUI != null && detectedPoster == null)
            scanningUI.SetActive(!hasPlacementPose);

        if (hasPlacementPose && IsTapped())
            PlaceShop();
    }

    // Image tracking (for the poster)

    void OnTrackedImagesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        if (!isScanning || spawnedShop != null)
            return;

        foreach (ARTrackedImage image in args.added)
        {
            Debug.Log($"[Shop] New image seen: '{image.referenceImage.name}', tracking state: {image.trackingState}");
            ConsiderImage(image);
        }

        foreach (ARTrackedImage image in args.updated)
            ConsiderImage(image);
    }

    void ConsiderImage(ARTrackedImage image)
    {
        // Only react when the camera is actually looking at the poster
        if (image.trackingState != TrackingState.Tracking)
            return;

        if (!string.IsNullOrEmpty(posterImageName) && image.referenceImage.name != posterImageName)
        {
            Debug.LogWarning($"[Shop] Saw image '{image.referenceImage.name}' but Poster Image Name is '{posterImageName}', ignoring it.");
            return;
        }

        if (detectedPoster == null)
            Debug.Log($"[Shop] Poster '{image.referenceImage.name}' detected!");

        detectedPoster = image;
    }

    // Works out where the shop should go, based on the poster + the floor
    bool TryGetPoseFromPoster(ARTrackedImage poster, out Pose pose)
    {
        pose = default;
        Vector3 posterPos = poster.transform.position;

        if (!TryGetFloorHeight(posterPos, out float floorY))
            return false;

        // For a tracked image, transform.up points OUT of the image.
        // On a wall poster that's horizontal, pointing into the room.
        Vector3 outward = poster.transform.up;
        outward.y = 0;

        // Poster lying flat (e.g. on a table): use the direction toward the player instead
        if (outward.sqrMagnitude < 0.01f)
        {
            outward = arCamera.transform.position - posterPos;
            outward.y = 0;
        }
        outward.Normalize();

        Vector3 position = posterPos + outward * distanceFromPoster;
        position.y = floorY;

        // Shop's forward faces out from the poster, toward the player
        Quaternion rotation = Quaternion.LookRotation(outward) * Quaternion.Euler(0, extraYRotation, 0);

        pose = new Pose(position, rotation);
        return true;
    }

    // Floor = lowest big horizontal plane that is below the poster
    bool TryGetFloorHeight(Vector3 posterPos, out float floorY)
    {
        floorY = float.MaxValue;
        bool found = false;

        foreach (ARPlane plane in planeManager.trackables)
        {
            if (plane.alignment != PlaneAlignment.HorizontalUp) continue;
            if (plane.size.x * plane.size.y < minPlaneSize) continue;

            float planeY = plane.transform.position.y;
            if (planeY > posterPos.y) continue;   // above the poster, can't be the floor

            if (planeY < floorY)
            {
                floorY = planeY;
                found = true;
            }
        }
        return found;
    }

    // Plane detection (to put the shop onto the floor/flat surface)

    void FindPlacementPose()
    {
        hasPlacementPose = false;

        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        if (!raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon))
            return;

        foreach (ARRaycastHit hit in hits)
        {
            ARPlane plane = planeManager.GetPlane(hit.trackableId);

            bool isFloor = plane != null && plane.alignment == PlaneAlignment.HorizontalUp;
            bool isBigEnough = plane != null && plane.size.x * plane.size.y >= minPlaneSize;

            if (isFloor && isBigEnough)
            {
                Vector3 lookDirection = arCamera.transform.position - hit.pose.position;
                lookDirection.y = 0;

                Quaternion rotation = lookDirection != Vector3.zero
                    ? Quaternion.LookRotation(lookDirection)
                    : hit.pose.rotation;

                placementPose = new Pose(hit.pose.position, rotation);
                hasPlacementPose = true;
                return;
            }
        }
    }

    bool IsTapped()
    {
        if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame)
            return false;

        bool tappedOnUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        return !tappedOnUI;
    }

    // Placing of shop

    public void PlaceShop()
    {
        PlaceShopAt(placementPose);
    }

    void PlaceShopAt(Pose pose)
    {
        Debug.Log($"[Shop] Spawning shop at {pose.position}");

        spawnedShop = Instantiate(shopPrefab, pose.position, pose.rotation);
        spawnedShop.transform.localScale = Vector3.one * shopScale;
        spawnedShop.AddComponent<ARAnchor>();   // keeps it fixed in the real world

        SetPlaced(true);
    }

    // Removes the shop and goes back to "scanning".
    // If the poster is still in view, it will be spawned again straight away.
    public void ResetShop()
    {
        if (spawnedShop != null)
            Destroy(spawnedShop);

        spawnedShop = null;
        detectedPoster = null;
        loggedWaitingForFloor = false;
        SetPlaced(false);
    }

    void SetPlaced(bool placed)
    {
        if (placementIndicator != null && placed)
            placementIndicator.SetActive(false);

        if (scanningUI != null)
            scanningUI.SetActive(!placed);

        if (waitingForFloorUI != null)
            waitingForFloorUI.SetActive(false);

        foreach (GameObject obj in enableAfterPlacing)
        {
            if (obj != null)   // skip empty slots instead of crashing
                obj.SetActive(placed);
        }

        ShowPlanes(!placed);
    }

    // Hides or shows the plane overlays. 
    // Planes keep tracking, so the Object Spawner still works
    void ShowPlanes(bool show)
    {
        foreach (ARPlane plane in planeManager.trackables)
        {
            foreach (Renderer r in plane.GetComponentsInChildren<Renderer>())
                r.enabled = show;
        }
    }
}