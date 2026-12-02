using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

//Took some reference from the default ImageTracker.cs
public class ShopPlacementManager : MonoBehaviour
{

    [Header("Start")]
    public bool startScanningImmediately = false;

    [Header("Poster")]
    public ARTrackedImageManager trackedImageManager;
    public string posterImageName = "";

    [Header("Shop")]
    public GameObject shopPrefab;
    public float startScale = 0.1f;
    public float heightAbovePoster = 0f;
    public float extraYRotation = 0f;
    public bool hideWhenPosterLost = false;
    public bool keepUpright = true;

    [Header("Finding the shop under the finger")]
    public LayerMask shopLayer;

    [Header("Pinch to Resize")]
    public bool allowPinchToScale = true;
    public float minScale = 0.02f;
    public float maxScale = 1f;

    [Header("Swipe to Turn")]
    public bool allowSwipeToRotate = true;
    public float rotateSpeed = 0.3f;
    public bool invertRotation = false;

    [Header("UI")]
    public GameObject scanningUI;
    public GameObject[] enableAfterPlacing;

    //Focus everything we remember about a single shop
    class ShopOnPoster
    {
        public GameObject shop;          //the shop in the scene
        public ARTrackedImage poster;    //the poster it stands on
        public float size;               //how big it is right now
        public float turnAngle;          //how many degrees the player has turned it
    }

    Dictionary<TrackableId, ShopOnPoster> shopsByPoster = new Dictionary<TrackableId, ShopOnPoster>();

    ShopOnPoster chosenShop;
    Camera arCamera;
    bool isScanning;

    // Turning with one finger
    bool isTurning;
    float lastFingerX;

    // Resizing with two fingers
    bool isResizing;
    float startFingerGap;
    float startSize;

    [HideInInspector] public bool gesturesBlocked;

    //Check whether is there at least one shop spawned
    public bool HasShop => shopsByPoster.Count > 0;

    //The shop the player is working on
    public GameObject SpawnedShop => chosenShop != null ? chosenShop.shop : null;

    //Chekc which shop does this wall / floor / table belong to [in case multiple shops are spawned on site]
    public Transform GetShopFromCollider(Collider partOfShop)
    {
        ShopOnPoster found = FindShopThatOwns(partOfShop.transform);
        if (found == null)
            return null;

        return found.shop.transform;
    }

    void Awake()
    {
        if (trackedImageManager == null)
            trackedImageManager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        if (trackedImageManager != null)
            trackedImageManager.trackablesChanged.AddListener(WhenPostersChange);
    }

    void OnDisable()
    {
        if (trackedImageManager != null)
            trackedImageManager.trackablesChanged.RemoveListener(WhenPostersChange);
    }

    void Start()
    {
        arCamera = Camera.main;

        CheckSetup();

        if (startScanningImmediately)
            BeginScanning();
        else
            UpdateUI(shopIsPlaced: false, showScanningUI: false);
    }

    //Debugging
    void CheckSetup()
    {
        if (trackedImageManager == null)
            Debug.LogError("[Shop] No ARTrackedImageManager found! Add one to XR Origin and drag it into the Tracked Image Manager field.");
        else if (trackedImageManager.referenceLibrary == null)
            Debug.LogError("[Shop] ARTrackedImageManager has no Reference Image Library assigned!");
        else
            Debug.Log($"[Shop] Ready. Library has {trackedImageManager.referenceLibrary.count} image(s). Looking for: '{(string.IsNullOrEmpty(posterImageName) ? "any image" : posterImageName)}'");

        if (shopPrefab == null)
            Debug.LogError("[Shop] Shop Prefab is not assigned!");

        if (shopLayer.value == 0)
            Debug.LogWarning("[Shop] Shop Layer is set to Nothing! Set it to ShopRoom, otherwise the script can't tell which shop is being touched.");
    }

    public void BeginScanning()
    {
        if (isScanning)
            return;

        Debug.Log("[Shop] Scanning started");
        isScanning = true;
        UpdateUI(shopIsPlaced: false);
    }

    //Removes every shop and starts scanning again.
    //Posters that are still in view get their shop back straight away.
    public void ResetShop()
    {
        foreach (ShopOnPoster s in shopsByPoster.Values)
        {
            if (s.shop != null)
                Destroy(s.shop);
        }

        shopsByPoster.Clear();
        chosenShop = null;
        UpdateUI(shopIsPlaced: false);
    }

