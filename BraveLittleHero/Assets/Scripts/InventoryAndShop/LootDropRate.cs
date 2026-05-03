using UnityEngine;

[System.Serializable]
public class LootDropRate
{
    public ItemSO item;
    public int minQuantity = 1;
    public int maxQuantity = 1;
    [Range(0, 100)]
    public float dropChance;
}
