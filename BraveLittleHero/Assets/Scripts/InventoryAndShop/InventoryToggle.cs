using UnityEngine;
using UnityEngine.UI;

public class InventoryToggle : MonoBehaviour
{
    [Header("Panelek")]
    public GameObject backpackPanel;
    public RectTransform hotbarGroup;

    [Header("Helyszínek (Anchors)")]
    public RectTransform anchorOnScreen;
    public RectTransform anchorInBackpack;

    private bool isOpen = false;

    void Start()
    {
        backpackPanel.SetActive(false);
        MoveHotbar(anchorOnScreen);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            ToggleInventory();
        }
    }

    public void ToggleInventory()
    {
        isOpen = !isOpen;
        backpackPanel.SetActive(isOpen);

        if (isOpen)
        {
            MoveHotbar(anchorInBackpack);
            Time.timeScale = 0;
        }
        else
        {
            MoveHotbar(anchorOnScreen);
            Time.timeScale = 1;
        }
    }

    private void MoveHotbar(RectTransform targetParent)
    {
        hotbarGroup.SetParent(targetParent);

        hotbarGroup.anchoredPosition = Vector2.zero;
        hotbarGroup.localPosition = Vector3.zero;

        hotbarGroup.localScale = Vector3.one;

        LayoutRebuilder.ForceRebuildLayoutImmediate(targetParent);
    }
}