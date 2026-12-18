using UnityEngine;
using TMPro;

public class HoverDescription : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;
    public GameObject tooltipPanel;
    public float maxDistance = 100f;

    void Start()
    {
        if (tooltipPanel != null)
            tooltipPanel.SetActive(false);
    }

    void Update()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;

        Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.red);

        if (Physics.Raycast(ray, out hit, maxDistance))
        {
            Debug.Log("Hit: " + hit.collider.name);

            InteractableObject interactable = hit.collider.GetComponentInParent<InteractableObject>();

            if (interactable != null)
            {
                Debug.Log("Interactable found: " + interactable.itemName);

                tooltipPanel.SetActive(true);
                titleText.text = interactable.itemName;
                descriptionText.text = interactable.GetDescription();
                return;
            }
        }

        tooltipPanel.SetActive(false);
        titleText.text = "";
        descriptionText.text = "";
    }
}