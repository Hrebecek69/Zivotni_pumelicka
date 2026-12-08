using TMPro;
using UnityEngine;

public class ResourceUI : MonoBehaviour
{
    [SerializeField] private TMP_Text woodText;
    [SerializeField] private TMP_Text stoneText;
    [SerializeField] private TMP_Text meatText;

    private void OnEnable()
    {
        ResourceManager.DataHasChanged += UpdateUI;
    }

    private void OnDisable()
    {
        ResourceManager.DataHasChanged -= UpdateUI;
    }

    private void Start()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        woodText.text = ResourceManager.Wood.ToString();
        stoneText.text = ResourceManager.Stone.ToString();
        meatText.text = ResourceManager.Stone.ToString();
    }
}
