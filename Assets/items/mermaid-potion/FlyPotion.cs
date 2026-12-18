using UnityEngine;
using System.Collections;

public class FlyPotion : MonoBehaviour
{
    [Header("Potion")]
    public ItemSO flyPotionItem;

    [Header("Flight Settings")]
    public float flyDuration = 5f;

    private PlayerMovement playerMovement;

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            TryUseFlyPotion();
        }
    }

    void TryUseFlyPotion()
    {
        if (Inventory.Instance == null) return;
        if (playerMovement == null) return;

        ItemSO equippedItem = Inventory.Instance.GetEquippedItem();

        if (equippedItem == null) return;
        if (equippedItem != flyPotionItem) return;

        Inventory.Instance.ConsumeEquippedItem(1);
        StartCoroutine(FlyForSeconds());
    }

    IEnumerator FlyForSeconds()
    {
        playerMovement.canFly = true;

        yield return new WaitForSeconds(flyDuration);

        playerMovement.canFly = false;
    }
}