    void Update()
    {
        if (!HasShop)
            return;

        //While ShopDecorator is moving an item, don't touch the shops
        if (gesturesBlocked)
        {
            isTurning = false;
            isResizing = false;
            return;
        }

        HandleKeyboard();   //Editor testing
        HandleFingers();    //tablet
    }

    //LateUpdate runs AFTER AR Foundation has moved the posters, so this straightens every shop at the end of each frame
    //Added this as previously the shops are spawned tilted
    void LateUpdate()
    {
        if (!keepUpright)
            return;

        foreach (ShopOnPoster s in shopsByPoster.Values)
        {
            if (s.shop != null && s.shop.activeSelf)
                ApplyTurn(s);
        }
    }
    
    //Scanning of poster
    void WhenPostersChange(ARTrackablesChangedEventArgs<ARTrackedImage> changes)
    {
        if (!isScanning)
            return;

        foreach (ARTrackedImage poster in changes.added)
        {
            Debug.Log($"[Shop] New image seen: '{poster.referenceImage.name}', tracking state: {poster.trackingState}");
            WhenPosterUpdated(poster);
        }

        foreach (ARTrackedImage poster in changes.updated)
            WhenPosterUpdated(poster);

        foreach (var lostPoster in changes.removed)
            WhenPosterRemoved(lostPoster.Key);
    }

    void WhenPosterUpdated(ARTrackedImage poster)
    {
        if (poster == null || !IsOurPoster(poster))
            return;

        //Check whether it already spawn out a shop on a poster
        shopsByPoster.TryGetValue(poster.trackableId, out ShopOnPoster s);
        bool hasShop = s != null;
        bool cameraCanSeePoster = poster.trackingState == TrackingState.Tracking;

        if (cameraCanSeePoster && !hasShop)
        {
            SpawnShopOn(poster);
        }
        else if (cameraCanSeePoster && !s.shop.activeSelf)
        {
            s.shop.SetActive(true);
        }
        else if (!cameraCanSeePoster && hasShop && hideWhenPosterLost)
        {
            s.shop.SetActive(false);
        }
    }

    //If the poster is missing in sight, the shop will be gone
    void WhenPosterRemoved(TrackableId posterId)
    {
        if (!shopsByPoster.TryGetValue(posterId, out ShopOnPoster s))
            return;

        shopsByPoster.Remove(posterId);

        if (chosenShop == s)
            chosenShop = null;

        if (!HasShop)
            UpdateUI(shopIsPlaced: false);
    }

    //Is this one of the posters we want a shop to spawn on
    bool IsOurPoster(ARTrackedImage poster)
    {
        if (string.IsNullOrEmpty(posterImageName))
            return true;

        return poster.referenceImage.name == posterImageName;
    }

    //Placing of a shop
    void SpawnShopOn(ARTrackedImage poster)
    {
        if (shopPrefab == null)
            return;

        Debug.Log($"[Shop] Poster '{poster.referenceImage.name}' detected, spawning shop on it");

        ShopOnPoster s = new ShopOnPoster();
        s.poster = poster;
        s.size = startScale;
        s.turnAngle = 0f;

        //Make the shop a child of the poster, so it follows the poster.
        //A poster's "up" points out of the picture
        s.shop = Instantiate(shopPrefab, poster.transform);
        s.shop.transform.localPosition = Vector3.up * heightAbovePoster;

        shopsByPoster[poster.trackableId] = s;
        chosenShop = s;

        ApplyTurn(s);
        ApplySize(s);
        UpdateUI(shopIsPlaced: true);
    }

    void UpdateUI(bool shopIsPlaced, bool showScanningUI = true)
    {
        if (scanningUI != null)
            scanningUI.SetActive(!shopIsPlaced && showScanningUI);

        foreach (GameObject obj in enableAfterPlacing)
        {
            if (obj != null)
                obj.SetActive(shopIsPlaced);
        }
    }

    //Resizing of the shop
    void ChangeSize(ShopOnPoster s, float newSize)
    {
        if (s == null)
            return;

        s.size = Mathf.Clamp(newSize, minScale, maxScale);
        ApplySize(s);
    }

    void ApplySize(ShopOnPoster s)
    {
        s.shop.transform.localScale = Vector3.one * s.size;
    }

