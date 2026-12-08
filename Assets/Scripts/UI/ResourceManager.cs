using System;
using UnityEngine;
public class ResourceManager : MonoBehaviour
{
    public static event Action DataHasChanged;

    public static int Wood { get; private set; }
    public static int Stone { get; private set; }
    public static int Meat { get; private set; }

    public static void AddWood(int amount)
    {
        Wood += amount;
        DataHasChanged?.Invoke();
    }

    public static void AddStone(int amount)
    {
        Stone += amount;
        DataHasChanged?.Invoke();
    }

    public static void AddMeat(int amount)
    {
        Meat += amount;
        DataHasChanged?.Invoke();
    }
}