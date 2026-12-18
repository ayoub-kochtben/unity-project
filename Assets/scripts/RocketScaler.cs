using UnityEngine;

public class RocketSpaceScaler : MonoBehaviour
{
    [Header("Target References")]
    public Transform earth;           // Glisse ta sphère Terre ici
    
    [Header("Scale Values")]
    public float groundScale = 25f;   // Taille au sol (actuellement 25)
    public float spaceScale = 500f;   // Taille dans l'espace
    
    [Header("Transition Settings")]
    public float startGrowthAltitude = 60f; // Altitude où elle commence à grandir
    public float endGrowthAltitude = 500f;  // Altitude où elle atteint sa taille max (500)
    public float growthSmoothing = 2f;      // Vitesse de transition

    void Update()
    {
        if (earth == null) return;

        // Calcul de la distance actuelle par rapport au centre de la Terre
        float currentDistance = Vector3.Distance(transform.position, earth.position);

        // On calcule un facteur entre 0 (au sol) et 1 (dans l'espace)
        float t = Mathf.InverseLerp(startGrowthAltitude, endGrowthAltitude, currentDistance);
        
        // On calcule la nouvelle taille basée sur ce facteur
        float targetScaleValue = Mathf.Lerp(groundScale, spaceScale, t);

        // Application de l'échelle (on garde X, Y, Z identiques)
        Vector3 newScale = new Vector3(targetScaleValue, targetScaleValue, targetScaleValue);
        transform.localScale = Vector3.Lerp(transform.localScale, newScale, Time.deltaTime * growthSmoothing);
    }
}