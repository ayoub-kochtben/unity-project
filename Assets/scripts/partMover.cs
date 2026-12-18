using UnityEngine;

public class PartMover : MonoBehaviour
{
    public SnapToPlace targetZone; // Drag the corresponding 'snap' ghost here
    private Vector3 offset;
    private float zCoord;

    void OnMouseDown()
    {
        // Calculate offset so the object doesn't "jump" to the mouse center
        zCoord = Camera.main.WorldToScreenPoint(gameObject.transform.position).z;
        offset = gameObject.transform.position - GetMouseWorldPos();

        // Tell the Ghost we are currently dragging this part
        if (targetZone != null) targetZone.OnObjectGrabbed(true);
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = zCoord;
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }

    void OnMouseDrag()
    {
        transform.position = GetMouseWorldPos() + offset;
    }

    void OnMouseUp()
    {
        // Tell the Ghost we let go so it can try to snap
        if (targetZone != null) targetZone.OnObjectGrabbed(false);
    }
}