    //Turning of the shop
    void TurnBy(ShopOnPoster s, float fingerMovedX)
    {
        if (s == null)
            return;

        float direction = invertRotation ? 1f : -1f;
        s.turnAngle += fingerMovedX * rotateSpeed * direction;
        ApplyTurn(s);
    }

    //Sets the shop's rotation: facing the right way + the player's turn
    void ApplyTurn(ShopOnPoster s)
    {
        if (s.shop == null)
            return;

        //The player's turn, as a rotation around the "up" axis
        Quaternion playerTurn = Quaternion.Euler(0f, extraYRotation + s.turnAngle, 0f);

        //Not keeping upright: just lie along the poster, tilt and all
        if (!keepUpright || s.poster == null)
        {
            s.shop.transform.localRotation = playerTurn;
            return;
        }

        //Work out which way the shop should face
        Vector3 facing = GetFacingFromPoster(s.poster.transform);
        if (facing == Vector3.zero)
            return;

        //Stand straight up facing that way, then add the player's turn on top
        s.shop.transform.rotation = Quaternion.LookRotation(facing, Vector3.up) * playerTurn;
    }

    //Which direction should a shop on this poster face? (flat, no tilt)
    Vector3 GetFacingFromPoster(Transform poster)
    {
        bool posterIsLyingFlat = Mathf.Abs(Vector3.Dot(poster.up, Vector3.up)) > 0.7f;

        //Poster on a table: face along the poster. Poster on a wall: face out of the wall.
        Vector3 facing = posterIsLyingFlat ? poster.forward : poster.up;
        facing.y = 0f;   // flatten it so the shop never tilts

        if (facing.sqrMagnitude < 0.0001f)
            return Vector3.zero;

        return facing.normalized;
    }

    //Choosing which shop to turn/resize
    ShopOnPoster ChooseShopAt(Vector2 screenPoint)
    {
        if (arCamera == null)
            return chosenShop;

        ShopOnPoster found = ShopRightUnder(screenPoint);
        if (found == null)
            found = ShopClosestTo(screenPoint);

        if (found != null && found != chosenShop)
        {
            chosenShop = found;
            Debug.Log($"[Shop] Now controlling the shop on poster '{found.poster.referenceImage.name}'");
        }

        return chosenShop;
    }

    //The shop directly under this point on the screen
    ShopOnPoster ShopRightUnder(Vector2 screenPoint)
    {
        Ray ray = arCamera.ScreenPointToRay(screenPoint);
        if (!Physics.Raycast(ray, out RaycastHit hit, 50f, shopLayer))
            return null;

        return FindShopThatOwns(hit.collider.transform);
    }

