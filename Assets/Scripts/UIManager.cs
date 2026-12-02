using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject SearchAreaPanel;
    [SerializeField] private GameObject SearchAreaCharacterPanel;

    private void Start()
    {
        SearchAreaPanel.SetActive(true);
        SearchAreaCharacterPanel.SetActive(false);
    }

    public void OpenSearchAreaPanel()
    {
        SearchAreaPanel.SetActive(true);
    }
    public void OpenSearchAreaCharPanel()
    {
        SearchAreaCharacterPanel.SetActive(true);
    }
}
