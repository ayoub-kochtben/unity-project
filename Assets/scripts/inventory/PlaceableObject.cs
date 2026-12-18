using UnityEngine;

public class PlaceableObject : MonoBehaviour
{
    //Placement Settings
    public GameObject placedPrefab;
    public float maxPlaceDistance = 5f;
    public LayerMask groundMask;

    //Ghost Material
    public Material validGhostMat;
    public Material invalidGhostMat;

    private GameObject ghostObject;
    private Renderer[] ghostRenderers;
    private bool canPlace = false;

    void Start()
    {
        CreateGhostObject();
    }

    void Update()
    {
        UpdateGhostPositionAndValidity();

        if (Input.GetMouseButtonDown(0))
        {
            TryPlaceObject();
        }
    }

    private void CreateGhostObject()
    {
        ghostObject = Instantiate(placedPrefab);
        ghostObject.name = "Ghost_" + placedPrefab.name;

        PlaceableObject placeable = ghostObject.GetComponent<PlaceableObject>();
        if (placeable != null)
            DestroyImmediate(placeable);

        Collider[] cols = ghostObject.GetComponentsInChildren<Collider>();
        foreach (Collider col in cols)
            col.enabled = false;

        Rigidbody[] rigidbodies = ghostObject.GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody rb in rigidbodies)
            DestroyImmediate(rb);

        ghostRenderers = ghostObject.GetComponentsInChildren<Renderer>();

        foreach (Renderer r in ghostRenderers)
            r.material = invalidGhostMat;
    }

    private void UpdateGhostPositionAndValidity()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Ray forwardRay = new Ray(cam.transform.position, cam.transform.forward);

        if (Physics.Raycast(forwardRay, out RaycastHit forwardHit, maxPlaceDistance))
        {
            Vector3 downRayStart = forwardHit.point + Vector3.up * 3f;

            if (Physics.Raycast(downRayStart, Vector3.down, out RaycastHit downHit, 10f, groundMask))
            {
                ghostObject.transform.position = downHit.point + Vector3.up * 0.1f;
                ghostObject.transform.rotation = Quaternion.identity;

                canPlace = ValidatePlacement(downHit);
                UpdateGhostMaterial(canPlace);
                return;
            }
        }

        canPlace = false;
        UpdateGhostMaterial(canPlace);
        ghostObject.transform.position = cam.transform.position + cam.transform.forward * (maxPlaceDistance * 0.5f);
    }

    private bool ValidatePlacement(RaycastHit groundHit)
    {
        if (groundHit.distance > 5f)
            return false;

        if (Vector3.Angle(groundHit.normal, Vector3.up) > 40f)
            return false;

        return true;
    }

    private void UpdateGhostMaterial(bool canPlace)
    {
        foreach (Renderer r in ghostRenderers)
        {
            r.material = canPlace ? validGhostMat : invalidGhostMat;
        }
    }

    private void TryPlaceObject()
    {
        if (!canPlace) return;

        Instantiate(placedPrefab, ghostObject.transform.position, ghostObject.transform.rotation);

        Inventory.Instance.ConsumeEquippedItem(1);

        Destroy(ghostObject);
        Destroy(gameObject);
    }

    private void OnDisable()
    {
        Destroy(ghostObject);
    }
}