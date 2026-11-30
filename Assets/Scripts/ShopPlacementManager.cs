using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Took reference with the default ImageTracking.cs
public class ShopPlacementManager : MonoBehaviour
{
    [Header("Start")]
    public bool startScanningImmediately = false;

    [Header("Image Tracking (poster)")]
    public ARTrackedImageManager trackedImageManager;
    public string posterImageName = "";

    [Header("Shop")]
    public GameObject shopPrefab;
    public float startScale = 0.1f;
    public float heightAbovePoster = 0f;
    public float extraYRotation = 0f;
    public bool hideWhenPosterLost = false;
    public bool keepUpright = true;

    [Header("Pinch to Resize")]
    public bool allowPinchToScale = true;
    public float minScale = 0.02f;
    public float maxScale = 1f;

    [Header("Swipe to Rotate")]
    public bool allowSwipeToRotate = true;
    public float rotateSpeed = 0.3f;
    public bool invertRotation = false;

    [Header("UI")]
    public GameObject scanningUI;
    public GameObject[] enableAfterPlacing;

    GameObject spawnedShop;
    public GameObject SpawnedShop => spawnedShop;

    // Set by ShopDecorator while an item is selected, so dragging an item doesn't also turn/resize the shop
    [HideInInspector] public bool gesturesBlocked;
    ARTrackedImage posterImage;
    bool isScanning;
    float currentScale;

    // pinch state
    bool pinching;
    float pinchStartDistance;
    float pinchStartScale;

    // swipe state
    bool swiping;
    float lastSwipeX;
    float userYRotation;

    void Awake()
    {
        if (trackedImageManager == null)
            trackedImageManager = GetComponent<ARTrackedImageManager>();

        currentScale = startScale;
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
        if (trackedImageManager == null)
            Debug.LogError("[Shop] No ARTrackedImageManager found! Add one to XR Origin and drag it into the Tracked Image Manager field.");
        else if (trackedImageManager.referenceLibrary == null)
            Debug.LogError("[Shop] ARTrackedImageManager has no Reference Image Library assigned!");
        else
            Debug.Log($"[Shop] Ready. Library has {trackedImageManager.referenceLibrary.count} image(s). Looking for: '{(string.IsNullOrEmpty(posterImageName) ? "any image" : posterImageName)}'");

        if (shopPrefab == null)
            Debug.LogError("[Shop] Shop Prefab is not assigned!");

        if (startScanningImmediately)
            BeginScanning();
        else
            SetPlaced(false, showScanningUI: false);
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
        if (spawnedShop == null || !spawnedShop.activeSelf)
            return;

        if (gesturesBlocked)
        {
            pinching = false;
            swiping = false;
            return;
        }

        HandleGestures();
    }

    void LateUpdate()
    {
        if (keepUpright && spawnedShop != null && spawnedShop.activeSelf)
            ApplyRotation();
    }

    // Scanning of poster

    void OnTrackedImagesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        if (!isScanning)
            return;

        foreach (ARTrackedImage image in args.added)
        {
            Debug.Log($"[Shop] New image seen: '{image.referenceImage.name}', tracking state: {image.trackingState}");
            UpdateImage(image);
        }

        foreach (ARTrackedImage image in args.updated)
            UpdateImage(image);

