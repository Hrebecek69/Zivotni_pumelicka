using System;
using System.Net.Http.Headers;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject researchTreePanel;
    [SerializeField] private GameObject productionPanel;

    private void Start()
    {
        researchTreePanel.SetActive(false);
        productionPanel.SetActive(false);
    }

    public void OpenResearchTreePanel()
    {
        if (!researchTreePanel.activeSelf)
        {
            researchTreePanel.SetActive(true);
        }
        else
        {
            researchTreePanel.SetActive(false);
        }
    }

    public void OpenProductionPanel()
    {
        if (!productionPanel.activeSelf)
        {
            productionPanel.SetActive(true);
        }
        else
        {
            productionPanel.SetActive(false);
        }
    }
} 
