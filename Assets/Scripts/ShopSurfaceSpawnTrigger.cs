using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

// Lets the Object Spawner place objects on the shop's walls, floor and furniture in the shop prefab
public class ShopSurfaceSpawnTrigger : MonoBehaviour
{
    public ObjectSpawner objectSpawner;
    public LayerMask shopLayer;
    public bool allowARPlanes = true;

    ARRaycastManager raycastManager;
    Camera arCamera;
    List<ARRaycastHit> arHits = new List<ARRaycastHit>();

    void Start()
    {
        arCamera = Camera.main;
        raycastManager = FindAnyObjectByType<ARRaycastManager>();
    }

    void Update()
    {
        if (!IsTapped())
            return;

        Vector2 tapPosition = Pointer.current.position.ReadValue();
        Ray ray = arCamera.ScreenPointToRay(tapPosition);

        // Tapped something in 3D
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            // Only spawn if it's part of the shop (not an object we already placed)
            if (IsOnShopLayer(hit.collider.gameObject))
                objectSpawner.TrySpawnObject(hit.point, hit.normal);

            return;
        }

        // Tapped nothing in 3D, so try the real-world AR planes
        if (allowARPlanes && raycastManager.Raycast(tapPosition, arHits, TrackableType.PlaneWithinPolygon))
        {
            Pose pose = arHits[0].pose;
            objectSpawner.TrySpawnObject(pose.position, pose.up);
        }
    }

    //check whether it detects the shop layer
    bool IsOnShopLayer(GameObject obj)
    {
        return (shopLayer.value & (1 << obj.layer)) != 0;
    }

    bool IsTapped()
    {
        if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame)
            return false;

        // Ignore taps on UI buttons
        bool tappedOnUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        return !tappedOnUI;
    }
}