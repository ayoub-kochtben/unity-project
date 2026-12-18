using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CameraToggle : MonoBehaviour
{
    [Header("Settings")]
    public GameObject playerCamera;
    public GameObject rocketCamera;

    [Header("UI Elements")]
    public GameObject iconOnly;       // L'objet avec juste l'image de l'icône
    public GameObject expandedButton; // L'objet avec le fond large et le texte "Modify Camera"

    private bool isExpanded = false;

    void Start()
    {
        // Au début, on ne montre que l'icône
        iconOnly.SetActive(true);
        expandedButton.SetActive(false);
    }

    public void OnButtonClicked()
    {
        if (!isExpanded)
        {
            // ÉTAPE 1 : On transforme l'icône en bouton de texte
            iconOnly.SetActive(false);
            expandedButton.SetActive(true);
            isExpanded = true;
        }
        else
        {
            // ÉTAPE 2 : On change la caméra
            SwitchCamera();
            
            // Optionnel : On réduit le bouton après le changement
            ResetUI();
        }
    }

    void SwitchCamera()
    {
        bool playerActive = playerCamera.activeSelf;
        playerCamera.SetActive(!playerActive);
        rocketCamera.SetActive(playerActive);
        Debug.Log("Caméra changée !");
    }

    public void ResetUI()
    {
        iconOnly.SetActive(true);
        expandedButton.SetActive(false);
        isExpanded = false;
    }
}