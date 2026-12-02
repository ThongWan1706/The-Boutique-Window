using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

// In the Editor, the left mouse button works like one finger.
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

    //The item the player is working on
    Transform selectedItem;
    Vector3 itemNormalSize;
    float itemSizeMultiplier = 1f;

    //Dragging and pinching
    bool isDragging;
    bool isPinching;
    float pinchStartFingerGap;
    float pinchStartMultiplier;

    //Remembering how a touch started, to tell a quick tap apart from a swipe
    bool fingerIsDown;
    bool startedOnButton;
    bool startedOnItem;
    bool usedTwoFingers;
    Vector2 fingerStartPosition;
    Vector2 fingerLastPosition;
    float fingerStartTime;

    //Where the last spawning tap was, so the new item can be lined up with that wall/floor
    Vector2 spawnTapPosition;


    void OnEnable()
    {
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
        //Nothing to decorate until a shop has appeared
        if (shopPlacementManager == null || !shopPlacementManager.HasShop)
            return;

        int fingerCount = GetFingers(out Vector2 finger1, out Vector2 finger2, out int finger1Id, out bool justPressed);

        //No fingers -> the finger was just lifted (or nothing is happening)
        if (fingerCount == 0)
        {
            WhenFingerLifted();
            return;
        }

        //A finger just touched the screen
        if (fingerCount == 1 && justPressed)
            WhenFingerPressed(finger1, finger1Id);

        fingerLastPosition = finger1;

        if (fingerCount == 1)
        {
            //One finger held on an item -> drag it
            isPinching = false;
            if (isDragging && selectedItem != null)
                MoveItemToFinger(finger1);
        }
        else
        {
            //Two fingers -> pinch the selected item
            usedTwoFingers = true;
            isDragging = false;
            PinchSelectedItem(finger1, finger2);
        }
    }

    void WhenFingerPressed(Vector2 fingerPosition, int fingerId)
    {
        //Remember how this touch started, so we can tell later if it was a quick tap
        fingerIsDown = true;
        usedTwoFingers = false;
        fingerStartPosition = fingerPosition;
        fingerStartTime = Time.time;
        startedOnButton = IsTouchingUI(fingerId);
        startedOnItem = false;

        if (startedOnButton)
            return;

        //If it pressed on an item, select it straight away so it can be dragged
        Transform item = FindItemUnderFinger(fingerPosition);
        if (item == null)
            return;

        startedOnItem = true;
        SelectItem(item);
        PlayItemEffects(item, true);   //sound + music notes when the item is touched
        isDragging = true;
    }

    void WhenFingerLifted()
    {
        //Nothing was pressed, so nothing to do
        if (!fingerIsDown)
            return;

        //Let the item know it was let go (stops the sound and notes)
        if (startedOnItem && selectedItem != null)
            PlayItemEffects(selectedItem, false);

        if (WasQuickTap())
            WhenQuickTap(fingerLastPosition);

        fingerIsDown = false;
        isDragging = false;
        isPinching = false;
    }

    //A quick tap = short, didn't move much, one finger, not on a button or an item
    bool WasQuickTap()
    {
        float distanceMoved = Vector2.Distance(fingerStartPosition, fingerLastPosition);
        float timeHeld = Time.time - fingerStartTime;

        bool movedTooMuch = distanceMoved > maxTapMovement;
        bool heldTooLong = timeHeld > maxTapTime;

        return !startedOnButton && !startedOnItem && !usedTwoFingers && !movedTooMuch && !heldTooLong;
    }


    void WhenQuickTap(Vector2 tapPosition)
    {
        //Something selected -> this tap just unselects it (no new item)
        if (selectedItem != null)
        {
            UnselectItem();
            return;
        }

        //Tapped inside a shop -> ask the Object Spawner to spawn the menu item there
        if (objectSpawner != null && RaycastShop(tapPosition, out RaycastHit hit))
        {
            spawnTapPosition = tapPosition;
            objectSpawner.TrySpawnObject(hit.point, hit.normal);   // WhenItemSpawned() runs if it worked
        }
    }

    //The Object Spawner calls this right after it creates an item
    void WhenItemSpawned(GameObject item)
    {
        //Which wall/floor was tapped? (there can be more than one shop)
        if (!RaycastShop(spawnTapPosition, out RaycastHit hit))
            return;

        Transform shop = shopPlacementManager.GetShopFromCollider(hit.collider);
        if (shop == null)
            return;

        MoveItemIntoShop(item.transform, shop);
        MakeItemDecoratable(item);
        SelectItem(item.transform);
        PutItemOnSurface(hit); 

        Debug.Log($"[Decor] Placed '{item.name}' in the shop");
    }

    //Dragging and pinching of prefabs

    //Moves the selected item to wherever the finger is pointing in the shop
    void MoveItemToFinger(Vector2 fingerPosition)
    {
        if (RaycastShop(fingerPosition, out RaycastHit hit))
            PutItemOnSurface(hit);
    }

    void PinchSelectedItem(Vector2 finger1, Vector2 finger2)
    {
        //No item selected -> leave the pinch to ShopPlacementManager (it resizes the shop)
        if (selectedItem == null)
            return;

        float fingerGap = Vector2.Distance(finger1, finger2);

        //First frame of the pinch: remember how far apart the fingers started
        if (!isPinching)
        {
            isPinching = true;
            pinchStartFingerGap = fingerGap;
            pinchStartMultiplier = itemSizeMultiplier;
            return;
        }

        if (pinchStartFingerGap < 1f)
            return;

        //Fingers twice as far apart = item twice as big (kept between smallest and biggest)
        float pinchAmount = fingerGap / pinchStartFingerGap;
        itemSizeMultiplier = Mathf.Clamp(pinchStartMultiplier * pinchAmount, smallestItemSize, biggestItemSize);
        selectedItem.localScale = itemNormalSize * itemSizeMultiplier;
    }

    //Placing prefabs on the wall/floor
    //If the items are being placed onto the surface
    void PutItemOnSurface(RaycastHit hit)
    {
        if (selectedItem == null)
            return;

        //Check which shop is this wall/floor part of [in case multiple shops are spawned in sight]
        Transform shop = shopPlacementManager.GetShopFromCollider(hit.collider);
        if (shop == null)
            return;

        //If the player were to drag the item into a different shop
        if (selectedItem.parent != shop)
            MoveItemIntoShop(selectedItem, shop);

        Quaternion rotation = GetItemRotation(shop, hit.normal);
        Vector3 position = KeepInsideSurface(hit.point, hit.collider);

        selectedItem.SetPositionAndRotation(position, rotation);
    }

    //Check which way should the item face on this surface
    Quaternion GetItemRotation(Transform shop, Vector3 surfaceNormal)
    {
        bool isFloor = Vector3.Dot(surfaceNormal, shop.up) > 0.7f;

        if (isFloor)
            return StandOnFloor(shop);

        if (ItemLiesFlatOnWall())
            return LieFlatOnWall(shop, surfaceNormal);

        return StandAgainstWall(shop, surfaceNormal);
    }

    //If the item is being placed onto the floor
    Quaternion StandOnFloor(Transform shop)
    {
        Vector3 facing = Vector3.ProjectOnPlane(selectedItem.forward, shop.up);
        if (facing.sqrMagnitude < 0.0001f)
            facing = shop.forward;

        return Quaternion.LookRotation(facing, shop.up);
    }

    //If the item is being placed against the wall
    Quaternion StandAgainstWall(Transform shop, Vector3 outOfWall)
    {
        Quaternion rotation = Quaternion.LookRotation(outOfWall, shop.up);
        return rotation * Quaternion.Euler(0f, wallItemTurn, 0f);
    }

    //For posters
    Quaternion LieFlatOnWall(Transform shop, Vector3 outOfWall)
    {
        Quaternion rotation = Quaternion.LookRotation(shop.up, outOfWall);
        return rotation * Quaternion.Euler(0f, wallItemTurn, 0f);
    }

    //Check whether the selected item a flat item (Bottom against the wall) or a standing one (Back) [can change for the prefabs]
    bool ItemLiesFlatOnWall()
    {
        PlacedDecoration info = selectedItem.GetComponent<PlacedDecoration>();
        return info != null && info.sideAgainstWall == PlacedDecoration.WallSide.Bottom;
    }

    //To ensure the items stays within the shop
    Vector3 KeepInsideSurface(Vector3 point, Collider surface)
    {
        BoxCollider box = surface as BoxCollider;
        if (box == null)
            return point;

        float itemHalfWidth = GetItemHalfWidth();
        Transform wall = box.transform;
        Vector3 local = wall.InverseTransformPoint(point);
        Vector3 boxHalf = box.size * 0.5f;
        Vector3 scale = wall.lossyScale;

        local.x = KeepAwayFromEdges(local.x, box.center.x, boxHalf.x, itemHalfWidth / Mathf.Abs(scale.x));
        local.y = KeepAwayFromEdges(local.y, box.center.y, boxHalf.y, itemHalfWidth / Mathf.Abs(scale.y));
        local.z = KeepAwayFromEdges(local.z, box.center.z, boxHalf.z, itemHalfWidth / Mathf.Abs(scale.z));

        return wall.TransformPoint(local);
    }

    //Keeps one direction away from the box's edges
    //If that side is thinner than the item (e.g. the wall's thickness), it's left alone
    float KeepAwayFromEdges(float value, float centre, float boxHalf, float itemHalf)
    {
        float room = boxHalf - itemHalf;
        if (room <= 0f)
            return value;

        return Mathf.Clamp(value, centre - room, centre + room);
    }

    //About half the width of the selected item (ignoring the music-note particles)
    float GetItemHalfWidth()
    {
        bool foundAny = false;
        Bounds itemBox = new Bounds(selectedItem.position, Vector3.zero);

        foreach (Renderer part in selectedItem.GetComponentsInChildren<Renderer>())
        {
            if (part is ParticleSystemRenderer)
                continue;

            if (!foundAny)
            {
                itemBox = part.bounds;
                foundAny = true;
            }
            else
            {
                itemBox.Encapsulate(part.bounds);
            }
        }

        if (!foundAny)
            return 0f;

        return Mathf.Max(itemBox.extents.x, itemBox.extents.z);
    }

    //Makes the item a child of the shop, without changing its size
    void MoveItemIntoShop(Transform item, Transform shop)
    {
        Vector3 size = item.localScale;
        item.SetParent(shop, true);
        item.localScale = size;
    }

    //Selecting of prefabs in the shop
    void SelectItem(Transform item)
    {
        selectedItem = item;

        // Remember the item's normal size, so pinching is always compared to it
        PlacedDecoration info = item.GetComponent<PlacedDecoration>();
        itemNormalSize = info != null ? info.baseScale : item.localScale;

        if (itemNormalSize.x > 0f)
            itemSizeMultiplier = item.localScale.x / itemNormalSize.x;
        else
            itemSizeMultiplier = 1f;

        UpdateUI();
    }

    // Is there a placed item under the finger? Returns the item (or null)
    Transform FindItemUnderFinger(Vector2 fingerPosition)
    {
        if (itemLayer < 0)
            return null;

        Ray ray = arCamera.ScreenPointToRay(fingerPosition);
        if (!Physics.Raycast(ray, out RaycastHit hit, 50f, 1 << itemLayer))
            return null;

        // The finger may have hit a small part of the item, so find the item's top object
        PlacedDecoration info = hit.collider.GetComponentInParent<PlacedDecoration>();
        return info != null ? info.transform : hit.collider.transform;
    }

    // =====================================================================
    //  PREPARING A NEW ITEM
    // =====================================================================

    //Gets a freshly spawned item ready to be tapped, dragged and pinched
    void MakeItemDecoratable(GameObject item)
    {
        //Switch off the AR template's grab/move scripts (they fight with ours)
        foreach (MonoBehaviour script in item.GetComponentsInChildren<MonoBehaviour>(true))
        {
            string scriptName = script.GetType().Name;
            if (scriptName.Contains("Interactable") || scriptName.Contains("Transformer"))
                script.enabled = false;
        }

        //Keep the rigidbody, but stop it falling or getting pushed around
        foreach (Rigidbody body in item.GetComponentsInChildren<Rigidbody>(true))
        {
            body.useGravity = false;
            body.isKinematic = true;
        }

        //Put it on the Decoration layer, so tapping it selects it instead of spawning another item
        if (itemLayer >= 0)
            SetLayerOnItemAndChildren(item, itemLayer);

        // 4. Remember its normal size (used when pinching)
        PlacedDecoration info = item.GetComponent<PlacedDecoration>();
        if (info == null)
            info = item.AddComponent<PlacedDecoration>();
        info.baseScale = item.transform.localScale;
    }

    void SetLayerOnItemAndChildren(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
            SetLayerOnItemAndChildren(child.gameObject, layer);
    }

    //Plays (or stops) the item's sound and music notes from its MoveSound script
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


    //Shoots a ray from the finger into the scene. True if it hits the inside of a shop.
    bool RaycastShop(Vector2 screenPosition, out RaycastHit hit)
    {
        Ray ray = arCamera.ScreenPointToRay(screenPosition);
        if (!Physics.Raycast(ray, out hit, 50f, shopLayer))
            return false;

        return IsInsideOfShop(hit);
    }

    //Ensure the items still remain in the shop
    bool IsInsideOfShop(RaycastHit hit)
    {
        Transform shop = shopPlacementManager.GetShopFromCollider(hit.collider);
        if (shop == null)
            return false;

        Bounds shopBox = GetShopBox(shop);

        //Facing up (floor / table top): fine, unless it's the very top of a wall
        bool facingUp = Vector3.Dot(hit.normal, shop.up) > 0.7f;
        if (facingUp)
        {
            float shopHeight = shopBox.size.y;
            float hitHeight = hit.point.y - shopBox.min.y;
            bool isTopOfWall = hitHeight >= shopHeight * 0.95f;
            return !isTopOfWall;
        }

        //A wall face: it must face INTO the shop (towards the middle), not out of it
        Vector3 towardsMiddle = shopBox.center - hit.point;
        return Vector3.Dot(hit.normal, towardsMiddle) > 0f;
    }

    //A box around the shop's walls, floor and furniture (placed items don't count)
    Bounds GetShopBox(Transform shop)
    {
        Bounds box = new Bounds(shop.position, Vector3.zero);
        foreach (Collider part in shop.GetComponentsInChildren<Collider>())
        {
            if (LayerIsInMask(part.gameObject.layer, shopLayer))
                box.Encapsulate(part.bounds);
        }
        return box;
    }

    bool LayerIsInMask(int layer, LayerMask mask)
    {
        return (mask.value & (1 << layer)) != 0;
    }
    
    //Checking whether the finger is pressing a UI button
    bool IsTouchingUI(int fingerId)
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(fingerId);
    }

    void UpdateUI()
    {
        bool itemIsSelected = selectedItem != null;

        //Show the bin button only while an item is selected
        if (showWhenItemSelected != null)
            showWhenItemSelected.SetActive(itemIsSelected);

        //While an item is selected, stop the shops from turning / resizing
        if (shopPlacementManager != null)
            shopPlacementManager.gesturesBlocked = itemIsSelected;
    }

    //Reads up to two fingers on the screen (or the left mouse button in the Editor)
    int GetFingers(out Vector2 finger1, out Vector2 finger2, out int finger1Id, out bool justPressed)
    {
        finger1 = default;
        finger2 = default;
        finger1Id = -1;
        justPressed = false;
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
                    justPressed = touch.press.wasPressedThisFrame;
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

        //Testing in the Editor: the left mouse button acts like one finger
        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            finger1 = Mouse.current.position.ReadValue();
            justPressed = Mouse.current.leftButton.wasPressedThisFrame;
            return 1;
        }

        return 0;
    }
}