        foreach (var removed in args.removed)
        {
            if (removed.Value != null && removed.Value == posterImage)
                OnPosterLost();
        }
    }

    void UpdateImage(ARTrackedImage image)
    {
        if (image == null || !IsPoster(image))
            return;

        if (image.trackingState == TrackingState.Tracking)
        {
            if (spawnedShop == null)
                SpawnShopOn(image);
            else if (!spawnedShop.activeSelf)
                spawnedShop.SetActive(true);
        }
        else if (hideWhenPosterLost && spawnedShop != null && image == posterImage)
        {
            spawnedShop.SetActive(false);
        }
    }

    bool IsPoster(ARTrackedImage image)
    {
        return string.IsNullOrEmpty(posterImageName) || image.referenceImage.name == posterImageName;
    }

    //If the poster is gone, the shop prefab will be gone
    void OnPosterLost()
    {

        spawnedShop = null;
        posterImage = null;
        SetPlaced(false);
    }

    // Placing the shop

    void SpawnShopOn(ARTrackedImage image)
    {
        if (shopPrefab == null) return;

        Debug.Log($"[Shop] Poster '{image.referenceImage.name}' detected, spawning shop on it");

        posterImage = image;

        spawnedShop = Instantiate(shopPrefab, image.transform);
        spawnedShop.transform.localPosition = Vector3.up * heightAbovePoster;
        ApplyRotation();
        ApplyScale();
        SetPlaced(true);
    }

    // Removes the shop and goes back to scanning
    // If the poster is still in view it will be spawned again straight away
    public void ResetShop()
    {
        if (spawnedShop != null)
            Destroy(spawnedShop);

        spawnedShop = null;
        posterImage = null;
        currentScale = startScale;
        userYRotation = 0f;
        SetPlaced(false);
    }

    void SetPlaced(bool placed, bool showScanningUI = true)
    {
        if (scanningUI != null)
            scanningUI.SetActive(!placed && showScanningUI);

        foreach (GameObject obj in enableAfterPlacing)
        {
            if (obj != null)
                obj.SetActive(placed);
        }
    }

    // Resizing the shop

    void SetScale(float scale)
    {
        currentScale = Mathf.Clamp(scale, minScale, maxScale);
        ApplyScale();
    }

    void ApplyScale()
    {
        if (spawnedShop != null)
            spawnedShop.transform.localScale = Vector3.one * currentScale;
    }

    // Resizing and turning the shop

    void HandleGestures()
    {
        // Editor / XR Simulation testing: mouse wheel = resize, right-mouse drag = turn
        if (Mouse.current != null)
        {
            float scroll = Mouse.current.scroll.ReadValue().y;
            if (allowPinchToScale && Mathf.Abs(scroll) > 0.01f)
                SetScale(currentScale * (1f + Mathf.Sign(scroll) * 0.05f));

            if (allowSwipeToRotate && Mouse.current.rightButton.isPressed)
                RotateBy(Mouse.current.delta.ReadValue().x);
        }

        Touchscreen touchscreen = Touchscreen.current;
        if (touchscreen == null)
        {
            pinching = false;
            swiping = false;
            return;
        }

        // Find the first two fingers on screen
        int count = 0;
        Vector2 a = default, b = default;
        int idA = 0;
        foreach (var touch in touchscreen.touches)
        {
            if (!touch.isInProgress) continue;

            if (count == 0) { a = touch.position.ReadValue(); idA = touch.touchId.ReadValue(); }
            else if (count == 1) { b = touch.position.ReadValue(); }
            count++;
        }

        if (count == 1)
        {
            pinching = false;
            if (allowSwipeToRotate) HandleSwipe(a, idA);
        }
        else if (count == 2)
        {
            swiping = false; 
            if (allowPinchToScale) HandlePinch(a, b, idA);
        }
        else
        {
            pinching = false;
            swiping = false;
        }
    }

    void HandleSwipe(Vector2 position, int touchId)
    {
        if (!swiping)
        {
            // Don't turn the shop when the finger is pressing a UI button
            if (IsOverUI(touchId))
                return;

            swiping = true;
            lastSwipeX = position.x;
            return;
        }

        RotateBy(position.x - lastSwipeX);
        lastSwipeX = position.x;
    }

    void RotateBy(float pixelsX)
    {
        float direction = invertRotation ? 1f : -1f;
        userYRotation += pixelsX * rotateSpeed * direction;
        ApplyRotation();
    }

    void ApplyRotation()
    {
        if (spawnedShop == null)
            return;

        Quaternion turn = Quaternion.Euler(0f, extraYRotation + userYRotation, 0f);

        if (!keepUpright || posterImage == null)
        {
            // Lie exactly on the poster's surface
            spawnedShop.transform.localRotation = turn;
            return;
        }

        Transform poster = posterImage.transform;

        // Poster lying flat: its forward (local Z) runs along the poster -> use that as the facing.
        // Poster on a wall: its up (local Y) points out of the wall -> face out of the wall.
        bool posterIsFlat = Mathf.Abs(Vector3.Dot(poster.up, Vector3.up)) > 0.7f;
        Vector3 facing = posterIsFlat ? poster.forward : poster.up;
        facing.y = 0f;   // ensure there is not tilting of the shop

        if (facing.sqrMagnitude < 0.0001f)
            return;

        // World-upright rotation, then the user's swipe turn around world up
        spawnedShop.transform.rotation = Quaternion.LookRotation(facing.normalized, Vector3.up) * turn;
    }

    void HandlePinch(Vector2 a, Vector2 b, int touchId)
    {
        float distance = Vector2.Distance(a, b);

        if (!pinching)
        {
            if (IsOverUI(touchId))
                return;

            pinching = true;
            pinchStartDistance = distance;
            pinchStartScale = currentScale;
            return;
        }

        if (pinchStartDistance > 1f)
            SetScale(pinchStartScale * (distance / pinchStartDistance));
    }

    bool IsOverUI(int touchId)
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touchId);
    }
}