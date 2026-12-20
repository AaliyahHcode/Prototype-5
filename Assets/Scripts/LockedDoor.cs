using UnityEngine;

public class LockedDoor : MonoBehaviour
{
    [SerializeField] private string itemNeeded = "crowbar";

    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckPlayer(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        CheckPlayer(other);
    }
    private void CheckPlayer(Collider2D other)
    {
        if(!other.CompareTag("Player1") && !other.CompareTag("Player2")) return;
        Inventory inventory = other.GetComponent<Inventory>();  
        if(inventory != null)
        {
            if (inventory.HasItem(itemNeeded))
            {
                Debug.Log("unlocked door");
                Destroy(gameObject);
            }
        }
    }
}
