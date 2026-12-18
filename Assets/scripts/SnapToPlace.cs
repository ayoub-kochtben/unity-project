using UnityEngine;

[RequireComponent(typeof(Collider))]
public class SnapToPlace : MonoBehaviour
{
    [Header("Snap Zone")]
    public Transform snapPoint;
    public float snapRange = 0.5f;             // Increased for easier snapping
    public GameObject objectToSnap;
    public string grabbableTag = "Grabbable";

    [Header("Highlight (Multi-Mesh Support)")]
    public Renderer[] zoneRenderers;            // Drag all ghost parts here
    public Color highlightColor = Color.green;
    public float emissionIntensity = 1.5f;      // Lowered so it stays transparent

    [Header("After Snap")]
    public bool disableGravityAfterSnap = true;
    public bool lockObjectAfterSnap = true;

    private bool isObjectGrabbed = false;
    private bool candidateInside = false;
    private GameObject candidate;
    private MaterialPropertyBlock mpb;
    private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

    void Awake()
    {
        var col = GetComponent<Collider>();
        col.isTrigger = true; // MUST be a trigger to stop flying

        if (snapPoint == null) snapPoint = transform;
        mpb = new MaterialPropertyBlock();

        if (zoneRenderers != null)
        {
            foreach (Renderer ren in zoneRenderers)
            {
                if (ren != null && ren.sharedMaterial != null)
                    ren.sharedMaterial.EnableKeyword("_EMISSION");
            }
        }
        SetHighlight(false);
    }

    public void OnObjectGrabbed(bool state)
    {
        isObjectGrabbed = state;
        if (!isObjectGrabbed)
        {
            TrySnapIfPossible();
            SetHighlight(false);
        }
        else
        {
            UpdateHighlight();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsValidCandidate(other)) return;
        candidateInside = true;
        candidate = other.gameObject;
        UpdateHighlight();
    }

    void OnTriggerExit(Collider other)
    {
        if (candidate != null && other.gameObject == candidate)
        {
            candidateInside = false;
            candidate = null;
        }
        SetHighlight(false);
    }

    bool IsValidCandidate(Collider other)
    {
        if (other == null) return false;
        // Check if the object is the specific one, or has the right tag
        if (objectToSnap != null && other.gameObject != objectToSnap) return false;
        return true;
    }

    void UpdateHighlight()
    {
        if (!isObjectGrabbed || !candidateInside || candidate == null)
        {
            SetHighlight(false);
            return;
        }

        float d = Vector3.Distance(candidate.transform.position, snapPoint.position);
        SetHighlight(d <= snapRange);
    }

    void TrySnapIfPossible()
    {
        if (!candidateInside || candidate == null) return;

        float d = Vector3.Distance(candidate.transform.position, snapPoint.position);
        if (d > snapRange) return;

        // --- PHYSICS KILLER LOGIC ---
        Rigidbody rb = candidate.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true; // Stops all "flying" or gravity
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Force position and rotation to match the snap point EXACTLY
        candidate.transform.position = snapPoint.position;
        candidate.transform.rotation = snapPoint.rotation;

        if (lockObjectAfterSnap && rb != null)
        {
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }

        // Hide the ghost so the rocket looks assembled
        foreach (Renderer r in zoneRenderers) { if (r != null) r.enabled = false; }
        this.enabled = false; // Disable this script so it stops checking
    }

    void SetHighlight(bool on)
    {
        if (zoneRenderers == null) return;
        foreach (Renderer ren in zoneRenderers)
        {
            if (ren == null) continue;
            ren.GetPropertyBlock(mpb);
            mpb.SetColor(EmissionId, on ? (highlightColor * emissionIntensity) : Color.black);
            ren.SetPropertyBlock(mpb);
        }
    }
}