using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Chute : MonoBehaviour
{
    [SerializeField] private Inventory receiveInventory;
    [SerializeField] private float transfer = 2f;
    private Inventory nearbyInventory;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player1") || other.CompareTag("Player2"))
        {
            nearbyInventory = other.GetComponent<Inventory>();  
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<Inventory>() == nearbyInventory)
        {
            nearbyInventory = null;
        }
    }
    private void Update()
    {
        if (Keyboard.current == null) return;
        if (nearbyInventory == null) return;
        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            SendItem(nearbyInventory, "crowbar");
        }
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            SendItem(nearbyInventory, "Flashlight");
        }
    }

    public void SendItem(Inventory sender, string nameOfItem)
    {
        
        if (receiveInventory == null) return;
        if (sender == receiveInventory) return;

        //does sender have the item, remove if yes, then begin to tranfer
        if (!sender.HasItem(nameOfItem))
        {
            Debug.Log("Does not have item");
            return;
        }
        sender.RemoveItem(nameOfItem);
        StartCoroutine(TransferRoutine(nameOfItem));
    }

    private IEnumerator TransferRoutine(string nameOfItem)
    {
        //chute travel then add item to the receiving player
        Debug.Log("Transfer" + nameOfItem);
        yield return new WaitForSeconds(transfer);
        receiveInventory.AddItem(nameOfItem);
        Debug.Log(nameOfItem + "delivered");
    }
}
