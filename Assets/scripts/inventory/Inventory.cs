using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance;
    public ItemSO woodItem;
    public ItemSO axeItem;

    public GameObject hotbarObj;
    public GameObject inventorySlotParent;
    public GameObject container;

    public Image dragIcon;

    [Header("Pickup")]
    public Camera playerCamera;
    public float pickupRange = 5f;
    public Material highlightMaterial;
    public LayerMask interactableMask;
    public Transform playerRoot;

    private Item lookedAtItem = null;
    private Material originalMaterial;
    private Renderer lookedAtRenderer = null;
    private int equippedHotbarIndex = 0; //0-5
    public float equippedOpacity = 0.9f;
    public float normalOpacity = 0.58f;
    public Transform hand;
    private GameObject currentHandItem;

    //Crafting
    public List<Recipe> allRecipes = new List<Recipe>();
    public Transform craftingGrid;
    public GameObject craftingBTNprefab;
    public GameObject itemNeededUIPrefab;

    public GameObject itemDescriptionParent;
    public Image itemDescriptionImage;
    public TextMeshProUGUI descriptionItemNameTxt;
    public TextMeshProUGUI itemDescriptionTxt;

    private List<Slot> inventorySlots = new List<Slot>();
    private List<Slot> hotbarSlots = new List<Slot>();
    private List<Slot> allSlots = new List<Slot>();

    private Slot draggedSlot = null;
    private bool isDragging = false;

    private void Awake()
    {
        Instance = this;
        inventorySlots.AddRange(inventorySlotParent.GetComponentsInChildren<Slot>(true));
        hotbarSlots.AddRange(hotbarObj.GetComponentsInChildren<Slot>(true));

        allSlots.AddRange(inventorySlots);
        allSlots.AddRange(hotbarSlots);
        PopulateCraftingGrid();
    }

    private void Start()
    {
        if (container != null)
            container.SetActive(false);

        if (dragIcon != null)
            dragIcon.enabled = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (MouseMovement.Instance != null)
            MouseMovement.Instance.updatingRotation = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleInventory();
        }

        DetectLookedAtItem();
        Pickup();

        if (container != null && container.activeInHierarchy)
        {
            StartDrag();
            UpdateDragItemPosition();
            EndDrag();

        }
        HandleHotBarSelection();
        HandleDropEquippedItem();
        UpdateHotbarOpacity();

        UpdateItemDescription();

    }

    private void ToggleInventory()
    {
        if (container == null) return;

        container.SetActive(!container.activeInHierarchy);
        bool isOpen = container.activeInHierarchy;

        Cursor.lockState = isOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isOpen;

        if (MouseMovement.Instance != null)
            MouseMovement.Instance.updatingRotation = isOpen;
    }

    public void AddItem(ItemSO itemToAdd, int amount)
    {
        int remaining = amount;

        foreach (Slot slot in allSlots)
        {
            if (slot.HasItem() && slot.GetItem() == itemToAdd)
            {
                int currentAmount = slot.GetAmount();
                int maxStack = itemToAdd.maxStackSize;

                if (currentAmount < maxStack)
                {
                    int spaceLeft = maxStack - currentAmount;
                    int amountToAdd = Mathf.Min(spaceLeft, remaining);

                    slot.SetItem(itemToAdd, currentAmount + amountToAdd);
                    remaining -= amountToAdd;

                    if (remaining <= 0) {
                        PopulateCraftingGrid();
                        return;

                    }
                        
                }
            }
        }

        foreach (Slot slot in allSlots)
        {
            if (!slot.HasItem())
            {
                int amountToPlace = Mathf.Min(itemToAdd.maxStackSize, remaining);

                slot.SetItem(itemToAdd, amountToPlace);
                remaining -= amountToPlace;

                if (remaining <= 0)
                {
                    PopulateCraftingGrid();
                    return;

                }
            }
        }

        if (remaining > 0)
        {
            Debug.Log("Inventory is full, could not add " + remaining + " of " + itemToAdd.itemName);
        }
        PopulateCraftingGrid();
    }

    private void StartDrag()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Slot hovered = GetHoveredSlot();

            if (hovered != null && hovered.HasItem())
            {
                draggedSlot = hovered;
                isDragging = true;

                dragIcon.sprite = hovered.GetItem().icon;
                dragIcon.color = new Color(1f, 1f, 1f, 0.5f);
                dragIcon.enabled = true;
            }
        }
    }

    private void EndDrag()
    {
        if (Input.GetMouseButtonUp(0) && isDragging)
        {
            Slot hovered = GetHoveredSlot();

            if (hovered != null)
            {
                HandleDrop(draggedSlot, hovered);
            }

            dragIcon.enabled = false;
            draggedSlot = null;
            isDragging = false;
        }
    }

    private Slot GetHoveredSlot()
    {
        foreach (Slot s in allSlots)
        {
            if (s.hovering)
                return s;
        }

        return null;
    }

    private void HandleDrop(Slot from, Slot to)
    {
        if (from == null || to == null || from == to) return;

        if (to.HasItem() && to.GetItem() == from.GetItem())
        {
            int max = to.GetItem().maxStackSize;
            int space = max - to.GetAmount();

            if (space > 0)
            {
                int move = Mathf.Min(space, from.GetAmount());

                to.SetItem(to.GetItem(), to.GetAmount() + move);
                from.SetItem(from.GetItem(), from.GetAmount() - move);

                if (from.GetAmount() <= 0)
                    from.ClearSlot();
            }

            return;
        }

        if (to.HasItem())
        {
            ItemSO tempItem = to.GetItem();
            int tempAmount = to.GetAmount();

            to.SetItem(from.GetItem(), from.GetAmount());
            from.SetItem(tempItem, tempAmount);
            return;
        }

        to.SetItem(from.GetItem(), from.GetAmount());
        from.ClearSlot();

        EquipHandItem();
    }

    private void UpdateDragItemPosition()
    {
        if (isDragging)
        {
            dragIcon.transform.position = Input.mousePosition;
        }
    }

    private void Pickup()
    {
        if (lookedAtItem != null && Input.GetKeyDown(KeyCode.E))
        {
            AddItem(lookedAtItem.item, lookedAtItem.amount);

            if (lookedAtRenderer != null && originalMaterial != null)
            {
                lookedAtRenderer.material = originalMaterial;
            }

            Destroy(lookedAtItem.gameObject);
            EquipHandItem();

            lookedAtItem = null;
            lookedAtRenderer = null;
            originalMaterial = null;
        }
    }

    private void DetectLookedAtItem()
    {
        if (playerCamera == null) return;

        Vector3 rayOrigin = playerCamera.transform.position + playerCamera.transform.forward * 0.3f;
        Ray ray = new Ray(rayOrigin, playerCamera.transform.forward);

        Debug.DrawRay(ray.origin, ray.direction * pickupRange, Color.red);

        Item newLookedItem = null;
        Renderer newRenderer = null;

        RaycastHit[] hits = Physics.RaycastAll(ray, pickupRange, interactableMask);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            Debug.Log("Hit: " + hit.transform.name);

            if (playerRoot != null && hit.transform.IsChildOf(playerRoot))
                continue;

            Item item = hit.collider.GetComponentInParent<Item>();

            if (item != null)
            {
                newLookedItem = item;
                newRenderer = item.GetComponentInChildren<Renderer>();
                break;
            }
        }

        if (newRenderer != lookedAtRenderer)
        {
            if (lookedAtRenderer != null && originalMaterial != null)
            {
                lookedAtRenderer.material = originalMaterial;
            }

            lookedAtItem = newLookedItem;
            lookedAtRenderer = newRenderer;

            if (lookedAtRenderer != null)
            {
                originalMaterial = lookedAtRenderer.material;
                lookedAtRenderer.material = highlightMaterial;
            }
            else
            {
                originalMaterial = null;
            }
        }
    }
    private void UpdateHotbarOpacity()
    {
        for (int i = 0; i < hotbarSlots.Count; i++)
        {
            Image icon = hotbarSlots[i].GetComponent<Image>();
            if (icon != null)
            {
                icon.color = (i == equippedHotbarIndex)
                    ? new Color(1, 1, 1, equippedOpacity)
                    : new Color(1, 1, 1, normalOpacity);
            }
        }
    }
    private void HandleHotBarSelection()
    {
        for (int i = 0; i < 6; i++)
        {
            if (Input.GetKeyDown((i + 1).ToString()))
            {
                equippedHotbarIndex = i;
                UpdateHotbarOpacity();
                EquipHandItem();
            }
        }
    }
    private void HandleDropEquippedItem()
    {
        // 1. Check for key press
        if (!Input.GetKeyDown(KeyCode.G)) return;

        // 2. Safety check: make sure the index is within the list range
        if (equippedHotbarIndex < 0 || equippedHotbarIndex >= hotbarSlots.Count) return;

        Slot equippedSlot = hotbarSlots[equippedHotbarIndex];

        // 3. Check if slot actually has something
        if (!equippedSlot.HasItem())
        {
            Debug.Log("Nothing in equipped slot to drop!");
            return;
        }

        ItemSO itemSO = equippedSlot.GetItem();
        GameObject prefab = itemSO.itemPrefab;

        if (prefab == null)
        {
            Debug.LogError("The ItemSO for " + itemSO.itemName + " is missing a Prefab!");
            return;
        }

        // 4. Spawn logic
        Debug.Log("Dropping: " + itemSO.itemName);

        // Spawn it slightly further away (1.5f) so it doesn't hit your face
        Vector3 spawnPos = Camera.main.transform.position + (Camera.main.transform.forward * 1.5f);

        GameObject dropped = Instantiate(
            prefab,
            spawnPos,
            Quaternion.identity
        );

        // 5. CRITICAL: Setup the Item component on the new object
        Item item = dropped.GetComponent<Item>();
        if (item == null) item = dropped.AddComponent<Item>(); // Add it if it's missing!

        item.item = itemSO;
        item.amount = equippedSlot.GetAmount();

        // 6. Clear the UI
        equippedSlot.ClearSlot();
        EquipHandItem();
        PopulateCraftingGrid();
    }
    private void EquipHandItem()
    {
        if (currentHandItem != null) Destroy(currentHandItem);

        Slot equippedSlot = hotbarSlots[equippedHotbarIndex];
        if (!equippedSlot.HasItem()) return;

        ItemSO item = equippedSlot.GetItem();
        if (item.handItemPrefab == null) return;

        currentHandItem = Instantiate(item.handItemPrefab, hand);
        currentHandItem.transform.localPosition = Vector3.zero;
        currentHandItem.transform.localRotation = Quaternion.identity;
    }
    private void UpdateItemDescription()
    {
        Slot hoveredSlot = GetHoveredSlot();

        if (hoveredSlot != null)
        {
            ItemSO hoveredItem = hoveredSlot.GetItem();

            if (hoveredItem != null)
            {
                itemDescriptionParent.SetActive(true);
                itemDescriptionImage.sprite = hoveredItem.icon;
                itemDescriptionTxt.text = hoveredItem.description;
                descriptionItemNameTxt.text = hoveredItem.name;
                return;
            }
        }

        itemDescriptionParent.SetActive(false);
    }
    private void PopulateCraftingGrid()
    {
        for (int i = craftingGrid.childCount - 1; i >= 0; i--)
        {
            Destroy(craftingGrid.GetChild(i).gameObject);
        }

        foreach (Recipe recipe in allRecipes)
        {
            GameObject btnObj = Instantiate(craftingBTNprefab, craftingGrid);

            Image img = btnObj.transform.GetChild(0).GetComponent<Image>();
            img.sprite = recipe.result.icon;

            Button btn = btnObj.GetComponent<Button>();

            btn.interactable = CanCraft(recipe);
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => Craft(recipe));

            foreach (Ingredient ingredient in recipe.ingredients)
            {
                GameObject neededItem = Instantiate(itemNeededUIPrefab, btnObj.transform.GetChild(1));
                neededItem.GetComponent<Image>().sprite = ingredient.item.icon;
                neededItem.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "x" + ingredient.amount.ToString();
            }
        }
    }

    public void Craft(Recipe recipe)
    {
        if (!CanCraft(recipe))
        {
            return;
        }

        ConsumeIngredients(recipe);
        AddItem(recipe.result, recipe.resultAmount);

        PopulateCraftingGrid();
    }
    private void ConsumeIngredients(Recipe recipe)
    {
        foreach (Ingredient ingredient in recipe.ingredients)
        {
            int remaining = ingredient.amount;

            foreach (Slot slot in allSlots)
            {
                if (!slot.HasItem()) continue;
                if (slot.GetItem() != ingredient.item) continue;

                int take = Mathf.Min(slot.GetAmount(), remaining);
                slot.SetItem(slot.GetItem(), slot.GetAmount() - take);

                if (slot.GetAmount() <= 0)
                    slot.ClearSlot();

                remaining -= take;
                if (remaining <= 0)
                    break;
            }
        }
    }