    //The shop the camera can see that is closest to this point on the screen
    ShopOnPoster ShopClosestTo(Vector2 screenPoint)
    {
        ShopOnPoster closest = null;
        float closestDistance = float.MaxValue;

        foreach (ShopOnPoster s in shopsByPoster.Values)
        {
            if (s.shop == null || !s.shop.activeSelf)
                continue;

            //Where is this shop on the screen (in case 2 shops appear at the same time)
            Vector3 shopOnScreen = arCamera.WorldToScreenPoint(s.shop.transform.position);
            bool isBehindCamera = shopOnScreen.z < 0f;
            if (isBehindCamera)
                continue;

            float distance = Vector2.Distance(screenPoint, shopOnScreen);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = s;
            }
        }
        return closest;
    }

    //Which shop is this wall / floor / table belongs to (in case 2 shops appear at the same time)
    ShopOnPoster FindShopThatOwns(Transform part)
    {
        foreach (ShopOnPoster s in shopsByPoster.Values)
        {
            if (s.shop != null && part.IsChildOf(s.shop.transform))
                return s;
        }
        return null;
    }

    //Switches to the next shop in the list (Tab key)
    void ChooseNextShop()
    {
        List<ShopOnPoster> allShops = new List<ShopOnPoster>(shopsByPoster.Values);
        if (allShops.Count == 0)
            return;

        int next = (allShops.IndexOf(chosenShop) + 1) % allShops.Count;
        chosenShop = allShops[next];
        Debug.Log($"[Shop] Now controlling shop {next + 1} of {allShops.Count} (poster '{chosenShop.poster.referenceImage.name}')");
    }

    //Keyboard (Editor testing)
    void HandleKeyboard()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        //Tab: switch to the next shop
        if (keyboard.tabKey.wasPressedThisFrame)
            ChooseNextShop();

        bool turnLeft    = keyboard.leftBracketKey.isPressed;    // [
        bool turnRight   = keyboard.rightBracketKey.isPressed;   // ]
        bool makeSmaller = keyboard.minusKey.isPressed;          // -
        bool makeBigger  = keyboard.equalsKey.isPressed;         // =

        bool anyKeyHeld = turnLeft || turnRight || makeSmaller || makeBigger;
        if (!anyKeyHeld)
            return;

        //Use the shop under the mouse (or the closest one to it)
        Vector2 mousePosition = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
        ShopOnPoster s = ChooseShopAt(mousePosition);
        if (s == null)
            return;

        //Turn about 90 degrees per second
        if (allowSwipeToRotate)
        {
            float turnAmount = 90f / rotateSpeed * Time.deltaTime;
            if (turnLeft)  TurnBy(s, -turnAmount);
            if (turnRight) TurnBy(s,  turnAmount);
        }

        //Grow / shrink about 50% per second
        if (allowPinchToScale)
        {
            if (makeBigger)  ChangeSize(s, s.size * (1f + 0.5f * Time.deltaTime));
            if (makeSmaller) ChangeSize(s, s.size * (1f - 0.5f * Time.deltaTime));
        }
    }

    //Fingers (tablet): one finger = turn, two fingers = resize
    void HandleFingers()
    {
        int fingerCount = GetFingers(out Vector2 finger1, out Vector2 finger2, out int finger1Id);

        if (fingerCount == 1)
        {
            isResizing = false;
            if (allowSwipeToRotate)
                TurnWithOneFinger(finger1, finger1Id);
        }
        else if (fingerCount == 2)
        {
            isTurning = false;   //second finger landed: stop turning, start resizing
            if (allowPinchToScale)
                ResizeWithTwoFingers(finger1, finger2, finger1Id);
        }
        else
        {
            isTurning = false;
            isResizing = false;
        }
    }

    //Slide one finger left/right to turn the shop
    void TurnWithOneFinger(Vector2 finger, int fingerId)
    {
        //First frame of the swipe: pick the shop and remember where the finger started
        if (!isTurning)
        {
            if (IsTouchingUI(fingerId))
                return;

            ChooseShopAt(finger);
            isTurning = true;
            lastFingerX = finger.x;
            return;
        }

        //Every frame after: turn by how far the finger moved sideways
        float fingerMovedX = finger.x - lastFingerX;
        TurnBy(chosenShop, fingerMovedX);
        lastFingerX = finger.x;
    }

    //Pinch two fingers to resize the shop
    void ResizeWithTwoFingers(Vector2 finger1, Vector2 finger2, int finger1Id)
    {
        float fingerGap = Vector2.Distance(finger1, finger2);

        //First frame of the pinch: pick the shop between the fingers and remember the starting gap
        if (!isResizing)
        {
            if (IsTouchingUI(finger1Id))
                return;

            Vector2 middleOfFingers = (finger1 + finger2) * 0.5f;
            if (ChooseShopAt(middleOfFingers) == null)
                return;

            isResizing = true;
            startFingerGap = fingerGap;
            startSize = chosenShop.size;
            return;
        }

        //Every frame after: fingers twice as far apart = shop twice as big
        if (startFingerGap > 1f)
            ChangeSize(chosenShop, startSize * (fingerGap / startFingerGap));
    }

    //Reads up to two fingers on the screen. Returns how many fingers are touching.
    int GetFingers(out Vector2 finger1, out Vector2 finger2, out int finger1Id)
    {
        finger1 = default;
        finger2 = default;
        finger1Id = 0;
        int count = 0;

        Touchscreen screen = Touchscreen.current;
        if (screen == null)
            return 0;

        foreach (var touch in screen.touches)
        {
            if (!touch.isInProgress)
                continue;

            if (count == 0)
            {
                finger1 = touch.position.ReadValue();
                finger1Id = touch.touchId.ReadValue();
            }
            else if (count == 1)
            {
                finger2 = touch.position.ReadValue();
            }
            count++;
        }
        return count;
    }

    //Checking whether the finger is pressing a UI button
    bool IsTouchingUI(int fingerId)
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(fingerId);
    }
}
