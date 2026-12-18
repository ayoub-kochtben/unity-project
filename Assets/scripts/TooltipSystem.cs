using UnityEngine;
using TMPro;

public class TooltipSystem : MonoBehaviour
{
    [Header("UI References")]
    public GameObject tooltipPanel;
    public TextMeshProUGUI tooltipText;
    public RectTransform cursorImage; // drag your cursor UI image here

    [Header("Settings")]
    public float raycastDistance = 50f;

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
        if (tooltipPanel != null)
            tooltipPanel.SetActive(false);
    }

    void Update()
    {
        if (cam == null) return;

        // Raycast from center of screen forward
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;

        Debug.Log("Casting from camera: " + cam.name);

        if (Physics.Raycast(ray, out hit, raycastDistance))
        {
            Debug.Log("Hit: " + hit.collider.gameObject.name);

            TooltipObject tooltip = hit.collider.GetComponentInParent<TooltipObject>();
            if (tooltip != null)
            {
                ShowTooltip(tooltip.description);
                return;
            }
        }

        HideTooltip();
    }

    void ShowTooltip(string text)
    {
        Debug.Log("Showing tooltip: " + text); // add this
        if (tooltipPanel == null) return;
        tooltipPanel.SetActive(true);
        tooltipText.text = text;
        if (tooltipPanel == null) return;
        tooltipPanel.SetActive(true);
        tooltipText.text = text;

        // Position tooltip near the cursor image
        if (cursorImage != null)
        {
            Vector2 cursorPos = cursorImage.position;
            tooltipPanel.GetComponent<RectTransform>().position = 
                new Vector2(cursorPos.x + 80f, cursorPos.y + 40f);
        }
    }

    void HideTooltip()
    {
        if (tooltipPanel != null)
            tooltipPanel.SetActive(false);
    }
}