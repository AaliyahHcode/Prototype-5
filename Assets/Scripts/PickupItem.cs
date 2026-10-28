using UnityEngine;
using UnityEngine.InputSystem;

public class PickupItem : MonoBehaviour
{
    [SerializeField] private string itemName;
    [SerializeField] private string playerTag = "Player1";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        Inventory inventory = other.GetComponent<Inventory>();
        if (inventory != null)
        {
            inventory.AddItem(itemName);
            Debug.Log(itemName + " picked up");
            Destroy(gameObject);
        }
    }
}
