using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class FlowerQuest : MonoBehaviour
{
    public static FlowerQuest Instance;

    [Header("Beállítások")]
    public ItemSO targetFlower;
    public int totalFlowersNeeded = 7;
    public int currentFlowersCollected = 0;

    [Header("UI Kapcsolat")]
    public TMP_Text flowerCounterText;

    private bool isGameOver = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindTextObject();
        UpdateUI();
    }

    private void FindTextObject()
    {
        GameObject textObj = GameObject.Find("FlowerCounterText");
        if (textObj != null)
        {
            flowerCounterText = textObj.GetComponent<TMP_Text>();
        }
    }

    private void OnEnable()
    {
        Loot.OnItemLooted += CheckFlowerPickup;
    }

    private void OnDisable()
    {
        Loot.OnItemLooted -= CheckFlowerPickup;
    }

    private void CheckFlowerPickup(ItemSO item, int quantity)
    {
        if (item == targetFlower && !isGameOver)
        {
            currentFlowersCollected += quantity;
            UpdateUI();

            if (currentFlowersCollected >= totalFlowersNeeded)
            {
                WinGame();
            }
        }
    }

    public void UpdateUI()
    {
        if (flowerCounterText != null && !isGameOver)
        {
            flowerCounterText.text = $"Flowers collected: {currentFlowersCollected}/{totalFlowersNeeded}";
        }
    }

    private void WinGame()
    {
        isGameOver = true;

        if (flowerCounterText != null)
        {
            flowerCounterText.text = "You won! Press any button to leave the game.";
        }

        StartCoroutine(WaitForKeyPress());
    }

    private IEnumerator WaitForKeyPress()
    {
        yield return new WaitForSeconds(0.5f);

        while (!Input.anyKeyDown)
        {
            yield return null;
        }

        currentFlowersCollected = 0;
        isGameOver = false;

        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}