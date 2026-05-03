using System.Collections.Generic;
using UnityEngine;

public class Enemy_Health : MonoBehaviour
{
    public int expReward = 3;

    public delegate void MonsterDefeated(int exp);
    public static MonsterDefeated onMonsterDefeated;

    public int currentHealth;
    public int maxHealth;

    [Header("Loot System")]
    public GameObject baseLootPrefab;
    public List<LootDropRate> lootTable;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void ChangeHealth(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        else if (currentHealth <= 0)
        {
            onMonsterDefeated(expReward);
            DropLoot();
            GetComponent<Enemy_Movement>().ChangeState(EnemyState.Dead);
        }
    }

    public void FinalDestroy()
    {
        Destroy(gameObject);
    }

    private void DropLoot()
    {
        foreach (LootDropRate loot in lootTable)
        {
            float roll = UnityEngine.Random.Range(0f, 100f);

            if (roll <= loot.dropChance)
            {
                Vector2 dropOffset = new Vector2(UnityEngine.Random.Range(-1.5f, 1.5f), UnityEngine.Random.Range(-0.5f, 0.5f));

                GameObject droppedItem = Instantiate(baseLootPrefab, (Vector2)transform.position + dropOffset, Quaternion.identity);

                int amount = UnityEngine.Random.Range(loot.minQuantity, loot.maxQuantity + 1);

                droppedItem.GetComponent<Loot>().Initialize(loot.item, amount);
                
            }
        }
    }

}