public bool CanCraft(Recipe recipe)
{
    foreach (Ingredient ingredient in recipe.ingredients)
    {
        int totalFound = 0;

        foreach (Slot slot in allSlots)
        {
            if (slot.HasItem())
            {
                Debug.Log("Slot has: " + slot.GetItem().itemName);

                if (slot.GetItem() == ingredient.item)
                {
                    totalFound += slot.GetAmount();
                }
            }
        }

        Debug.Log("Need: " + ingredient.item.itemName + " x" + ingredient.amount + " | Found: " + totalFound);

        if (totalFound < ingredient.amount)
            return false;
    }

    return true;
}
    public void ConsumeEquippedItem(int amount = 1)
    {
        Slot equippedSlot = hotbarSlots[equippedHotbarIndex];

        if (!equippedSlot.HasItem()) return;

        int newAmount = equippedSlot.GetAmount() - amount;

        if (newAmount <= 0)
        {
            equippedSlot.ClearSlot();
        }
        else
        {
            equippedSlot.SetItem(equippedSlot.GetItem(), newAmount);
        }
    }
    public ItemSO GetEquippedItem()
    {
        Slot equippedSlot = hotbarSlots[equippedHotbarIndex];

        if (!equippedSlot.HasItem()) return null;

        return equippedSlot.GetItem();
    }

}