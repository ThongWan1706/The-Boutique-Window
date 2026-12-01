using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class ShopDecorator : MonoBehaviour
{
    [Header("Drag these in")]
    public ShopPlacementManager shopPlacementManager;
    public ObjectSpawner objectSpawner;

    [Header("Layers")]
    public LayerMask shopLayer;
    public string itemLayerName = "Decoration";

    [Header("Items")]
    public float wallItemTurn = 0f;
    public float smallestItemSize = 0.2f;
    public float biggestItemSize = 5f;
    public float maxTapMovement = 20f;
    public float maxTapTime = 0.4f;
    public GameObject showWhenItemSelected;


    Camera arCamera;
    int itemLayer;

    // The item the player is working on
    Transform selectedItem;
    Vector3 selectedItemNormalSize;
    float selectedItemSizeMultiplier = 1f;

    // Dragging and pinching
    bool isDragging;
    bool isPinching;
    float pinchStartFingerGap;
    float pinchStartSizeMultiplier;

    // Used to tell a quick tap apart from a swipe
    bool fingerIsDown;
    bool fingerStartedOnButton;
    bool fingerStartedOnItem;
    bool usedTwoFingers;
    Vector2 fingerStartPosition;
    Vector2 fingerLastPosition;
    float fingerStartTime;

    // Where the last spawning tap was, so the new item can be lined up with the wall/floor
    Vector2 spawnTapPosition;

    void OnEnable()
    {
        // Ask the Object Spawner to tell us every time it spawns an item
        if (objectSpawner != null)
            objectSpawner.objectSpawned += WhenItemSpawned;
    }

    void OnDisable()
    {
        if (objectSpawner != null)
            objectSpawner.objectSpawned -= WhenItemSpawned;
    }

    void Start()
    {
        arCamera = Camera.main;

        itemLayer = LayerMask.NameToLayer(itemLayerName);
        if (itemLayer < 0)
            Debug.LogError($"[Decor] There is no layer called '{itemLayerName}'. Add it in Project Settings > Tags and Layers.");
        else if (LayerIsInMask(itemLayer, shopLayer))
            Debug.LogError("[Decor] Shop Layer should NOT include the Decoration layer.");

        UpdateUI();
    }

    public void DeleteSelectedItem()
    {
        if (selectedItem == null)
            return;

        Destroy(selectedItem.gameObject);
        selectedItem = null;
        UpdateUI();
    }

    public void UnselectItem()
    {
        selectedItem = null;
        isDragging = false;
        isPinching = false;
        UpdateUI();
    }


    void Update()
    {
        // Nothing to decorate until the shop has appeared
        if (shopPlacementManager == null || shopPlacementManager.SpawnedShop == null)
            return;

        int fingerCount = GetFingers(out Vector2 finger1, out Vector2 finger2, out int finger1Id, out bool finger1JustPressed);

        if (fingerCount == 0)
        {
            WhenFingerLifted();
            return;
        }

        if (fingerCount == 1 && finger1JustPressed)
            WhenFingerPressed(finger1, finger1Id);

        fingerLastPosition = finger1;

        if (fingerCount == 1)
        {
            isPinching = false;

            // One finger held on an item -> drag it
            if (isDragging && selectedItem != null)
                MoveItemToFinger(finger1);
        }
        else
        {
            // Two fingers -> pinch the selected item
            usedTwoFingers = true;
            isDragging = false;
            PinchSelectedItem(finger1, finger2);
        }
    }

    void WhenFingerPressed(Vector2 fingerPosition, int fingerId)
    {
        fingerIsDown = true;
        usedTwoFingers = false;
        fingerStartPosition = fingerPosition;
        fingerStartTime = Time.time;
        fingerStartedOnButton = IsTouchingUI(fingerId);
        fingerStartedOnItem = false;

        if (fingerStartedOnButton)
            return;

        Transform item = FindItemUnderFinger(fingerPosition);
        if (item != null)
        {
            fingerStartedOnItem = true;
            SelectItem(item);
            PlayItemEffects(item, true);   // sound + music notes when the item is touched
            isDragging = true;
        }
    }

    void WhenFingerLifted()
    {
        // Let the item know it was let go (stops the sound and notes)
        if (fingerIsDown && fingerStartedOnItem && selectedItem != null)
            PlayItemEffects(selectedItem, false);

        if (fingerIsDown)
        {
            float distanceMoved = Vector2.Distance(fingerStartPosition, fingerLastPosition);
            float timeHeld = Time.time - fingerStartTime;

            bool wasQuickTap = !fingerStartedOnButton
                               && !fingerStartedOnItem
                               && !usedTwoFingers
                               && distanceMoved <= maxTapMovement
                               && timeHeld <= maxTapTime;

            if (wasQuickTap)
                WhenQuickTap(fingerLastPosition);
        }

        fingerIsDown = false;
        isDragging = false;
        isPinching = false;
    }

    // Putting the item directly on the wall without pinching or dragging

    void WhenQuickTap(Vector2 tapPosition)
    {
        if (selectedItem != null)
        {
            UnselectItem();
            return;
        }

        // If the item hits the shop, this tells the Object Spawner to spawn the menu items
        if (RaycastShop(tapPosition, out RaycastHit hit) && objectSpawner != null)
        {
            spawnTapPosition = tapPosition;
            objectSpawner.TrySpawnObject(hit.point, hit.normal);
        }
    }

    // The Object Spawner calls this right after it creates an item
    void WhenItemSpawned(GameObject item)
    {
        if (shopPlacementManager.SpawnedShop == null)
            return;

        Transform shop = shopPlacementManager.SpawnedShop.transform;

        // Make the item a child of the shop, keeping the size it was made at
        Vector3 originalSize = item.transform.localScale;
        item.transform.SetParent(shop, true);
        item.transform.localScale = originalSize;

        MakeItemDecoratable(item);
        SelectItem(item.transform);

        // Line the item up nicely with the wall or floor that was tapped
        if (RaycastShop(spawnTapPosition, out RaycastHit hit))
            PutItemOnSurface(hit);

        Debug.Log($"[Decor] Placed '{item.name}' in the shop");
    }

    // Dragging and pinching of prefabs

    void MoveItemToFinger(Vector2 fingerPosition)
    {
        if (RaycastShop(fingerPosition, out RaycastHit hit))
            PutItemOnSurface(hit);
    }

    void PinchSelectedItem(Vector2 finger1, Vector2 finger2)
    {
        // No item selected -> leave the pinch to ShopPlacementManager
        if (selectedItem == null)
            return;

        float fingerGap = Vector2.Distance(finger1, finger2);

        // Remember how far apart the fingers started
        if (!isPinching)
        {
            isPinching = true;
            pinchStartFingerGap = fingerGap;
            pinchStartSizeMultiplier = selectedItemSizeMultiplier;
            return;
        }

        if (pinchStartFingerGap < 1f)
            return;

        // Fingers twice as far apart = item twice as big
        float pinchAmount = fingerGap / pinchStartFingerGap;
        selectedItemSizeMultiplier = Mathf.Clamp(pinchStartSizeMultiplier * pinchAmount, smallestItemSize, biggestItemSize);
        selectedItem.localScale = selectedItemNormalSize * selectedItemSizeMultiplier;
    }

    // Puts the selected item on the wall/floor the finger is pointing at.
    // The item's pivot point goes exactly where the finger is.
    void PutItemOnSurface(RaycastHit hit)
    {
        if (selectedItem == null)
            return;

        Transform shop = shopPlacementManager.SpawnedShop.transform;

        // hit.normal is an arrow pointing straight out of the surface.
        // If it points up, we tapped the floor (or a table top). Otherwise it's a wall.
        bool tappedFloor = Vector3.Dot(hit.normal, shop.up) > 0.7f;

        Quaternion rotation;

        if (tappedFloor)
            rotation = StandOnFloor(shop);
        else if (ItemLiesFlatOnWall())
            rotation = LieFlatOnWall(shop, hit.normal);
        else
            rotation = StandAgainstWall(shop, hit.normal);

        selectedItem.SetPositionAndRotation(hit.point, rotation);
    }

    // FLOOR: stand the item upright, and keep the direction it was already facing
    Quaternion StandOnFloor(Transform shop)
    {
        Vector3 facing = Vector3.ProjectOnPlane(selectedItem.forward, shop.up);
        if (facing.sqrMagnitude < 0.0001f)
            facing = shop.forward;

        return Quaternion.LookRotation(facing, shop.up);
    }

    // WALL, for standing items (instruments, stands):
    // back against the wall, front facing into the room, top pointing up
    Quaternion StandAgainstWall(Transform shop, Vector3 outOfWall)
    {
        Quaternion rotation = Quaternion.LookRotation(outOfWall, shop.up);
        return rotation * Quaternion.Euler(0f, wallItemTurn, 0f);
    }

    // WALL, for flat items (paintings, posters):
    // bottom against the wall, picture facing into the room, top edge pointing up
    Quaternion LieFlatOnWall(Transform shop, Vector3 outOfWall)
    {
        Quaternion rotation = Quaternion.LookRotation(shop.up, outOfWall);
        return rotation * Quaternion.Euler(0f, wallItemTurn, 0f);
    }

    // Checks the item's Placed Decoration setting: is it a flat item (Bottom) or a standing item (Back)?
    bool ItemLiesFlatOnWall()
    {
        PlacedDecoration info = selectedItem.GetComponent<PlacedDecoration>();
        return info != null && info.sideAgainstWall == PlacedDecoration.WallSide.Bottom;
    }

    // Ready to select the prefabs to be placed into the shop
    void SelectItem(Transform item)
    {
        selectedItem = item;

        // Remember the item's normal size so pinching is always relative to it
        PlacedDecoration info = item.GetComponent<PlacedDecoration>();
        selectedItemNormalSize = info != null ? info.baseScale : item.localScale;
        selectedItemSizeMultiplier = selectedItemNormalSize.x > 0f ? item.localScale.x / selectedItemNormalSize.x : 1f;

        UpdateUI();
    }

    Transform FindItemUnderFinger(Vector2 fingerPosition)
    {
        if (itemLayer < 0)
            return null;

        Ray ray = arCamera.ScreenPointToRay(fingerPosition);
        if (!Physics.Raycast(ray, out RaycastHit hit, 50f, 1 << itemLayer))
            return null;

        // The finger may have hit a child part of the item, so find the item's top object
        PlacedDecoration info = hit.collider.GetComponentInParent<PlacedDecoration>();
        return info != null ? info.transform : hit.collider.transform;
    }

    // This just stops the AR template's scripts from fighting with ours
    void MakeItemDecoratable(GameObject item)
    {
        // Switch off the AR template's grab/move scripts (they make items get stuck on walls)
        foreach (MonoBehaviour script in item.GetComponentsInChildren<MonoBehaviour>(true))
        {
            string scriptName = script.GetType().Name;
            if (scriptName.Contains("Interactable") || scriptName.Contains("Transformer"))
                script.enabled = false;
        }

        // Keep the rigidbody, but stop it falling off the wall or getting pushed around
        foreach (Rigidbody body in item.GetComponentsInChildren<Rigidbody>(true))
        {
            body.useGravity = false;
            body.isKinematic = true;
        }

        // Put it on the Decoration layer so tapping it selects it instead of spawning another item
        if (itemLayer >= 0)
            SetLayerOnItemAndChildren(item, itemLayer);

        // Remember its normal size (used when pinching)
        PlacedDecoration info = item.GetComponent<PlacedDecoration>();
        if (info == null)
            info = item.AddComponent<PlacedDecoration>();
        info.baseScale = item.transform.localScale;
    }

    // Plays the item's sound and music-note VFX from its MoveSound script
    void PlayItemEffects(Transform item, bool pickedUp)
    {
        MoveSound effects = item.GetComponentInChildren<MoveSound>();
        if (effects == null)
        {
            Debug.LogWarning($"[Decor] '{item.name}' has no MoveSound script, so no sound/VFX");
            return;
        }

        if (pickedUp)
            effects.PlayPickUpEffects();
        else
            effects.PlayReleaseEffects();
    }

    void SetLayerOnItemAndChildren(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
            SetLayerOnItemAndChildren(child.gameObject, layer);
    }


    // Shoots a ray from the screen point into the scene and checks if it hits the shop
    bool RaycastShop(Vector2 screenPosition, out RaycastHit hit)
    {
        Ray ray = arCamera.ScreenPointToRay(screenPosition);
        return Physics.Raycast(ray, out hit, 50f, shopLayer);
    }

    bool LayerIsInMask(int layer, LayerMask mask)
    {
        return (mask.value & (1 << layer)) != 0;
    }

    bool IsTouchingUI(int fingerId)
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(fingerId);
    }

    void UpdateUI()
    {
        if (showWhenItemSelected != null)
            showWhenItemSelected.SetActive(selectedItem != null);

        // While an item is selected, stop the shop itself from turning / resizing
        if (shopPlacementManager != null)
            shopPlacementManager.gesturesBlocked = selectedItem != null;
    }

    // Reads up to two fingers on the screen (or the left mouse button in the Editor)
    int GetFingers(out Vector2 finger1, out Vector2 finger2, out int finger1Id, out bool finger1JustPressed)
    {
        finger1 = default;
        finger2 = default;
        finger1Id = -1;
        finger1JustPressed = false;
        int count = 0;

        Touchscreen screen = Touchscreen.current;
        if (screen != null)
        {
            foreach (var touch in screen.touches)
            {
                if (!touch.isInProgress)
                    continue;

                if (count == 0)
                {
                    finger1 = touch.position.ReadValue();
                    finger1Id = touch.touchId.ReadValue();
                    finger1JustPressed = touch.press.wasPressedThisFrame;
                }
                else if (count == 1)
                {
                    finger2 = touch.position.ReadValue();
                }
                count++;
            }

            if (count > 0)
                return count;
        }

        // Testing in the Editor: the left mouse button acts like one finger
        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            finger1 = Mouse.current.position.ReadValue();
            finger1JustPressed = Mouse.current.leftButton.wasPressedThisFrame;
            return 1;
        }

        return 0;
    }
}