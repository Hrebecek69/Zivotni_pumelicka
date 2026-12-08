
using UnityEngine;

public class FogTile : MonoBehaviour
{
    [HideInInspector] public int xCoord;
    [HideInInspector] public int yCoord;
    [HideInInspector] public AreaSearch areaSearchManager;

    private Renderer tileRenderer;
    private Color originalColor;

    private void Awake()
    {
        tileRenderer = GetComponent<Renderer>();

        if (tileRenderer != null)
        {
            originalColor = tileRenderer.material.color;
        }
    }

    private void OnMouseDown()
    {
        if (areaSearchManager != null)
        {
            areaSearchManager.OnFogTileClicked(
                xCoord, yCoord, gameObject
            );
        }
    }

    public void SetHighlight(bool active)
    {
        if (tileRenderer == null)
            return;

        tileRenderer.material.color = active
            ? Color.green
            : originalColor;
    }
}
