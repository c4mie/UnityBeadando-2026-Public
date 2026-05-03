using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ShopKeeper : MonoBehaviour
{
    public static ShopKeeper currentShopKeeper;

    public Animator anim;
    public CanvasGroup shopCanvasGroup;
    public ShopManager shopManager;
    public TMP_Text goldText;

    [SerializeField] private List<ShopItems> shopItems;
    [SerializeField] private List<ShopItems> shopWeapons;
    [SerializeField] private List<ShopItems> shopArmour;

    public static event Action<ShopManager, bool> OnShopStateChanged;

    private bool playerinRange;
    private bool isShopOpen;

    private InventoryManager inv;

    void Start()
    {
        shopCanvasGroup = GameManager.Instance.canvasGroup;
        shopManager = GameManager.Instance.shopManager;
        inv = FindAnyObjectByType<InventoryManager>();
    }
    void Update()
    {
        
        inv.goldText.text = inv.gold.ToString();

        if (playerinRange)
        {
            if (Input.GetButtonDown("Interact"))
            {
                if(!isShopOpen)
                {

                    Time.timeScale = 0;
                    currentShopKeeper = this;
                    isShopOpen = true;
                    OpenFirstAvailableCategory();
                    OnShopStateChanged?.Invoke(shopManager, true);
                    shopCanvasGroup.alpha = 1;
                    shopCanvasGroup.blocksRaycasts = true;
                    shopCanvasGroup.interactable = true;
                }
                else
                {
                    GameManager.Instance.CloseShopUI();
                }
            }
        }
    }

    private void OpenFirstAvailableCategory()
    {
        if (shopItems != null && shopItems.Count > 0)
        {
            OpenItemShop();
        }
        else if (shopWeapons != null && shopWeapons.Count > 0)
        {
            OpenWeaponShop();
        }
        else if (shopArmour != null && shopArmour.Count > 0)
        {
            OpenArmourShop();
        }
        else
        {
            shopManager.PopulateShopItems(new List<ShopItems>());
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            anim.SetBool("playerInRange", true);
            playerinRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            anim.SetBool("playerInRange", false);
            playerinRange = false;
        }
    }

    public void OpenItemShop() { shopManager.PopulateShopItems(shopItems); }
    public void OpenWeaponShop() { shopManager.PopulateShopItems(shopWeapons); }
    public void OpenArmourShop() { shopManager.PopulateShopItems(shopArmour); }

    public void OnShopClosedByUI()
    {
        isShopOpen = false;
        currentShopKeeper = null;
        OnShopStateChanged?.Invoke(shopManager, false);
    }

    public int GetItemPrice(ItemSO itemToCheck)
    {
        if (shopItems != null) foreach (var item in shopItems) if (item.itemSO == itemToCheck) return item.price;
        if (shopWeapons != null) foreach (var item in shopWeapons) if (item.itemSO == itemToCheck) return item.price;
        if (shopArmour != null) foreach (var item in shopArmour) if (item.itemSO == itemToCheck) return item.price;

        return 0;
    }
}
