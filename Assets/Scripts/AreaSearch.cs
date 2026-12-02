using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaSearch : MonoBehaviour
{
    private GameObject[,] fogGrid = new GameObject[6, 7];
    private HashSet<(int x, int y)> pendingTiles = new HashSet<(int x, int y)>();

    private GameObject selectedFogTile;

    public Transform gridParent;
    public GameObject exploreIconPrefab;

    public float disappearDelay = 2f;

    [SerializeField] private Transform character;

    private void Start()
    {
        InitializeFogFromHierarchy();
    }

    void InitializeFogFromHierarchy()
    {
        if (gridParent == null)
        {
            Debug.LogError("Není přiřazen gridParent!");
            return;
        }

        for (int x = 0; x < gridParent.childCount; x++)
        {
            Transform xParent = gridParent.GetChild(x);

            for (int y = 0; y < xParent.childCount; y++)
            {
                Transform fogChild = xParent.GetChild(y);

                if (x < 6 && y < 7)
                {
                    GameObject fogObj = fogChild.gameObject;
                    fogGrid[x, y] = fogObj;

                    FogTile tile = fogObj.GetComponent<FogTile>();

                    if (tile == null)
                        tile = fogObj.AddComponent<FogTile>();

                    tile.xCoord = x;
                    tile.yCoord = y;
                    tile.areaSearchManager = this;
                }
            }
        }
    }

    public void SelectFogTile(int x, int y, GameObject clickedFog)
    {
        if (clickedFog == null || pendingTiles.Contains((x, y)))
            return;

        selectedFogTile = clickedFog;

        Debug.Log($"Vybrán tile [{x}, {y}]");
    }

    // TUTO METODU PŘIŘAĎ K TLAČÍTKU PROHLEDAT
    public void SearchSelectedTile()
    {
        if (selectedFogTile == null)
        {
            Debug.Log("Nejdříve vyber místo k prohledání!");
            return;
        }

        if (character == null)
        {
            Debug.LogError("Není přiřazena postava!");
            return;
        }

        StartCoroutine(MoveCharacterToTile());
    }

    private IEnumerator MoveCharacterToTile()
    {
        Vector3 targetPosition = selectedFogTile.transform.position;

        targetPosition.y = character.position.y;

        float speed = 3f;

        while (Vector3.Distance(character.position, targetPosition) > 0.05f)
        {
            character.position = Vector3.MoveTowards(
                character.position,
                targetPosition,
                speed * Time.deltaTime
            );

            yield return null;
        }

        character.position = targetPosition;

        Debug.Log("Postava dorazila na místo!");

        StartSearching();
    }

    private void StartSearching()
    {
        if (selectedFogTile == null)
            return;

        FogTile tile = selectedFogTile.GetComponent<FogTile>();

        if (tile == null)
            return;

        int x = tile.xCoord;
        int y = tile.yCoord;

        GameObject fog = selectedFogTile;

        if (exploreIconPrefab != null)
        {
            Instantiate(
                exploreIconPrefab,
                fog.transform.position + Vector3.up * 0.1f,
                Quaternion.identity
            );
        }

        pendingTiles.Add((x, y));

        StartCoroutine(RemoveTileAfterDelay(x, y, fog, disappearDelay));

        selectedFogTile = null;
    }

    private IEnumerator RemoveTileAfterDelay(
        int x, int y, GameObject targetFog, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (targetFog != null)
            Destroy(targetFog);

        fogGrid[x, y] = null;
        pendingTiles.Remove((x, y));

        Debug.Log($"Mlha [{x}, {y}] byla odstraněna.");
    }
}