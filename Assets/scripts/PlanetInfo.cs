using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlanetInfo : MonoBehaviour
{
    [Header("Planet Details")]
    public string planetName = "Mars";
    [TextArea(3, 6)]
    public string planetDescription = "The red planet. Fourth planet from the Sun.";

    [Header("UI References")]
    public GameObject infoPanel;
    public TextMeshProUGUI planetNameText;
    public TextMeshProUGUI planetInfoText;

    [Header("Label")]
    public TextMeshProUGUI floatingLabel;
    public float labelVisibleDistance = 50000;

    private Transform player;
    private bool panelOpen = false;

    void Start()
    {
        // Find the rocket
        GameObject rocket = GameObject.FindWithTag("Rocket");
        if (rocket != null)
            player = rocket.transform;

        // Make sure panel is closed at start
        if (infoPanel != null)
            infoPanel.SetActive(false);

        // Set label text
        if (floatingLabel != null)
            floatingLabel.text = planetName;
    }

void Update()
{
    if (player == null) return;

    float distance = Vector3.Distance(transform.position, player.position);
    
    Debug.Log("Distance to " + planetName + ": " + distance); // temporary debug

    // Show/hide floating label based on distance
    if (floatingLabel != null)
        floatingLabel.gameObject.SetActive(distance < labelVisibleDistance);
    else
        Debug.Log("Floating label is NULL!"); // check if reference is missing

    // Make label always face camera
    if (floatingLabel != null && Camera.main != null)
        floatingLabel.transform.LookAt(floatingLabel.transform.position + Camera.main.transform.rotation * Vector3.forward,
            Camera.main.transform.rotation * Vector3.up);
}

    // Called when player clicks the planet
    void OnMouseDown()
    {
        OpenPanel();
    }

    void OpenPanel()
    {
        if (infoPanel == null) return;

        planetNameText.text = planetName;
        planetInfoText.text = planetDescription;
        infoPanel.SetActive(true);
        panelOpen = true;
    }

    public void ClosePanel()
    {
        if (infoPanel == null) return;
        infoPanel.SetActive(false);
        panelOpen = false;
    }
}