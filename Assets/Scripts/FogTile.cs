using UnityEngine;

public class FogTile : MonoBehaviour
{
    [HideInInspector] public int xCoord;
    [HideInInspector] public int yCoord;
    [HideInInspector] public AreaSearch areaSearchManager;

    private void OnMouseDown()
    {
        if (areaSearchManager != null)
        {
            areaSearchManager.OnFogTileClicked(xCoord, yCoord, gameObject);
        }
    }
}
