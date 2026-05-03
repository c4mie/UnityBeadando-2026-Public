using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    public ItemSO itemSO;
    public int quantity;

    public Image itemImage;
    public TMP_Text quantityText;

    private InventoryManager inventoryManager;
    private static ShopManager activeShop;

    private static GameObject dragIcon;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        if (dragIcon == null)
        {
            dragIcon = GameObject.Find("DraggableItem");

            if (dragIcon != null)
            {
                Image dragImage = dragIcon.GetComponent<Image>();
                dragImage.color = new Color(1f, 1f, 1f, 1f);
                dragIcon.SetActive(false);
            }
        }

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    private void Start()
    {
        inventoryManager = FindAnyObjectByType<InventoryManager>();
        UpdateUI();

    }

    private void OnEnable()
    {
        ShopKeeper.OnShopStateChanged += HandleShopStateChanged;

    }

    private void OnDisable()
    {
        ShopKeeper.OnShopStateChanged -= HandleShopStateChanged;
    }

    private void HandleShopStateChanged(ShopManager shopManager, bool isOpen)
    {
        activeShop = isOpen ? shopManager : null;   
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (quantity > 0 && itemSO != null)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                ShopManager shop = FindAnyObjectByType<ShopManager>();

                if (shop != null && shop.gameObject.activeInHierarchy)
                {
                    if (itemSO.isSellable)
                    {
                        shop.SellItem(itemSO);
                        quantity--;

                        UpdateUI();
                    }
                }
                else
                {
                    
                    InventoryManager.Instance.UseItem(this);
                }
            }
            else if (eventData.button == PointerEventData.InputButton.Right)
            {
                inventoryManager.DropItem(this);
            }
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (itemSO == null || quantity <= 0) return;
        dragIcon.SetActive(true);
        dragIcon.GetComponent<Image>().sprite = itemSO.icon;
        dragIcon.transform.SetAsLastSibling();

        canvasGroup.blocksRaycasts = false;
        itemImage.color = new Color(1, 1, 1, 0.5f);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragIcon.activeSelf)
        {
            dragIcon.transform.position = Input.mousePosition;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        dragIcon.SetActive(false);
        canvasGroup.blocksRaycasts = true;
        itemImage.color = Color.white;
    }

    public void OnDrop(PointerEventData eventData)
    {
        InventorySlot draggedSlot = eventData.pointerDrag.GetComponent<InventorySlot>();

        if (draggedSlot != null)
        {
            ItemSO tempItem = this.itemSO;
            int tempQty = this.quantity;

            this.itemSO = draggedSlot.itemSO;
            this.quantity = draggedSlot.quantity;

            draggedSlot.itemSO = tempItem;
            draggedSlot.quantity = tempQty;

            this.UpdateUI();
            draggedSlot.UpdateUI();
        }
    }

    public void UpdateUI()
    {
        if(quantity<=0) itemSO = null;
        if (itemSO != null)
        {
            itemImage.sprite = itemSO.icon;
            itemImage.gameObject.SetActive(true);
            quantityText.text = quantity.ToString();
        }
        else
        {
            itemImage.gameObject.SetActive(false);
            quantityText.text = "";
        }
        
    }


}
