
using UnityEngine;

public class CameraView : MonoBehaviour
{
    [SerializeField] Inventory inventory;
    PlayerMovement PlayerMovement;
    [SerializeField] Transform raycastOrigin;
    [SerializeField] LayerMask interactableLayer;
    [SerializeField] LayerMask boxLayer;

    void Start()
    {
        PlayerMovement = GetComponent<PlayerMovement>();
    }

    void LateUpdate()
    {
        Cursor.visible = false;

        RaycastHit hitInfo;

        if (Physics.Raycast(raycastOrigin.position, raycastOrigin.forward, out hitInfo, 20f, interactableLayer))
        {
            GameObject hitObject = hitInfo.collider.gameObject;

            Outline outline = hitObject.GetComponent<Outline>();
            if (outline != null)
                outline.OutlineWidth = 10;

            MovePoint movePoint = hitObject.GetComponent<MovePoint>();

            if (movePoint != null)
            {
                movePoint.remove = false;

                if (Input.GetMouseButton(0))
                    PlayerMovement.targetTransform = movePoint.targetTransform;
            }
        }

        if (Physics.Raycast(raycastOrigin.position, raycastOrigin.forward, out hitInfo, 20f, boxLayer))
        {
            GameObject hitObject = hitInfo.collider.gameObject;

            Outline outline = hitObject.GetComponent<Outline>();
            if (outline != null)
                outline.OutlineWidth = 10;

            Box box = hitObject.GetComponent<Box>();

            if (box != null)
            {
                box.remove = false;

                if (Input.GetMouseButton(0))
                {
                    CollectBox(box);
                }
            }
        }
    }

    void CollectBox(Box box)
    {
        if (inventory == null || inventory.sewings == null || box == null)
            return;

        foreach (Inventory.SewingItem item in box.contents)
        {
            if (item == null)
                continue;

            if (item is Inventory.SewingCloth newCloth)
            {
                Inventory.SewingCloth existingCloth = inventory.sewings.Find(
                    existing => existing is Inventory.SewingCloth cloth &&
                    cloth.itemId == newCloth.itemId
                ) as Inventory.SewingCloth;

                if (existingCloth != null)
                {
                    existingCloth.ammount += newCloth.ammount;
                }
                else
                {
                    inventory.sewings.Add(newCloth);
                }
            }
            else
            {
                inventory.sewings.Add(item);
            }
        }

        Destroy(box.gameObject);
    }
}
