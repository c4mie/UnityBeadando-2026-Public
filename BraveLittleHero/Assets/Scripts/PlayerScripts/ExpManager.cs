using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ExpManager : MonoBehaviour
{
    public int level;
    public int currentExp;
    public int expToLevel = 10;
    public float expoGrowthMultiplier = 1.2f; //Add 20% to each lvl
    public Slider expSlider;
    public TMP_Text currentLevelText;

    [Header("Hangok")]
    public PlayerAudio playerAudio;

    private void Start()
    {
        UpdateUI();   
    }

    public void GainExperience(int amount)
    {
        currentExp += amount;
        if (currentExp >= expToLevel)
        {
            LevelUp();
        }
        UpdateUI();
    }

    private void LevelUp()
    {
        level++;
        currentExp -= expToLevel;
        expToLevel = Mathf.RoundToInt(expToLevel * expoGrowthMultiplier);
        playerAudio.PlayLevelUpSound();

        if (level % 5 == 0) StatsManager.Instance.damage += 1;
        else
        {
            StatsManager.Instance.UpdateMaxHealth(1);
            StatsManager.Instance.UpdateHealth(1);
        }

    }
    private void OnEnable()
    {
        Enemy_Health.onMonsterDefeated += GainExperience;
        InventoryManager.OnExperienceGained += GainExperience;
    }

    private void OnDisable()
    {
        Enemy_Health.onMonsterDefeated -= GainExperience;
        InventoryManager.OnExperienceGained -= GainExperience;
    }

    public void UpdateUI()
    {
        expSlider.maxValue = expToLevel;
        expSlider.value = currentExp;
        currentLevelText.text = "Level: " + level;
    }
}
