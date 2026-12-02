
using System.Collections;
using UnityEngine;

public class AreaSearch : MonoBehaviour
{
    private GameObject[,] fogGrid = new GameObject[6, 7];

    public Transform gridParent;
    public GameObject exploreIconPrefab;

    [Header("Exploration")]
    [SerializeField] private Character selectedCharacter;
    [SerializeField] private float disappearDelay = 2f;

    private bool explorationMode;
    private bool isSearching;

    private void Start()
    {
        InitializeFogFromHierarchy();
    }

    private void InitializeFogFromHierarchy()
    {
        if (gridParent == null)
        {
            Debug.LogError("Není přiřazen gridParent!");
            return;
        }

        for (int x = 0; x < gridParent.childCount && x < 6; x++)
        {
            Transform xParent = gridParent.GetChild(x);

            for (int y = 0; y < xParent.childCount && y < 7; y++)
            {
                GameObject fogObj = xParent.GetChild(y).gameObject;
                fogGrid[x, y] = fogObj;

                FogTile tile = fogObj.GetComponent<FogTile>();

                if (tile == null)
                    tile = fogObj.AddComponent<FogTile>();

                tile.xCoord = x;
                tile.yCoord = y;
                tile.areaSearchManager = this;

                tile.SetHighlight(false);
            }
        }
    }

    // TUTO METODU PŘIŘAĎ K TLAČÍTKU PROZKOUMAT
    public void Explore()
    {
        if (explorationMode || isSearching)
            return;

        if (selectedCharacter == null)
        {
            Debug.LogError("Není vybrána postava!");
            return;
        }

        explorationMode = true;

        Debug.Log("Režim prozkoumávání aktivován.");

        HighlightAllTiles(true);
    }

    // Zvýraznění všech dostupných políček
    private void HighlightAllTiles(bool active)
    {
        foreach (GameObject fog in fogGrid)
        {
            if (fog == null)
                continue;

            FogTile tile = fog.GetComponent<FogTile>();

            if (tile != null)
                tile.SetHighlight(active);
        }
    }

    // Zavolá se kliknutím na FogTile
    public void OnFogTileClicked(int x, int y, GameObject clickedFog)
    {
        if (!explorationMode || isSearching)
            return;

        if (clickedFog == null || fogGrid[x, y] == null)
            return;

        // Vypneme režim výběru
        explorationMode = false;

        // Zrušíme zelené zvýraznění
        HighlightAllTiles(false);

        // Spustíme pohyb a prohledávání
        StartCoroutine(SearchTile(x, y, clickedFog));
    }

    private IEnumerator SearchTile(int x, int y, GameObject targetFog)
    {
        isSearching = true;

        // Pozice středu políčka
        Vector3 targetPosition = targetFog.transform.position;

        // Pohyb vybrané postavy
        yield return StartCoroutine(
            selectedCharacter.MoveTo(targetPosition)
        );

        Debug.Log($"Postava dorazila na políčko [{x}, {y}].");

        // Ikona prohledávání
        if (exploreIconPrefab != null)
        {
            Instantiate(
                exploreIconPrefab,
                targetFog.transform.position + Vector3.up * 0.1f,
                Quaternion.identity
            );
        }

        // Čekání na dokončení prohledávání
        yield return new WaitForSeconds(disappearDelay);

        if (targetFog != null)
            Destroy(targetFog);

        fogGrid[x, y] = null;

        Debug.Log($"Políčko [{x}, {y}] bylo prozkoumáno.");

        isSearching = false;
    }
}
