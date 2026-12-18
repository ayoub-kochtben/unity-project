using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    public string itemName;

    [TextArea(3, 8)]
    public string description;

    public string GetItemName()
    {
        return itemName;
    }

    public string GetDescription()
    {
        if (!string.IsNullOrEmpty(description))
            return description;

        return itemName;
    }
}