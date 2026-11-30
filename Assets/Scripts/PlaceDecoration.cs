using UnityEngine;

public class PlacedDecoration : MonoBehaviour
{
    // The two ways an item can sit on a wall
    public enum WallSide
    {
        Back,    // the item's BACK touches the wall (standing items)
        Bottom   // the item's BOTTOM touches the wall (flat items like paintings)
    }
 
    public WallSide sideAgainstWall = WallSide.Back;
    [HideInInspector] public Vector3 baseScale = Vector3.one;
}
 