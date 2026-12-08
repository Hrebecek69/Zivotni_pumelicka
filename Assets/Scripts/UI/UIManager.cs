using System;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject researchTree;

    private void Start()
    {
        researchTree.SetActive(false);
    }
} 
