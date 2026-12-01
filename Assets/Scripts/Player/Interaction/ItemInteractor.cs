using TMPro;
using UnityEngine;

public class ItemInteractor : MonoBehaviour
{
    private Collider2D other_collider;

    [Header("UI")]
    [SerializeField]
    private TextMeshProUGUI item_name_view;

    [Header("Item Holding")]
    [SerializeField]
    private Transform HoldItemPoint;

    [SerializeField]
    private float dropDistance = 0.5f;

    private GameObject itemHeld;

    private void Start()
    {
        other_collider = null;
        itemHeld = null;

        GetComponent<NursePlayerController>()
            .onInteract.AddListener(Interact);
    }

    private void OnDestroy()
    {
        NursePlayerController controller =
            GetComponent<NursePlayerController>();

        if (controller != null)
            controller.onInteract.RemoveListener(Interact);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("ItemToHold"))
        {
            other_collider = other;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other == other_collider)
        {
            other_collider = null;
        }
    }

    public void Interact()
    {
        if (itemHeld != null)
        {
            DropItem();
        }
        else
        {
            holdItem();
        }
    }

    public void holdItem()
    {
        if (other_collider == null)
            return;

        TryHoldItem(other_collider.gameObject);
    }

    public bool TryHoldItem(GameObject item)
    {
        if (itemHeld != null ||
            item == null ||
            HoldItemPoint == null)
        {
            return false;
        }

        ItemHolder holder = item.GetComponent<ItemHolder>();

        if (holder == null)
        {
            Debug.LogWarning("Item is missing ItemHolder!");
            return false;
        }

        // Attach the item to the player.
        itemHeld = item;

        itemHeld.transform.SetParent(HoldItemPoint, false);
        itemHeld.transform.localPosition = Vector3.zero;
        itemHeld.transform.localRotation = Quaternion.identity;

        // Disable collision while carrying the item.
        Collider2D itemCollider =
            itemHeld.GetComponent<Collider2D>();

        if (itemCollider != null)
            itemCollider.enabled = false;

        // Update the UI.
        if (item_name_view != null)
            item_name_view.SetText(holder.getName());

        other_collider = null;

        Debug.Log($"Nurse is now holding {holder.getName()}");

        // Notify the tutorial system.
        NotifyItemPickedUp(itemHeld);

        return true;
    }

    private void NotifyItemPickedUp(GameObject item)
    {
        WorldItem worldItem = item.GetComponent<WorldItem>();

        if (worldItem == null)
        {
            Debug.LogWarning(
                $"{item.name} is missing WorldItem!",
                item
            );

            return;
        }

        ItemData itemData = worldItem.GetItemData();

        if (itemData == null)
        {
            Debug.LogWarning(
                $"WorldItem on {item.name} has no ItemData!",
                worldItem
            );

            return;
        }

        Debug.Log($"Raising pickup event: {itemData.itemName}");

        TutorialEvents.RaiseItemPickedUp(itemData);
    }

    public void DropItem()
    {
        if (itemHeld == null)
            return;

        GameObject droppedItem = itemHeld;

        // Detach from the player.
        droppedItem.transform.SetParent(null, true);

        // Drop near the player.
        Vector3 dropPosition =
            HoldItemPoint.position +
            HoldItemPoint.right * dropDistance;

        droppedItem.transform.position = dropPosition;

        // Restore collision.
        Collider2D itemCollider =
            droppedItem.GetComponent<Collider2D>();

        if (itemCollider != null)
            itemCollider.enabled = true;

        itemHeld = null;

        // Clear the UI.
        if (item_name_view != null)
            item_name_view.SetText("");

        other_collider = null;
    }

    public GameObject GetHeldItem()
    {
        return itemHeld;
    }

    public void RemoveHeldItem()
    {
        if (itemHeld == null)
            return;

        Destroy(itemHeld);
        itemHeld = null;

        if (item_name_view != null)
            item_name_view.SetText("");

        Debug.Log("Delivered item removed from player.");
    }
}